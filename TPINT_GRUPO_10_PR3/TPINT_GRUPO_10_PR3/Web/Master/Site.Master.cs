using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TPINT_GRUPO_10_PR3.Entidades;

namespace TPINT_GRUPO_10_PR3.Web.Master
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NombreUser"] != null)
            {
                lblUsuarioLogueado.Text = Session["NombreUser"].ToString();

                int rolActual = Session["IdRol"] != null ? Convert.ToInt32(Session["IdRol"]) : -1;
                bool esAdmin = (rolActual == 0);
                bool esMedico = (rolActual == 1);

                hlInformes.Visible = esAdmin;
                hlMedicos.Visible = esAdmin;
                hlPacientes.Visible = esAdmin;
                hlTurnos.Visible = esAdmin;
                hlListadoTurnos.Visible = esAdmin;
                hlListadoDeTurnosMedicos.Visible = esMedico;
            }
            else
            {
                Response.Redirect("~/Web/Vistas/Login.aspx", false);
                return;
            }
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Web/Vistas/Login.aspx", false);
            return;
        }
    }
}