// ============================================================
//  Instituto Terciario - Modelos del sistema
//  Basado en el Diagrama de Clases UML generado
// ============================================================

using System;
using System.Collections.Generic;

namespace InstitutoTerciario.Models
{
    // ── POSTULANTE ──────────────────────────────────────────
    public class Postulante
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string DNI { get; set; }

        public Postulante() { }
        public Postulante(string nombre, string apellido, string dni)
        {
            Nombre   = nombre;
            Apellido = apellido;
            DNI      = dni;
        }

        public override string ToString() => $"{Apellido}, {Nombre} (DNI: {DNI})";
    }

    // ── ALUMNO ──────────────────────────────────────────────
    public class Alumno
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string DNI { get; set; }
        public int NroAlumno { get; set; }
        public double PorcentajeAsistencia { get; set; }
        public bool ExamenFinalAprobado { get; set; }

        public Alumno() { }
        public Alumno(Postulante p, int nroAlumno)
        {
            Nombre    = p.Nombre;
            Apellido  = p.Apellido;
            DNI       = p.DNI;
            NroAlumno = nroAlumno;
        }

        public bool PuedeRecibirCertificado() =>
            PorcentajeAsistencia >= 80.0 && ExamenFinalAprobado;

        public override string ToString() =>
            $"[{NroAlumno}] {Apellido}, {Nombre}";
    }

    // ── DOCENTE ─────────────────────────────────────────────
    public class Docente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string DNI { get; set; }
        public string Especialidad { get; set; }

        public void FirmarPlanillaAsistencia(PlanillaAsistencia planilla)
        {
            planilla.FirmaDocente = $"{Apellido}, {Nombre}";
            planilla.Firmada      = true;
        }

        public override string ToString() =>
            $"{Apellido}, {Nombre} – {Especialidad}";
    }

    // ── CURSO ───────────────────────────────────────────────
    public class Curso
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int CupoMaximo { get; set; }
        public int CupoDisponible { get; set; }
        public decimal Precio { get; set; }
        public Docente Docente { get; set; }
        public List<PlanillaAsistencia> Planillas { get; set; } = new();

        public bool HayCupo() => CupoDisponible > 0;

        public override string ToString() =>
            $"{Nombre} | Cupo: {CupoDisponible}/{CupoMaximo} | Precio: ${Precio:N2}";
    }

    // ── MODALIDAD DE PAGO ────────────────────────────────────
    public enum ModalidadPago
    {
        Efectivo,          // -25%
        TarjetaUnPago,     // precio vigente
        TarjetaTresCuotas  // +10%
    }

    // ── PAGO ────────────────────────────────────────────────
    public class Pago
    {
        public int Id { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
        public ModalidadPago Modalidad { get; set; }
        public decimal Descuento { get; set; }
        public decimal Recargo { get; set; }
        public decimal MontoFinal { get; set; }

        public static Pago Calcular(decimal precioBase, ModalidadPago modalidad)
        {
            var pago = new Pago
            {
                Monto    = precioBase,
                Fecha    = DateTime.Now,
                Modalidad = modalidad
            };

            switch (modalidad)
            {
                case ModalidadPago.Efectivo:
                    pago.Descuento  = precioBase * 0.25m;
                    pago.MontoFinal = precioBase - pago.Descuento;
                    break;
                case ModalidadPago.TarjetaUnPago:
                    pago.MontoFinal = precioBase;
                    break;
                case ModalidadPago.TarjetaTresCuotas:
                    pago.Recargo    = precioBase * 0.10m;
                    pago.MontoFinal = precioBase + pago.Recargo;
                    break;
            }
            return pago;
        }

        public override string ToString() =>
            $"{Modalidad} | Monto final: ${MontoFinal:N2} | Fecha: {Fecha:dd/MM/yyyy}";
    }

    // ── INSCRIPCION ─────────────────────────────────────────
    public enum EstadoInscripcion { Pendiente, Confirmada, Cancelada }

    public class Inscripcion
    {
        public int Id { get; set; }
        public Alumno Alumno { get; set; }
        public Curso Curso { get; set; }
        public DateTime FechaInscripcion { get; set; }
        public decimal PrecioVigente { get; set; }
        public EstadoInscripcion Estado { get; set; } = EstadoInscripcion.Pendiente;
        public Pago Pago { get; set; }

        public bool Confirmar(Pago pago)
        {
            if (pago == null) return false;
            Pago   = pago;
            Estado = EstadoInscripcion.Confirmada;
            return true;
        }

        public string GenerarComprobante() =>
            $"COMPROBANTE DE INSCRIPCIÓN\n" +
            $"Alumno : {Alumno}\n" +
            $"Curso  : {Curso.Nombre}\n" +
            $"Docente: {Curso.Docente}\n" +
            $"Pago   : {Pago}\n" +
            $"Estado : {Estado}\n" +
            $"Fecha  : {FechaInscripcion:dd/MM/yyyy}";
    }

    // ── LISTA DE ESPERA ──────────────────────────────────────
    public class EntradaListaEspera
    {
        public int Id { get; set; }
        public Alumno Alumno { get; set; }
        public Curso Curso { get; set; }
        public DateTime FechaIngreso { get; set; }
        public int Posicion { get; set; }
        public string Estado { get; set; } = "Esperando";
    }

    // ── PLANILLA DE ASISTENCIA ───────────────────────────────
    public class PlanillaAsistencia
    {
        public int Id { get; set; }
        public Curso Curso { get; set; }
        public DateTime Fecha { get; set; }
        public string FirmaDocente { get; set; }
        public bool Firmada { get; set; }
        public List<RegistroAsistencia> Registros { get; set; } = new();

        public int ContarPresentes() =>
            Registros.FindAll(r => r.Presente).Count;
    }

    public class RegistroAsistencia
    {
        public Alumno Alumno { get; set; }
        public bool Presente { get; set; }
    }

    // ── CERTIFICADO ─────────────────────────────────────────
    public class Certificado
    {
        public int Id { get; set; }
        public Alumno Alumno { get; set; }
        public Curso Curso { get; set; }
        public Docente Docente { get; set; }
        public DateTime FechaEmision { get; set; }
        public double PorcentajeAsistencia { get; set; }

        public static Certificado Emitir(Alumno alumno, Curso curso)
        {
            if (!alumno.PuedeRecibirCertificado())
                throw new InvalidOperationException(
                    "El alumno no cumple los requisitos (80% asistencia + examen aprobado).");

            return new Certificado
            {
                Alumno               = alumno,
                Curso                = curso,
                Docente              = curso.Docente,
                FechaEmision         = DateTime.Now,
                PorcentajeAsistencia = alumno.PorcentajeAsistencia
            };
        }

        public override string ToString() =>
            $"CERTIFICADO\nAlumno: {Alumno}\nCurso : {Curso.Nombre}\n" +
            $"Docente: {Docente}\nAsistencia: {PorcentajeAsistencia:F1}%\n" +
            $"Emitido: {FechaEmision:dd/MM/yyyy}";
    }
}
