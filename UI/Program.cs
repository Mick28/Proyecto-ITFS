// ============================================================
//  Instituto Terciario - Interfaz de consola
//  Punto de entrada del sistema
// ============================================================

using System;
using System.Collections.Generic;
using System.Linq;
using InstitutoTerciario.Data;
using InstitutoTerciario.Models;
using InstitutoTerciario.Services;

namespace InstitutoTerciario.UI
{
    class Program
    {
        static Repositorio    _repo;
        static InstitutoService _svc;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            _repo = new Repositorio();
            if (!_repo.TieneDatos())
                _repo.CargarDatosDePrueba();
            _svc  = new InstitutoService(_repo);

            MostrarBienvenida();

            bool salir = false;
            while (!salir)
            {
                MostrarMenuPrincipal();
                string opcion = Console.ReadLine()?.Trim();

                switch (opcion)
                {
                    case "1": FlujoRegistrarPostulante();     break;
                    case "2": FlujoInscribirAlumno();         break;
                    case "3": FlujoRegistrarAsistencia();     break;
                    case "4": FlujoRegistrarExamen();         break;
                    case "5": FlujoEmitirCertificado();       break;
                    case "6": MostrarAlumnos();               break;
                    case "7": MostrarCursos();                break;
                    case "8": MostrarListaEspera();           break;
                    case "0": salir = true;                   break;
                    default:  Error("Opción inválida.");      break;
                }
            }

            Console.WriteLine("\n¡Hasta luego!");
        }

        // ── MENÚS ────────────────────────────────────────────

        static void MostrarBienvenida()
        {
            Console.Clear();
            LineaDoble();
            Centrar("  INSTITUTO TERCIARIO  ");
            Centrar("  Sistema de Gestión   ");
            LineaDoble();
            Console.WriteLine();
        }

        static void MostrarMenuPrincipal()
        {
            Console.WriteLine();
            LineaSimple();
            Console.WriteLine("  MENÚ PRINCIPAL");
            LineaSimple();
            Console.WriteLine("  1. Registrar postulante");
            Console.WriteLine("  2. Inscribir alumno en curso");
            Console.WriteLine("  3. Registrar asistencia");
            Console.WriteLine("  4. Registrar resultado de examen");
            Console.WriteLine("  5. Emitir certificado");
            Console.WriteLine("  6. Ver alumnos");
            Console.WriteLine("  7. Ver cursos");
            Console.WriteLine("  8. Ver lista de espera");
            Console.WriteLine("  0. Salir");
            LineaSimple();
            Console.Write("  Opción: ");
        }

        // ── FLUJOS ───────────────────────────────────────────

        static void FlujoRegistrarPostulante()
        {
            Titulo("REGISTRAR POSTULANTE");
            string nombre   = Leer("Nombre");
            string apellido = Leer("Apellido");
            string dni      = Leer("DNI");

            var (ok, msg, _) = _svc.RegistrarPostulante(nombre, apellido, dni);
            if (ok) Exito(msg); else Error(msg);
        }

        static void FlujoInscribirAlumno()
        {
            Titulo("INSCRIBIR ALUMNO EN CURSO");

            if (!_repo.Postulantes.Any())
            {
                Error("No hay postulantes registrados. Registre un postulante primero.");
                return;
            }

            // Seleccionar postulante
            Console.WriteLine("\nPostulantes disponibles:");
            for (int i = 0; i < _repo.Postulantes.Count; i++)
                Console.WriteLine($"  {i + 1}. {_repo.Postulantes[i]}");

            int idxPost = LeerEntero("Seleccione número de postulante") - 1;
            if (idxPost < 0 || idxPost >= _repo.Postulantes.Count)
            { Error("Selección inválida."); return; }
            var postulante = _repo.Postulantes[idxPost];

            // Seleccionar curso
            MostrarCursos();
            int cursoId = LeerEntero("ID del curso deseado");
            var curso   = _repo.Cursos.FirstOrDefault(c => c.Id == cursoId);
            if (curso == null) { Error("Curso no encontrado."); return; }

            // Modalidad de pago
            Console.WriteLine("\nModalidad de pago:");
            Console.WriteLine("  1. Efectivo          (-25%)");
            Console.WriteLine("  2. Tarjeta 1 pago    (precio vigente)");
            Console.WriteLine("  3. Tarjeta 3 cuotas  (+10%)");
            Console.Write("  Opción: ");
            string opPago = Console.ReadLine()?.Trim();

            ModalidadPago modalidad = opPago switch
            {
                "1" => ModalidadPago.Efectivo,
                "2" => ModalidadPago.TarjetaUnPago,
                "3" => ModalidadPago.TarjetaTresCuotas,
                _   => ModalidadPago.TarjetaUnPago
            };

            // Si no hay cupo, preguntar lista de espera
            bool listaEspera = false;
            if (!curso.HayCupo())
            {
                Console.Write("\nNo hay cupo disponible. ¿Desea ingresar a lista de espera? (s/n): ");
                listaEspera = Console.ReadLine()?.Trim().ToLower() == "s";
            }

            var (ok, msg, inscripcion) = _svc.ProcesarInscripcion(postulante, cursoId, modalidad, listaEspera);
            if (ok) Exito(msg); else Error(msg);
        }

