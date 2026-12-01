using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using TPINT_GRUPO_10_PR3.Entidades;

namespace TPINT_GRUPO_10_PR3.Datos
{
    public class TurnoDAL
    {
        private readonly AccesoDatos datos = new AccesoDatos();

        public void Agregar(Turno turno)
        {
            if (turno == null)
                throw new ArgumentException("Los datos del turno son invalidos.");

            try
            {
                datos.IniciarTransaccion();

                datos.SetearConsulta(
                    "SELECT hm.HoraInicio, hm.HoraFin " +
                    "FROM HorarioMedico hm " +
                    "INNER JOIN Medico m ON hm.IdMedico = m.IdMedico " +
                    "INNER JOIN Persona p ON m.IdMedico = p.IdPersona " +
                    "WHERE hm.IdMedico = @IdMedico " +
                    "AND hm.Dia = @Dia " +
                    "AND hm.EstadoHorario = 1 " +
                    "AND m.EstadoMedico = 1 " +
                    "AND p.Estado = 1");

                datos.SetearParametro("@IdMedico", turno.IdMedico);
                datos.SetearParametro("@Dia", (int)turno.FechaTurno.DayOfWeek);

                datos.EjecutarLectura();

                bool horarioValido = false;
                TimeSpan duracionTurno = TimeSpan.FromHours(1);

                while (datos.Lector.Read())
                {
                    TimeSpan horaInicio = (TimeSpan)datos.Lector["HoraInicio"];
                    TimeSpan horaFin = (TimeSpan)datos.Lector["HoraFin"];

                    if (turno.HoraTurno >= horaInicio &&
                        turno.HoraTurno.Add(duracionTurno) <= horaFin &&
                        (turno.HoraTurno - horaInicio).Ticks % duracionTurno.Ticks == 0)
                    {
                        horarioValido = true;
                        break;
                    }
                }

                datos.CerrarConexion();

                if (!horarioValido)
                    throw new InvalidOperationException("La hora seleccionada no corresponde a un bloque de 1 hora valido dentro del horario del medico.");

                     datos.SetearConsulta(
                    "SELECT TOP 1 Pac.IdPaciente " +
                    "FROM Paciente pac " + 
                    "INNER JOIN Persona p ON pac.IdPersona = p.IdPersona " +
                    "WHERE pac.IdPaciente = @IdPaciente " +
                    "AND pac.EstadoPaciente = @EstadoPaciente " +
                    "AND p.Estado = @Estado " +
                    "ORDER BY CASE WHEN pac.IdPaciente = @IdPaciente THEN 0 ELSE 1 END");

                    datos.SetearParametro("@IdPaciente", turno.IdPaciente);
                    datos.SetearParametro("@EstadoPaciente", true);
                    datos.SetearParametro("@Estado", turno.EstadoTurno);

                    datos.EjecutarLectura();

                    int idPacienteReal = 0;
                if (datos.Lector.Read())
                    {
                    idPacienteReal = (int)datos.Lector["IdPaciente"];
                    }

                    datos.CerrarConexion();

                if (idPacienteReal == 0)
                    {
                    datos.SetearConsulta(
                    "SELECT TOP 1 pac.IdPaciente " +
                    "FROM Paciente pac " +
                    "INNER JOIN Persona p ON pac.IdPersona = p.IdPersona " +
                    "WHERE pac.IdPersona = @IdPaciente " +
                    "AND pac.EstadoPaciente = @EstadoPaciente " +
                    "AND p.Estado = @Estado");

                    datos.SetearParametro("@IdPaciente", turno.IdPaciente);
                    datos.SetearParametro("@EstadoPaciente", true);
                    datos.SetearParametro("@Estado", turno.EstadoTurno);

                    datos.EjecutarLectura();

                 if (datos.Lector.Read())
                    {
                    idPacienteReal = (int)datos.Lector["IdPaciente"];
                     }

                    datos.CerrarConexion();
                    }

                if (idPacienteReal <= 0)
                    throw new InvalidOperationException("El paciente seleccionado no está activo o no existe.");

                datos.SetearConsulta(
                    "SELECT COUNT(1) FROM Turno " +
                    "WHERE IdMedico = @IdMedico " +
                    "AND CAST(FechaTurno AS DATE) = @Fecha " +
                    "AND HoraTurno = @Hora " +
                    "AND EstadoTurno = 1");

                datos.SetearParametro("@IdMedico", turno.IdMedico);
                datos.SetearParametro("@Fecha", turno.FechaTurno.Date);
                datos.SetearParametro("@Hora", turno.HoraTurno);

                if (datos.EjecutarScalar() > 0)
                    throw new InvalidOperationException("El medico ya tiene un turno asignado en ese dia y horario.");

                datos.SetearConsulta(
                    "INSERT INTO Turno " +
                    "(IdMedico, IdPaciente, FechaTurno, HoraTurno, Asistencia, Observacion, EstadoTurno) " +
                    "VALUES " +
                    "(@IdMedico, @IdPaciente, @FechaTurno, @HoraTurno, NULL, @Observacion, 1)");

                datos.SetearParametro("@IdMedico", turno.IdMedico);
                datos.SetearParametro("@IdPaciente",  idPacienteReal);
                datos.SetearParametro("@FechaTurno", turno.FechaTurno.Date);
                datos.SetearParametro("@HoraTurno", turno.HoraTurno);
                datos.SetearParametro("@Observacion",
                    string.IsNullOrWhiteSpace(turno.Observacion) ? (object)DBNull.Value : turno.Observacion.Trim());

                datos.EjecutarAccion();
                datos.ConfirmarTransaccion();
            }
            catch
            {
                datos.CancelarTransaccion();
                throw;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public List<TimeSpan> ObtenerHorariosDisponibles(int idMedico, DateTime fecha)
        {
            List<TimeSpan> disponibles = new List<TimeSpan>();

            try
            {
                datos.SetearConsulta(
                    "SELECT hm.HoraInicio, hm.HoraFin " +
                    "FROM HorarioMedico hm " +
                    "INNER JOIN Medico m ON hm.IdMedico = m.IdMedico " +
                    "INNER JOIN Persona p ON m.IdMedico = p.IdPersona " +
                    "WHERE hm.IdMedico = @IdMedico " +
                    "AND hm.Dia = @Dia " +
                    "AND hm.EstadoHorario = 1 " +
                    "AND m.EstadoMedico = 1 " +
                    "AND p.Estado = 1 " +
                    "ORDER BY hm.HoraInicio ASC");

                datos.SetearParametro("@IdMedico", idMedico);
                datos.SetearParametro("@Dia", (int)fecha.DayOfWeek);

                datos.EjecutarLectura();

                List<Tuple<TimeSpan, TimeSpan>> franjas = new List<Tuple<TimeSpan, TimeSpan>>();
                while (datos.Lector.Read())
                {
                    franjas.Add(Tuple.Create(
                        (TimeSpan)datos.Lector["HoraInicio"],
                        (TimeSpan)datos.Lector["HoraFin"]
                    ));
                }

                datos.CerrarConexion();

                if (franjas.Count == 0)
                    return disponibles;

                List<TimeSpan> ocupadas = new List<TimeSpan>();

                datos.SetearConsulta(
                    "SELECT HoraTurno FROM Turno " +
                    "WHERE IdMedico = @IdMedico " +
                    "AND CAST(FechaTurno AS DATE) = @Fecha " +
                    "AND EstadoTurno = 1");

                datos.SetearParametro("@IdMedico", idMedico);
                datos.SetearParametro("@Fecha", fecha.Date);

                datos.EjecutarLectura();

                while (datos.Lector.Read())
                {
                    if (datos.Lector["HoraTurno"] != DBNull.Value)
                        ocupadas.Add((TimeSpan)datos.Lector["HoraTurno"]);
                }

                datos.CerrarConexion();

                TimeSpan intervalo = TimeSpan.FromHours(1);

                foreach (var franja in franjas)
                {
                    for (TimeSpan hora = franja.Item1;
                         hora.Add(intervalo) <= franja.Item2;
                         hora = hora.Add(intervalo))
                    {
                        if (!ocupadas.Contains(hora) && !disponibles.Contains(hora))
                            disponibles.Add(hora);
                    }
                }

                return disponibles;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        //metodo para verificar si existe un turno para un medico en una fecha y hora especifica

        public bool ExisteTurno(int idMedico, DateTime fecha, TimeSpan hora)
        {
            try
            {
                datos.SetearConsulta(
                    "SELECT COUNT(1) FROM Turno " +
                    "WHERE IdMedico = @IdMedico " +
                    "AND CAST(FechaTurno AS DATE) = @Fecha " +
                    "AND HoraTurno = @Hora " +
                    "AND EstadoTurno = 1");

                datos.SetearParametro("@IdMedico", idMedico);
                datos.SetearParametro("@Fecha", fecha.Date);
                datos.SetearParametro("@Hora", hora);

                return datos.EjecutarScalar() > 0;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public DataTable ListarGrilla(

            int? idMedico,

            string nombreMedico,

            string textoBusqueda,

            string estadoTurno,

            DateTime? fechaDesde,

            DateTime? fechaHasta)

        {
            DataTable dt = new DataTable();

            try
            {
                string sql =
                    "SELECT " +
                    "t.IdTurno, " +
                    "t.FechaTurno AS FechadelTurno, " +
                    "(LEFT(CONVERT(varchar(8), t.HoraTurno, 108), 5) + ' - ' + " +
                    "LEFT(CONVERT(varchar(8), DATEADD(HOUR, 1, t.HoraTurno), 108), 5)) AS HorariodelTurno, " +
                    "perpac.Nombre AS NombrePaciente, " +
                    "perpac.Apellido AS ApellidoPaciente, " +
                    "esp.NombreEspecialidad AS EspecialidadMedico, " +
                    "perMed.Apellido + ', ' + perMed.Nombre AS NombreMedico, " +
                    "CASE " +
                    "  WHEN t.Asistencia IS NULL THEN 'Pendiente' " +
                    "  WHEN t.Asistencia = 1 THEN 'Presente' " +
                    "  ELSE 'Ausente' " +
                    "END AS Estado, " +
                    "t.Asistencia, " +
                    "ISNULL(t.Observacion, '') AS Observaciones " +
                    "FROM Turno t " +
                    "INNER JOIN Paciente pac ON t.IdPaciente = pac.IdPaciente " +
                    "INNER JOIN Persona perpac ON pac.IdPersona = perpac.IdPersona " +
                    "INNER JOIN Medico med ON t.IdMedico = med.IdMedico " +
                    "INNER JOIN Persona perMed ON med.IdMedico = perMed.IdPersona " +
                    "INNER JOIN Especialidad esp ON med.IdEspecialidad = esp.IdEspecialidad " +
                    "WHERE t.EstadoTurno = 1 ";

                List<SqlParameter> parametros = new List<SqlParameter>();

                if (idMedico.HasValue && idMedico.Value > 0)
                {
                    sql += "AND t.IdMedico = @IdMedico ";
                    parametros.Add(new SqlParameter("@IdMedico", idMedico.Value));
                }

                if (!string.IsNullOrWhiteSpace(nombreMedico))
                {
                    sql += "AND (perMed.Nombre LIKE @NombreMedico OR perMed.Apellido LIKE @NombreMedico) ";
                    parametros.Add(new SqlParameter("@NombreMedico", "%" + nombreMedico.Trim() + "%"));
                }

                if (!string.IsNullOrWhiteSpace(textoBusqueda))
                {
                    sql += "AND (perpac.Nombre LIKE @Busqueda OR perpac.Apellido LIKE @Busqueda OR perpac.Dni LIKE @Busqueda) ";
                    parametros.Add(new SqlParameter("@Busqueda", "%" + textoBusqueda.Trim() + "%"));
                }

                if (!string.IsNullOrWhiteSpace(estadoTurno) && estadoTurno != "Todos los estados")
                {
                    switch (estadoTurno.Trim())
                    {
                        case "Pendiente":
                            sql += "AND t.Asistencia IS NULL ";
                            break;
                        case "Presente":
                            sql += "AND t.Asistencia = 1 ";
                            break;
                        case "Ausente":
                            sql += "AND t.Asistencia = 0 ";
                            break;
                    }
                }

                if (fechaDesde.HasValue)
                {
                    sql += "AND CAST(t.FechaTurno AS DATE) >= @FechaDesde ";
                    parametros.Add(new SqlParameter("@FechaDesde", fechaDesde.Value.Date));
                }

                if (fechaHasta.HasValue)
                {
                    sql += "AND CAST(t.FechaTurno AS DATE) <= @FechaHasta ";
                    parametros.Add(new SqlParameter("@FechaHasta", fechaHasta.Value.Date));
                }

                sql += "ORDER BY t.FechaTurno ASC, t.HoraTurno ASC";

                datos.SetearConsulta(sql);
                foreach (SqlParameter p in parametros)
                {
                    datos.SetearParametro(p.ParameterName, p.Value);
                }

                datos.EjecutarLectura();
                dt.Load(datos.Lector);
                return dt;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        //metodo para actualizar la asistencia y observacion de un turno dentro del gridview de listar turnos

        public bool ActualizarAsistenciaObservacion(int idTurno, bool? asistencia, string observacion)
        {
            try
            {
                datos.SetearConsulta(
                    "UPDATE Turno SET " +
                    "Asistencia = @Asistencia, " +
                    "Observacion = @Observacion " +
                    "WHERE IdTurno = @IdTurno AND EstadoTurno = 1");

                datos.SetearParametro("@IdTurno", idTurno);
                datos.SetearParametro("@Asistencia", asistencia.HasValue ? (object)asistencia.Value : DBNull.Value);
                datos.SetearParametro("@Observacion",
                    string.IsNullOrWhiteSpace(observacion) ? (object)DBNull.Value : observacion.Trim());

                datos.EjecutarAccion();
                return true;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }


        public bool BajaLogica(int idTurno)
        {
            try
            {
                datos.SetearConsulta(
                    "UPDATE Turno SET EstadoTurno = 0 WHERE IdTurno = @IdTurno AND EstadoTurno = 1");
                datos.SetearParametro("@IdTurno", idTurno);

                datos.EjecutarAccion();
                return true;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        // metodo para cargar y rellenar el gridview de listar turnos 

        public DataTable ListarTurnos(string busqueda = "", string estado = "", DateTime? fechaDesde = null, DateTime? fechaHasta = null)
        {
            DataTable dt = new DataTable();

            try
            {
                string consulta = @"
            SELECT 
                t.IdTurno,
                t.FechaTurno AS FechadelTurno,
                CONVERT(VARCHAR(5), t.HoraTurno, 108) + ' - ' + CONVERT(VARCHAR(5), DATEADD(HOUR, 1, t.HoraTurno), 108) AS HorariodelTurno,
                perPac.Nombre + ', ' + perPac.Apellido AS NombrePaciente,
                esp.NombreEspecialidad AS EspecialidadMedico,
                perMed.Nombre + ', ' + perMed.Apellido AS NombreMedico,
                CASE 
                    WHEN t.Asistencia IS NULL THEN 'Pendiente'
                    WHEN t.Asistencia = 1 THEN 'Presente'
                    ELSE 'Ausente'
                END AS Estado,
                ISNULL(t.Observacion, '') AS Observaciones
            FROM Turno t
            INNER JOIN Paciente pac ON t.IdPaciente = pac.IdPaciente
            INNER JOIN Persona perPac ON pac.IdPersona = perPac.IdPersona
            INNER JOIN Medico med ON t.IdMedico = med.IdMedico
            INNER JOIN Persona perMed ON med.IdMedico = perMed.IdPersona
            INNER JOIN Especialidad esp ON med.IdEspecialidad = esp.IdEspecialidad
            WHERE t.EstadoTurno = 1 ";

                if (!string.IsNullOrWhiteSpace(busqueda))
                {
                    consulta += " AND (perPac.Nombre LIKE @Busqueda OR perPac.Apellido LIKE @Busqueda OR perPac.Dni LIKE @Busqueda) ";
                }

                if (!string.IsNullOrWhiteSpace(estado) && estado != "Todos los estados")
                {
                    if (estado == "Pendiente")
                        consulta += " AND t.Asistencia IS NULL ";
                    else if (estado == "Presente")
                        consulta += " AND t.Asistencia = 1 ";
                    else if (estado == "Ausente")
                        consulta += " AND t.Asistencia = 0 ";
                }

                if (fechaDesde.HasValue)
                {
                    consulta += " AND t.FechaTurno >= @FechaDesde ";
                }

                if (fechaHasta.HasValue)
                {
                    consulta += " AND t.FechaTurno <= @FechaHasta ";
                }

                consulta += " ORDER BY t.FechaTurno ASC, t.HoraTurno ASC";

                datos.SetearConsulta(consulta);

                if (!string.IsNullOrWhiteSpace(busqueda))
                    datos.SetearParametro("@Busqueda", "%" + busqueda.Trim() + "%");

                if (fechaDesde.HasValue)
                    datos.SetearParametro("@FechaDesde", fechaDesde.Value.Date);

                if (fechaHasta.HasValue)
                    datos.SetearParametro("@FechaHasta", fechaHasta.Value.Date);

                datos.EjecutarLectura();
                dt.Load(datos.Lector);
                return dt;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }


        public void ActualizarObservacion(int idTurno, string observacion)
        {
            try
            {
                datos.SetearConsulta(@"
            UPDATE Turno 
            SET Observacion = @Observacion
            WHERE IdTurno = @IdTurno AND EstadoTurno = 1");

                datos.SetearParametro("@Observacion", string.IsNullOrWhiteSpace(observacion) ? (object)DBNull.Value : observacion.Trim());
                datos.SetearParametro("@IdTurno", idTurno);

                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }
        public bool? ObtenerAsistencia(int idTurno)
        {
            try
            {
                datos.SetearConsulta("SELECT Asistencia FROM Turno WHERE IdTurno = @IdTurno AND EstadoTurno = 1");
                datos.SetearParametro("@IdTurno", idTurno);
                datos.EjecutarLectura();

                if (datos.Lector.Read() && datos.Lector["Asistencia"] != DBNull.Value)
                    return (bool)datos.Lector["Asistencia"];

                return null;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }
        public DataTable TurnosxMedico(int idMedico)
        {
            DataTable dt = new DataTable();

            try
            {
                datos.SetearConsulta(

                    "SELECT " +
                    "t.IdTurno, " +
                    "t.FechaTurno AS Fecha, " +
                    "CONVERT(VARCHAR(5), t.HoraTurno, 108) AS Hora, " +
                    "perpac.Nombre + ', ' + perpac.Apellido AS Paciente, " +
                    "CASE " +
                    "  WHEN t.Asistencia IS NULL THEN 'Pendiente' " +
                    "  WHEN t.Asistencia = 1 THEN 'Presente' " +
                    "  ELSE 'Ausente' " +
                    "END AS Estado, " +
                    "ISNULL(t.Observacion, '') AS Observacion " +
                    "FROM Turno t " +
                    "INNER JOIN Paciente pac ON t.IdPaciente = pac.IdPaciente " +
                    "INNER JOIN Persona perpac ON pac.IdPersona = perpac.IdPersona " +
                    "WHERE t.IdMedico = @IdMedico " +
                    "AND t.EstadoTurno = 1 " +
                    "ORDER BY t.FechaTurno ASC, t.HoraTurno ASC");

                datos.SetearParametro("@IdMedico", idMedico);

                datos.EjecutarLectura();

                dt.Load(datos.Lector);

                return dt;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }
    }
    
}
