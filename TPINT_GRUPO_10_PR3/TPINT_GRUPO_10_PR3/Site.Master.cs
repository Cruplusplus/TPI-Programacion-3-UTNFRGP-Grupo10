using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TPINT_GRUPO_10_PR3.Entidades;

namespace TPINT_GRUPO_10_PR3
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NombreUser"] != null)
            {
                lblUsuarioLogueado.Text = Session["NombreUser"].ToString();

                if (!IsPostBack)
                {
                    PageBase paginaActual = this.Page as PageBase;
                    if (paginaActual != null)
                    {
                        // 0 = Administrador, 1 = Medico
                        bool esAdmin = (paginaActual.RolUsuarioLogueado == 0);

                        // Ocultar los enlaces exclusivos de Administrador si el usuario es Medico
                        hlInformes.Visible = esAdmin;
                        hlMedicos.Visible = esAdmin;
                        hlPacientes.Visible = esAdmin;
                        hlTurnos.Visible = esAdmin;
                        hlListadoTurnos.Visible = esAdmin;
                    }
                }
            }
            else
            {
                Response.Redirect("~/Vistas/Login.aspx");
            }
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Vistas/Login.aspx");
        }
    }
}