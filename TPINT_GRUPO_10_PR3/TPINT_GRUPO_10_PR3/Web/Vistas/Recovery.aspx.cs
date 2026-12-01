using System;
using TPINT_GRUPO_10_PR3.Web.Base;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TPINT_GRUPO_10_PR3.Negocio;

namespace TPINT_GRUPO_10_PR3.Vistas
{
    public partial class Recovery : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnRecuperar_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text.Trim() == "" || txtNueva.Text == "" || txtRepetir.Text == "")
            {
                lblMensaje.Text = "Completa todos los campos.";
                return;
            }

            if (txtNueva.Text != txtRepetir.Text)
            {
                lblMensaje.Text = "Las contraseñas no coinciden.";
                return;
            }
            string nombreUsuario = txtUsuario.Text;
            string nuevaContraseña = txtNueva.Text;
            UsuarioBLL negocioUser = new UsuarioBLL();
            int idUsuario = negocioUser.ObtenerIdPorNombre(nombreUsuario);
            if (negocioUser.ExisteUsuario(idUsuario))
            {
                if (negocioUser.Recovery(nombreUsuario, nuevaContraseña))
                {
                    lblMensaje.Text = "Contraseña actualizada correctamente.";
                }
                else
                {
                    lblMensaje.Text = "Error al actualizar la contraseña.";
                }
            }
            else
            {
                lblMensaje.Text = "Usuario no encontrado en el sistema.";
            }
        }
    }
}