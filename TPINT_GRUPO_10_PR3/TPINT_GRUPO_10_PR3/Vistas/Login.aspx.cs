using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TPINT_GRUPO_10_PR3.Entidades;

namespace TPINT_GRUPO_10_PR3.Vistas
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string nombreUsuario = txtUsername.Value;
            string password = txtPassword.Value;
            Negocio.NegocioUser negocioUser = new Negocio.NegocioUser();
            int idUser = negocioUser.obtenerIdPorNombre(nombreUsuario);
            if (negocioUser.existeUser(idUser))
            {
                if (negocioUser.ValidarUsuario(nombreUsuario, password))
                {
                    Session["NombreUser"] = nombreUsuario;

                    int rol = negocioUser.obtenerRolPorNombre(nombreUsuario);

                    if (rol == 0)
                        Response.Redirect("~/Vistas/ABMLMedicos.aspx");   // admin
                    else if (rol == 1)
                        Response.Redirect("~/Vistas/ABMLPacientes.aspx");   // médico
                    else if (rol == 2)
                        Response.Redirect("~/Vistas/ABMLPacientes.aspx"); // paciente
                    else
                        Response.Write("Rol no reconocido por el sistema: " + rol);
                }
            }
            else
            {
                Response.Write("Usuario no encontrado en el sistema");
            }
        }
        protected void lbtnRecovery_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Vistas/Recovery.aspx");
        }
    }
}