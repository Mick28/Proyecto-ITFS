// ============================================================
//  Instituto Terciario - Repositorio con persistencia JSON
//  Mantiene la estructura original del proyecto y reemplaza
//  la simulación de BD por almacenamiento real en archivo.
// ============================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using InstitutoTerciario.Models;

namespace InstitutoTerciario.Data
{
    public class Repositorio
    {
        private readonly string _dataDirectory;
        private readonly string _dataFilePath;
        private readonly JsonSerializerOptions _jsonOptions;

        // Contadores para IDs autoincrementales
        private int _nextPostulanteId   = 1;
        private int _nextAlumnoId       = 1;
        private int _nextNroAlumno      = 1001;
        private int _nextCursoId        = 1;
        private int _nextDocenteId      = 1;
        private int _nextInscripcionId  = 1;
        private int _nextPagoId         = 1;
        private int _nextCertificadoId  = 1;
        private int _nextListaEsperaId  = 1;
        private int _nextPlanillaId     = 1;

        // Colecciones
        public List<Postulante>         Postulantes   { get; private set; } = new();
        public List<Alumno>             Alumnos       { get; private set; } = new();
        public List<Docente>            Docentes      { get; private set; } = new();
        public List<Curso>              Cursos        { get; private set; } = new();
        public List<Inscripcion>        Inscripciones { get; private set; } = new();
        public List<Pago>               Pagos         { get; private set; } = new();
        public List<Certificado>        Certificados  { get; private set; } = new();
        public List<EntradaListaEspera> ListaEspera   { get; private set; } = new();
        public List<PlanillaAsistencia> Planillas     { get; private set; } = new();

        public Repositorio()
        {
            _dataDirectory = Path.Combine(AppContext.BaseDirectory, "DataStore");
            _dataFilePath = Path.Combine(_dataDirectory, "instituto_terciario.json");
            Directory.CreateDirectory(_dataDirectory);

            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                ReferenceHandler = ReferenceHandler.Preserve
            };

            Cargar();
        }

        public void Guardar()
        {
            var state = new RepositorioState
            {
                NextPostulanteId = _nextPostulanteId,
                NextAlumnoId = _nextAlumnoId,
                NextNroAlumno = _nextNroAlumno,
                NextCursoId = _nextCursoId,
                NextDocenteId = _nextDocenteId,
                NextInscripcionId = _nextInscripcionId,
                NextPagoId = _nextPagoId,
                NextCertificadoId = _nextCertificadoId,
                NextListaEsperaId = _nextListaEsperaId,
                NextPlanillaId = _nextPlanillaId,
                Postulantes = Postulantes,
                Alumnos = Alumnos,
                Docentes = Docentes,
                Cursos = Cursos,
                Inscripciones = Inscripciones,
                Pagos = Pagos,
                Certificados = Certificados,
                ListaEspera = ListaEspera,
                Planillas = Planillas
            };

            var json = JsonSerializer.Serialize(state, _jsonOptions);
            File.WriteAllText(_dataFilePath, json);
        }

        private void Cargar()
        {
            if (!File.Exists(_dataFilePath))
                return;

            var json = File.ReadAllText(_dataFilePath);
            if (string.IsNullOrWhiteSpace(json))
                return;

            var state = JsonSerializer.Deserialize<RepositorioState>(json, _jsonOptions);
            if (state == null)
                return;

            _nextPostulanteId = state.NextPostulanteId;
            _nextAlumnoId = state.NextAlumnoId;
            _nextNroAlumno = state.NextNroAlumno;
            _nextCursoId = state.NextCursoId;
            _nextDocenteId = state.NextDocenteId;
            _nextInscripcionId = state.NextInscripcionId;
            _nextPagoId = state.NextPagoId;
            _nextCertificadoId = state.NextCertificadoId;
            _nextListaEsperaId = state.NextListaEsperaId;
            _nextPlanillaId = state.NextPlanillaId;

            Postulantes = state.Postulantes ?? new List<Postulante>();
            Alumnos = state.Alumnos ?? new List<Alumno>();
            Docentes = state.Docentes ?? new List<Docente>();
            Cursos = state.Cursos ?? new List<Curso>();
            Inscripciones = state.Inscripciones ?? new List<Inscripcion>();
            Pagos = state.Pagos ?? new List<Pago>();
            Certificados = state.Certificados ?? new List<Certificado>();
            ListaEspera = state.ListaEspera ?? new List<EntradaListaEspera>();
            Planillas = state.Planillas ?? new List<PlanillaAsistencia>();
        }

        public bool TieneDatos() =>
            Postulantes.Any() || Alumnos.Any() || Docentes.Any() || Cursos.Any() ||
            Inscripciones.Any() || Pagos.Any() || Certificados.Any() || ListaEspera.Any() || Planillas.Any();

        // ── POSTULANTES ──────────────────────────────────────
        public Postulante AgregarPostulante(string nombre, string apellido, string dni)
        {
            var p = new Postulante(nombre, apellido, dni) { Id = _nextPostulanteId++ };
            Postulantes.Add(p);
            Guardar();
            return p;
        }

        public bool ExisteDNI(string dni) =>
            Postulantes.Any(p => p.DNI == dni) || Alumnos.Any(a => a.DNI == dni);

