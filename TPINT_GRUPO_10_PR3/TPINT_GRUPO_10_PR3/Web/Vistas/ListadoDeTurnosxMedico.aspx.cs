using System;
using TPINT_GRUPO_10_PR3.Web.Base;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TPINT_GRUPO_10_PR3.Datos;
using TPINT_GRUPO_10_PR3.Negocio;


namespace TPINT_GRUPO_10_PR3.Vistas
{
    public partial class ListadoTurnosXMedico : System.Web.UI.Page
    {
        private TurnoBLL negocio = new TurnoBLL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblNombreMedico.Text = Session["NombreUser"].ToString();

                int idMedico = Convert.ToInt32(Session["IdMedico"]);

                DataTable dt = negocio.TurnosxMedico(idMedico);

                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }
        private void CargarGrilla()
        {
            int idMedico = Convert.ToInt32(Session["IdMedico"]);
            DataTable dt = negocio.TurnosxMedico(idMedico);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
        private void CargarTurnos()
        {
            TurnoDAL turnoDAL = new TurnoDAL();
            int idMedico = Convert.ToInt32(Session["IdMedico"]); 
            GridView1.DataSource = turnoDAL.TurnosxMedico(idMedico); 
            GridView1.DataBind();
        }
        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            TurnoDAL turnoDAL = new TurnoDAL();
            if (e.CommandName == "Presente" || e.CommandName == "Ausente")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                int idTurno = Convert.ToInt32(GridView1.DataKeys[index].Value);
                GridViewRow fila = GridView1.Rows[index];
                TextBox txtObs = (TextBox)fila.FindControl("txtObservacion");

                string observacion = string.Empty;
                if (txtObs != null)
                {
                    observacion = txtObs.Text.Trim();
                }

                bool? asistencia = null;
                if (e.CommandName == "Presente")
                {
                    asistencia = true; 
                }
                else if (e.CommandName == "Ausente")
                {
                    asistencia = false; 
                }
                turnoDAL.ActualizarAsistenciaObservacion(idTurno, asistencia, observacion);
                CargarGrilla();
            }
        }
    }
}