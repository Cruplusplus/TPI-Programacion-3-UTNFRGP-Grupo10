using System;
using TPINT_GRUPO_10_PR3.Web.Base;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TPINT_GRUPO_10_PR3.Entidades;
using TPINT_GRUPO_10_PR3.Datos;

namespace TPINT_GRUPO_10_PR3.Vistas
{
    public partial class Login : System.Web.UI.Page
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
                    Session["IdUser"] = idUser;

                    int rol = negocioUser.obtenerRolPorNombre(nombreUsuario);
                    Session["IdRol"] = rol;

                    if (rol == 0)
                    {
                        Response.Redirect("~/Web/Vistas/ABMLMedicos.aspx");
                        return;
                    }
                    else if (rol == 1)
                    {
                        Negocio.NegocioMedico negMed = new Negocio.NegocioMedico();
                        int idMedico = negMed.ObtenerIdMedicoPorIdUser(idUser);
                        Session["IdMedico"] = idMedico;
                        Response.Redirect("~/Web/Vistas/ListadoDeTurnosxMedico.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();
                        return;
                    }
                    else
                    {
                        Response.Write("Rol no reconocido por el sistema: ");
                        return;
                    }
                }
            }
            else
            {
                Response.Write("Usuario no encontrado en el sistema");
            }
        }
        protected void lbtnRecovery_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Web/Vistas/Recovery.aspx");
        }
    }
}