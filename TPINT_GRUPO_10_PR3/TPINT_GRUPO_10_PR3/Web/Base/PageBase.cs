using System;
using System.Web.UI;
using TPINT_GRUPO_10_PR3.Negocio;

namespace TPINT_GRUPO_10_PR3.Web.Base
{
    public class PageBase : Page
    {
        public string NombreUsuarioLogueado
        {
            get { return Session["NombreUser"] as string; }
        }

        public int RolUsuarioLogueado
        {
            get
            {
                if (Session["IdRol"] == null && !string.IsNullOrEmpty(NombreUsuarioLogueado))
                {
                    NegocioUser negUser = new NegocioUser();
                    int rolObtenido = negUser.obtenerRolPorNombre(NombreUsuarioLogueado);
                    Session["IdRol"] = rolObtenido;
                }

                return Session["IdRol"] != null ? Convert.ToInt32(Session["IdRol"]) : -1;
            }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            if (string.IsNullOrEmpty(NombreUsuarioLogueado))
            {
                Response.Redirect("~/Web/Vistas/Login.aspx", false);
                return;
            }
        }

        public void ValidarRol(int idRolPermitido)
        {
            if (string.IsNullOrEmpty(NombreUsuarioLogueado))
            {
                Response.Redirect("~/Web/Vistas/Login.aspx", false);
                return;
            }

            if (RolUsuarioLogueado != idRolPermitido)
            {
                Response.Redirect("~/Web/Vistas/Login.aspx", false);
                return;
            }
        }
    }
}