        static void FlujoRegistrarAsistencia()
        {
            Titulo("REGISTRAR ASISTENCIA");
            MostrarCursos();
            int cursoId = LeerEntero("ID del curso");

            var curso = _repo.Cursos.FirstOrDefault(c => c.Id == cursoId);
            if (curso == null) { Error("Curso no encontrado."); return; }

            var alumnos = _repo.Inscripciones
                .Where(i => i.Curso.Id == cursoId && i.Estado == EstadoInscripcion.Confirmada)
                .Select(i => i.Alumno)
                .ToList();

            if (!alumnos.Any())
            { Error("No hay alumnos confirmados en este curso."); return; }

            var registros = new List<(int, bool)>();
            Console.WriteLine("\nIngrese 'p' para presente, 'a' para ausente:");
            foreach (var alumno in alumnos)
            {
                Console.Write($"  {alumno}: ");
                string r = Console.ReadLine()?.Trim().ToLower();
                registros.Add((alumno.NroAlumno, r == "p"));
            }

            string resultado = _svc.RegistrarAsistencia(cursoId, registros);
            Exito(resultado);
        }

        static void FlujoRegistrarExamen()
        {
            Titulo("REGISTRAR RESULTADO DE EXAMEN");
            int nro = LeerEntero("Legajo del alumno");
            Console.Write("  ¿Aprobó? (s/n): ");
            bool aprobado = Console.ReadLine()?.Trim().ToLower() == "s";
            string msg = _svc.RegistrarExamen(nro, aprobado);
            Exito(msg);
        }

        static void FlujoEmitirCertificado()
        {
            Titulo("EMITIR CERTIFICADO");
            int nro     = LeerEntero("Legajo del alumno");
            MostrarCursos();
            int cursoId = LeerEntero("ID del curso");

            var (ok, msg) = _svc.EmitirCertificado(nro, cursoId);
            if (ok) Exito(msg); else Error(msg);
        }

        static void MostrarAlumnos()
        {
            Titulo("LISTADO DE ALUMNOS");
            var alumnos = _svc.ListarAlumnos();
            if (!alumnos.Any()) { Console.WriteLine("  Sin alumnos registrados."); return; }
            foreach (var a in alumnos)
                Console.WriteLine($"  {a} | Asist: {a.PorcentajeAsistencia:F1}% | " +
                                  $"Examen: {(a.ExamenFinalAprobado ? "Aprobado" : "Pendiente")}");
        }

        static void MostrarCursos()
        {
            Titulo("LISTADO DE CURSOS");
            foreach (var c in _svc.ListarCursos())
                Console.WriteLine($"  [{c.Id}] {c}  |  Docente: {c.Docente}");
        }

        static void MostrarListaEspera()
        {
            Titulo("LISTA DE ESPERA");
            MostrarCursos();
            int cursoId = LeerEntero("ID del curso");
            var lista   = _svc.ListarEsperaParaCurso(cursoId);
            if (!lista.Any()) { Console.WriteLine("  Lista de espera vacía."); return; }
            foreach (var e in lista)
                Console.WriteLine($"  Pos {e.Posicion}: {e.Alumno} – desde {e.FechaIngreso:dd/MM/yyyy}");
        }

        // ── HELPERS DE CONSOLA ────────────────────────────────

        static string Leer(string etiqueta)
        {
            Console.Write($"  {etiqueta}: ");
            return Console.ReadLine()?.Trim() ?? "";
        }

        static int LeerEntero(string etiqueta)
        {
            Console.Write($"  {etiqueta}: ");
            return int.TryParse(Console.ReadLine(), out int v) ? v : 0;
        }

        static void Titulo(string texto)
        {
            Console.WriteLine();
            LineaSimple();
            Console.WriteLine($"  {texto}");
            LineaSimple();
        }

        static void Exito(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n  ✔ {msg}");
            Console.ResetColor();
        }

        static void Error(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n  ✘ {msg}");
            Console.ResetColor();
        }

        static void LineaSimple() => Console.WriteLine(new string('─', 50));
        static void LineaDoble()  => Console.WriteLine(new string('═', 50));
        static void Centrar(string t) =>
            Console.WriteLine(t.PadLeft((50 + t.Length) / 2).PadRight(50));
    }
}