        // ── ALUMNOS ──────────────────────────────────────────
        public Alumno ConvertirAAlumno(Postulante postulante)
        {
            var alumno = new Alumno(postulante, _nextNroAlumno++)
            {
                Id = _nextAlumnoId++
            };
            Alumnos.Add(alumno);
            Postulantes.Remove(postulante);
            Guardar();
            return alumno;
        }

        public Alumno BuscarAlumnoPorLegajo(int nro) =>
            Alumnos.FirstOrDefault(a => a.NroAlumno == nro);

        public Alumno BuscarAlumnoPorDNI(string dni) =>
            Alumnos.FirstOrDefault(a => a.DNI == dni);

        // ── CURSOS ───────────────────────────────────────────
        public Curso AgregarCurso(string nombre, string descripcion,
                                   int cupo, decimal precio, Docente docente)
        {
            var c = new Curso
            {
                Id = _nextCursoId++,
                Nombre = nombre,
                Descripcion = descripcion,
                CupoMaximo = cupo,
                CupoDisponible = cupo,
                Precio = precio,
                Docente = docente
            };
            Cursos.Add(c);
            Guardar();
            return c;
        }

        // ── DOCENTES ─────────────────────────────────────────
        public Docente AgregarDocente(string nombre, string apellido,
                                       string dni, string especialidad)
        {
            var d = new Docente
            {
                Id = _nextDocenteId++,
                Nombre = nombre,
                Apellido = apellido,
                DNI = dni,
                Especialidad = especialidad
            };
            Docentes.Add(d);
            Guardar();
            return d;
        }

        // ── INSCRIPCIONES ────────────────────────────────────
        public Inscripcion CrearInscripcion(Alumno alumno, Curso curso)
        {
            var i = new Inscripcion
            {
                Id = _nextInscripcionId++,
                Alumno = alumno,
                Curso = curso,
                FechaInscripcion = DateTime.Now,
                PrecioVigente = curso.Precio
            };
            Inscripciones.Add(i);
            Guardar();
            return i;
        }

        public void ConfirmarInscripcion(Inscripcion inscripcion, Pago pago)
        {
            pago.Id = _nextPagoId++;
            Pagos.Add(pago);
            inscripcion.Confirmar(pago);
            inscripcion.Curso.CupoDisponible--;
            Guardar();
        }

        // ── LISTA DE ESPERA ──────────────────────────────────
        public EntradaListaEspera AgregarAListaEspera(Alumno alumno, Curso curso)
        {
            int pos = ListaEspera.Count(e => e.Curso.Id == curso.Id) + 1;
            var entrada = new EntradaListaEspera
            {
                Id = _nextListaEsperaId++,
                Alumno = alumno,
                Curso = curso,
                FechaIngreso = DateTime.Now,
                Posicion = pos
            };
            ListaEspera.Add(entrada);
            Guardar();
            return entrada;
        }

        // ── CERTIFICADOS ─────────────────────────────────────
        public Certificado EmitirCertificado(Alumno alumno, Curso curso)
        {
            var cert = Certificado.Emitir(alumno, curso);
            cert.Id = _nextCertificadoId++;
            Certificados.Add(cert);
            Guardar();
            return cert;
        }

        // ── PLANILLAS ────────────────────────────────────────
        public PlanillaAsistencia CrearPlanilla(Curso curso)
        {
            var p = new PlanillaAsistencia
            {
                Id = _nextPlanillaId++,
                Curso = curso,
                Fecha = DateTime.Now
            };
            curso.Planillas.Add(p);
            Planillas.Add(p);
            Guardar();
            return p;
        }

        // ── DATOS DE MUESTRA ─────────────────────────────────
        public void CargarDatosDePrueba()
        {
            if (TieneDatos())
                return;

            var doc1 = AgregarDocente("Ana", "García", "20111111", "Programación");
            var doc2 = AgregarDocente("Luis", "Martínez", "20222222", "Diseño Web");
            var doc3 = AgregarDocente("María", "López", "20333333", "Base de Datos");

            AgregarCurso("Programación en C#", "Introducción a C# y .NET", 20, 15000m, doc1);
            AgregarCurso("Diseño Web", "HTML, CSS y JavaScript", 15, 12000m, doc2);
            AgregarCurso("Base de Datos", "SQL y modelado relacional", 18, 13500m, doc3);
            AgregarCurso("Desarrollo Mobile", "Apps con .NET MAUI", 10, 18000m, doc1);

            Guardar();
        }

        private class RepositorioState
        {
            public int NextPostulanteId { get; set; } = 1;
            public int NextAlumnoId { get; set; } = 1;
            public int NextNroAlumno { get; set; } = 1001;
            public int NextCursoId { get; set; } = 1;
            public int NextDocenteId { get; set; } = 1;
            public int NextInscripcionId { get; set; } = 1;
            public int NextPagoId { get; set; } = 1;
            public int NextCertificadoId { get; set; } = 1;
            public int NextListaEsperaId { get; set; } = 1;
            public int NextPlanillaId { get; set; } = 1;
            public List<Postulante> Postulantes { get; set; } = new();
            public List<Alumno> Alumnos { get; set; } = new();
            public List<Docente> Docentes { get; set; } = new();
            public List<Curso> Cursos { get; set; } = new();
            public List<Inscripcion> Inscripciones { get; set; } = new();
            public List<Pago> Pagos { get; set; } = new();
            public List<Certificado> Certificados { get; set; } = new();
            public List<EntradaListaEspera> ListaEspera { get; set; } = new();
            public List<PlanillaAsistencia> Planillas { get; set; } = new();
        }
    }
}
