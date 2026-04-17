// ============================================================
//  Instituto Terciario - Capa de Servicios (Lógica de negocio)
// ============================================================

using System;
using System.Collections.Generic;
using System.Linq;
using InstitutoTerciario.Models;
using InstitutoTerciario.Data;

namespace InstitutoTerciario.Services
{
    public class InstitutoService
    {
        private readonly Repositorio _repo;

        public InstitutoService(Repositorio repo) => _repo = repo;

        // ── REGISTRAR POSTULANTE ─────────────────────────────
        public (bool Ok, string Mensaje, Postulante Postulante) RegistrarPostulante(
            string nombre, string apellido, string dni)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return (false, "El nombre no puede estar vacío.", null);
            if (string.IsNullOrWhiteSpace(apellido))
                return (false, "El apellido no puede estar vacío.", null);
            if (string.IsNullOrWhiteSpace(dni) || dni.Length < 8 || !dni.All(char.IsDigit))
                return (false, "DNI inválido. Debe contener entre 7 y 8 dígitos numéricos.", null);
            if (_repo.ExisteDNI(dni))
                return (false, $"Ya existe un registro con el DNI {dni}.", null);

            var p = _repo.AgregarPostulante(nombre.Trim(), apellido.Trim(), dni.Trim());
            return (true, $"Postulante registrado: {p}", p);
        }

        // ── PROCESAR INSCRIPCIÓN ─────────────────────────────
        public (bool Ok, string Mensaje, Inscripcion Inscripcion) ProcesarInscripcion(
            Postulante postulante, int cursoId, ModalidadPago modalidad, bool aceptaListaEspera = false)
        {
            var curso = _repo.Cursos.FirstOrDefault(c => c.Id == cursoId);
            if (curso == null)
                return (false, "Curso no encontrado.", null);

            // Convertir postulante a alumno
            var alumno = _repo.ConvertirAAlumno(postulante);

            // Sin cupo disponible
            if (!curso.HayCupo())
            {
                if (aceptaListaEspera)
                {
                    var entrada = _repo.AgregarAListaEspera(alumno, curso);
                    return (false,
                        $"Sin cupo disponible. {alumno} fue anotado en lista de espera " +
                        $"(posición {entrada.Posicion}).", null);
                }
                return (false, "Sin cupo disponible. El alumno no solicitó lista de espera.", null);
            }

            // Calcular pago
            var pago = Pago.Calcular(curso.Precio, modalidad);

            // Crear y confirmar inscripción
            var inscripcion = _repo.CrearInscripcion(alumno, curso);
            _repo.ConfirmarInscripcion(inscripcion, pago);

            return (true,
                $"Inscripción confirmada. Legajo asignado: {alumno.NroAlumno}\n" +
                inscripcion.GenerarComprobante(), inscripcion);
        }

        // ── REGISTRAR ASISTENCIA ─────────────────────────────
        public string RegistrarAsistencia(int cursoId, List<(int NroAlumno, bool Presente)> asistencias)
        {
            var curso = _repo.Cursos.FirstOrDefault(c => c.Id == cursoId);
            if (curso == null) return "Curso no encontrado.";
            if (curso.Docente == null) return "El curso no tiene docente asignado.";

            var planilla = _repo.CrearPlanilla(curso);

            foreach (var (nro, presente) in asistencias)
            {
                var alumno = _repo.BuscarAlumnoPorLegajo(nro);
                if (alumno != null)
                    planilla.Registros.Add(new RegistroAsistencia { Alumno = alumno, Presente = presente });
            }

            curso.Docente.FirmarPlanillaAsistencia(planilla);

            // Recalcular porcentaje de asistencia de cada alumno
            ActualizarPorcentajesAsistencia(curso);
            _repo.Guardar();

            return $"Planilla registrada. Presentes: {planilla.ContarPresentes()}/{planilla.Registros.Count}. " +
                   $"Firmada por: {planilla.FirmaDocente}";
        }

        private void ActualizarPorcentajesAsistencia(Curso curso)
        {
            int totalClases = curso.Planillas.Count(p => p.Firmada);
            if (totalClases == 0) return;

            var alumnosDelCurso = _repo.Inscripciones
                .Where(i => i.Curso.Id == curso.Id && i.Estado == EstadoInscripcion.Confirmada)
                .Select(i => i.Alumno)
                .ToList();

            foreach (var alumno in alumnosDelCurso)
            {
                int presencias = curso.Planillas
                    .SelectMany(p => p.Registros)
                    .Count(r => r.Alumno.Id == alumno.Id && r.Presente);
                alumno.PorcentajeAsistencia = (double)presencias / totalClases * 100.0;
            }
        }

        // ── REGISTRAR RESULTADO DE EXAMEN ────────────────────
        public string RegistrarExamen(int nroAlumno, bool aprobado)
        {
            var alumno = _repo.BuscarAlumnoPorLegajo(nroAlumno);
            if (alumno == null) return $"Alumno con legajo {nroAlumno} no encontrado.";
            alumno.ExamenFinalAprobado = aprobado;
            _repo.Guardar();
            return $"Examen registrado para {alumno}: {(aprobado ? "APROBADO" : "DESAPROBADO")}";
        }

        // ── EMITIR CERTIFICADO ───────────────────────────────
        public (bool Ok, string Mensaje) EmitirCertificado(int nroAlumno, int cursoId)
        {
            var alumno = _repo.BuscarAlumnoPorLegajo(nroAlumno);
            if (alumno == null) return (false, $"Alumno {nroAlumno} no encontrado.");

            var curso = _repo.Cursos.FirstOrDefault(c => c.Id == cursoId);
            if (curso == null) return (false, "Curso no encontrado.");

            if (!alumno.PuedeRecibirCertificado())
                return (false,
                    $"No cumple requisitos. Asistencia: {alumno.PorcentajeAsistencia:F1}% " +
                    $"(mínimo 80%). Examen: {(alumno.ExamenFinalAprobado ? "aprobado" : "no aprobado")}.");

            try
            {
                var cert = _repo.EmitirCertificado(alumno, curso);
                return (true, cert.ToString());
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        // ── CONSULTAS ────────────────────────────────────────
        public List<Curso> ListarCursos() => _repo.Cursos;

        public List<Alumno> ListarAlumnos() => _repo.Alumnos;

        public List<EntradaListaEspera> ListarEsperaParaCurso(int cursoId) =>
            _repo.ListaEspera.Where(e => e.Curso.Id == cursoId).OrderBy(e => e.Posicion).ToList();
    }
}
