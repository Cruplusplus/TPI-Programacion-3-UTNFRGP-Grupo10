using System;
using TPINT_GRUPO_10_PR3.Web.Base;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.WebControls;

using TPINT_GRUPO_10_PR3.Entidades;
using TPINT_GRUPO_10_PR3.Negocio;

namespace TPINT_GRUPO_10_PR3.Vistas
{
    public partial class AsignarTurnos : PageBase
    {
        private NegocioMedico negocioMedico = new NegocioMedico();
        private PacienteBLL negocioPaciente = new PacienteBLL();
        private TurnoBLL negocioTurno = new TurnoBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            ValidarRol(0);

            if (!IsPostBack)
            {
                CargarEspecialidades();
                CargarPacientes();
                LimpiarCascadaDesdeMedico();
            }
        }

        private void CargarEspecialidades()
        {
            ddlEspecialidad.Items.Clear();
            ddlEspecialidad.Items.Add(new ListItem("Seleccione una especialidad", ""));

            var especialidades = negocioMedico.ListarEspecialidades();
            ddlEspecialidad.DataSource = especialidades;
            ddlEspecialidad.DataTextField = "NombreEspecialidad";
            ddlEspecialidad.DataValueField = "IdEspecialidad";
            ddlEspecialidad.DataBind();
            ddlEspecialidad.Items.Insert(0, new ListItem("Seleccione una especialidad", ""));
        }

        private void CargarPacientes()
        {
            ddlPaciente.Items.Clear();
            ddlPaciente.Items.Add(new ListItem("Seleccione un paciente", ""));

            List<Paciente> pacientes = negocioPaciente.Listar();
            foreach (Paciente paciente in pacientes)
            {
                string texto = paciente.Apellido + ", " + paciente.Nombre + " - DNI: " + paciente.Dni;
                ddlPaciente.Items.Add(new ListItem(texto, paciente.IdPaciente.ToString()));
            }
        }

        protected void ddlEspecialidades_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMensaje.Text = string.Empty;
            LimpiarCascadaDesdeMedico();

            if (!int.TryParse(ddlEspecialidad.SelectedValue, out int idEspecialidad))
                return;

            // Ajusta el filtro segun como exponga la especialidad tu clase Medico
            List<Medico> medicos = negocioMedico.Listar("", idEspecialidad)
                
                .ToList();

            foreach (Medico medico in medicos)
            {
                string nombreCompleto = medico.Apellido + ", " + medico.Nombre;
                ddlMedico.Items.Add(new ListItem(nombreCompleto, medico.IdMedico.ToString()));
            }
        }

        protected void ddlMedico_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMensaje.Text = string.Empty;
            LimpiarFechaYHora();

            if (!int.TryParse(ddlMedico.SelectedValue, out int idMedico))
                return;

            Medico medico = negocioMedico.Listar().FirstOrDefault(m => m.IdMedico == idMedico);
            if (medico == null || medico.Horarios == null || medico.Horarios.Count == 0)
                return;

            HashSet<int> diasActivos = medico.Horarios
                .Where(h => h.EstadoHorario)
                .Select(h => (int)h.Dia)
                .ToHashSet();

            if (diasActivos.Count == 0)
                return;

            CultureInfo culturaEs = new CultureInfo("es-AR");
            int agregadas = 0;

            // Busca los proximos 30 dias calendario que coinciden con los dias activos del medico
            for (int i = 0; i <= 30 && agregadas < 15; i++)
            {
                DateTime fechaCandidata = DateTime.Today.AddDays(i);
                if (diasActivos.Contains((int)fechaCandidata.DayOfWeek))
                {
                    string nombreDia = culturaEs.DateTimeFormat.GetDayName(fechaCandidata.DayOfWeek);
                    nombreDia = char.ToUpper(nombreDia[0]) + nombreDia.Substring(1);
                    string texto = $"{nombreDia} ({fechaCandidata:dd/MM/yyyy})";
                    string valor = fechaCandidata.ToString("yyyy-MM-dd");

                    ddlFecha.Items.Add(new ListItem(texto, valor));
                    agregadas++;
                }
            }
        }

        protected void ddlFechasDisponibles_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMensaje.Text = string.Empty;
            LimpiarHorarios();

            if (!int.TryParse(ddlMedico.SelectedValue, out int idMedico))
                return;

            if (!DateTime.TryParseExact(
                ddlFecha.SelectedValue,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime fechaSeleccionada))
                return;

            List<TimeSpan> disponibles = negocioTurno.ObtenerHorariosDisponibles(idMedico, fechaSeleccionada);

            foreach (TimeSpan horaInicioBloque in disponibles)
            {
                TimeSpan horaFinBloque = horaInicioBloque.Add(TimeSpan.FromHours(1));
                string textoRango = $"{horaInicioBloque:hh\\:mm} - {horaFinBloque:hh\\:mm}";
                string valorHora = horaInicioBloque.ToString(@"hh\:mm");

                ddlHorario.Items.Add(new ListItem(textoRango, valorHora));
            }
        }

        protected void btnAsignarTurno_Click(object sender, EventArgs e)
        {
          //  if (!Page.IsValid)
            //    return;

            try
            {
                if (!int.TryParse(ddlMedico.SelectedValue, out int idMedico) ||
                    !int.TryParse(ddlPaciente.SelectedValue, out int idPaciente) ||
                    !DateTime.TryParseExact(
                        ddlFecha.SelectedValue,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime fecha) ||
                    !TimeSpan.TryParseExact(
                        ddlHorario.SelectedValue,
                        @"hh\:mm",
                        CultureInfo.InvariantCulture,
                        out TimeSpan hora))
                {
                    lblMensaje.Text = "Debe completar todos los campos obligatorios.";
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    return;
                }
              
                Turno nuevoTurno = new Turno
                {
                    IdMedico = idMedico,
                    IdPaciente = idPaciente,
                    FechaTurno = fecha.Date,
                    HoraTurno = hora,
                    Asistencia = null,
                    Observacion = null,
                    EstadoTurno = true
                };

                negocioTurno.Agregar(nuevoTurno);

                LimpiarFormularioCompleto();
                lblMensaje.Text = "Turno asignado correctamente.";
                lblMensaje.ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception ex)
            {
                lblMensaje.Text = ex.Message;
                lblMensaje.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void LimpiarCascadaDesdeMedico()
        {
            ddlMedico.Items.Clear();
            ddlMedico.Items.Add(new ListItem("Seleccione un medico", ""));
            LimpiarFechaYHora();
        }

        private void LimpiarFechaYHora()
        {
            ddlFecha.Items.Clear();
            ddlFecha.Items.Add(new ListItem("Seleccione una fecha", ""));
            LimpiarHorarios();
        }

        private void LimpiarHorarios()
        {
            ddlHorario.Items.Clear();
            ddlHorario.Items.Add(new ListItem("Seleccione un horario", ""));
        }

        private void LimpiarFormularioCompleto()
        {
            ddlEspecialidad.SelectedIndex = 0;
            ddlPaciente.SelectedIndex = 0;
            LimpiarCascadaDesdeMedico();
        }
    }
}