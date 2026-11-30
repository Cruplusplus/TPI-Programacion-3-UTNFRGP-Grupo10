<<<<<<< HEAD
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TPINT_GRUPO_10_PR3.Entidades
{
    public class Turno
    {
        public int IdTurno { get; set; }
        public int IdMedico { get; set; }
        public int IdPaciente { get; set; }
        public DateTime FechaTurno { get; set; }
        public TimeSpan HoraTurno { get; set; }
        public int? Asistencia { get; set; } // 0 = Pendiente, 1 = Presente, 2 = Ausente
        public string Observacion { get; set; }
        public bool EstadoTurno { get; set; } // true = Activo, false = Cancelado / Baja lógica

        public Medico Medico { get; set; }
        public Paciente Paciente { get; set; }

        public Turno()
        {
            EstadoTurno = true;
            Medico = new Medico();
            Paciente = new Paciente();
        }

        public Turno(
            int idTurno,
            int idMedico,
            int idPaciente,
            DateTime fechaTurno,
            TimeSpan horaTurno,
            int? asistencia,
            string observacion,
            bool estadoTurno)
        {
            IdTurno = idTurno;
            IdMedico = idMedico;
            IdPaciente = idPaciente;
            FechaTurno = fechaTurno;
            HoraTurno = horaTurno;
            Asistencia = asistencia;
            Observacion = observacion;
            EstadoTurno = estadoTurno;
        }
    }
=======
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TPINT_GRUPO_10_PR3.Entidades
{
    public class Turno
    {
        public int IdTurno { get; set; }
        public int IdMedico { get; set; }
        public int IdPaciente { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }
        public int IdHorarioMedico { get; set; }
        public bool? Asistencia { get; set; }
        public string Observaciones { get; set; }
        public bool Estado { get; set; }
    }
>>>>>>> 715ad84a8f06e529b6e29eec7d2efbd30f968c40
}