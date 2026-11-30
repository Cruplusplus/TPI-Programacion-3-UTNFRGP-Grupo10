using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using TPINT_GRUPO_10_PR3.Datos;
using TPINT_GRUPO_10_PR3.Entidades;

namespace TPINT_GRUPO_10_PR3.Negocio
{
    public class TurnoBLL
    {
        private TurnoDAL datos = new TurnoDAL();

        public void Agregar(Turno turno)
        {
            ValidarTurno(turno);

            if (turno.Fecha.Date < DateTime.Today)
                throw new ArgumentException("No se puede asignar un turno en una fecha pasada.");

            List<TimeSpan> horariosDisponibles = datos.ObtenerHorariosDisponibles(
                turno.IdMedico,
                turno.Fecha
            );

            if (!horariosDisponibles.Contains(turno.Hora))
                throw new InvalidOperationException("El horario seleccionado no está disponible.");

            datos.Agregar(turno);
        }

        public List<TimeSpan> ObtenerHorariosDisponibles(int idMedico, DateTime fecha)
        {
            if (idMedico <= 0)
                throw new ArgumentException("El médico seleccionado no es válido.");

            if (fecha == DateTime.MinValue || fecha.Date < DateTime.Today)
                return new List<TimeSpan>();

            return datos.ObtenerHorariosDisponibles(idMedico, fecha);
        }

        public bool ExisteTurno(int idMedico, DateTime fecha, TimeSpan hora)
        {
            if (idMedico <= 0)
                throw new ArgumentException("El médico seleccionado no es válido.");

            return datos.ExisteTurno(idMedico, fecha, hora);
        }

        public DataTable ListarGrilla(
            int? idMedico,
            string nombreMedico,
            string textoBusqueda,
            string estadoTurno,
            DateTime? fechaDesde,
            DateTime? fechaHasta)
        {
            if (fechaDesde.HasValue && fechaHasta.HasValue && fechaDesde.Value.Date > fechaHasta.Value.Date)
                throw new ArgumentException("La fecha desde no puede ser posterior a la fecha hasta.");

            return datos.ListarGrilla(idMedico, nombreMedico, textoBusqueda, estadoTurno, fechaDesde, fechaHasta);
        }

        public bool ActualizarAsistenciaObservacion(
            int idTurno,
            bool? asistencia,
            string observacion,
            out string mensaje)
        {
            mensaje = string.Empty;

            if (idTurno <= 0)
            {
                mensaje = "El turno seleccionado no es válido.";
                return false;
            }

            string obsLimpia = string.IsNullOrWhiteSpace(observacion) ? null : observacion.Trim();

            if (asistencia == true && string.IsNullOrWhiteSpace(obsLimpia))
            {
                mensaje = "Debe ingresar una observación para los pacientes marcados como Presente.";
                return false;
            }

            if (obsLimpia != null && obsLimpia.Length > 100)
            {
                mensaje = "La observación no puede superar los 100 caracteres.";
                return false;
            }

            bool ok = datos.ActualizarAsistenciaObservacion(idTurno, asistencia, obsLimpia);
            mensaje = ok
                ? "Turno actualizado correctamente."
                : "No se pudo actualizar el turno.";
            return ok;
        }

        public bool BajaLogica(int idTurno, out string mensaje)
        {
            mensaje = string.Empty;

            if (idTurno <= 0)
            {
                mensaje = "El turno seleccionado no es válido.";
                return false;
            }

            bool ok = datos.BajaLogica(idTurno);
            mensaje = ok
                ? "Turno dado de baja correctamente."
                : "No se pudo dar de baja el turno.";
            return ok;
        }

        private void ValidarTurno(Turno turno)
        {
            if (turno == null)
                throw new ArgumentException("El turno no puede ser nulo.");

            if (turno.IdMedico <= 0)
                throw new ArgumentException("Debe seleccionar un médico.");

            if (turno.IdPaciente <= 0)
                throw new ArgumentException("Debe seleccionar un paciente.");

            if (turno.Fecha == DateTime.MinValue)
                throw new ArgumentException("Debe ingresar una fecha válida.");

            if (turno.Hora < TimeSpan.Zero || turno.Hora >= TimeSpan.FromDays(1))
                throw new ArgumentException("La hora ingresada no es válida.");
        }

        // Metodos  agregados para ListarTurnos.aspx
        public DataTable ListarTurnos(string busqueda = "", string estado = "", DateTime? fechaDesde = null, DateTime? fechaHasta = null)
        {
            if (fechaDesde.HasValue && fechaHasta.HasValue && fechaDesde.Value.Date > fechaHasta.Value.Date)
            {
                throw new Exception("La fecha 'Desde' no puede ser mayor que la fecha 'Hasta'.");
            }

            return datos.ListarTurnos(busqueda, estado, fechaDesde, fechaHasta);
        }

        public bool ActualizarObservacion(int idTurno, string observacion, out string mensaje)
        {
            mensaje = string.Empty;

            if (idTurno <= 0)
            {
                mensaje = "El turno seleccionado no es válido.";
                return false;
            }

            string obsLimpia = string.IsNullOrWhiteSpace(observacion) ? null : observacion.Trim();

            if (obsLimpia != null && obsLimpia.Length > 100)
            {
                mensaje = "La observación no puede superar los 100 caracteres.";
                return false;
            }

            datos.ActualizarObservacion(idTurno, obsLimpia);
            mensaje = "Observaciones actualizadas correctamente.";
            return true;
        }
    }
}