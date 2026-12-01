using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using TPINT_GRUPO_10_PR3.Datos;

namespace TPINT_GRUPO_10_PR3.Negocio
{
    public class UsuarioBLL
    {
        public bool ValidarUsuario(string nombreUsuario, string password)
        {
            DataTable tabla = new UsuarioDAL().ObtenerUsuarioPorNombre(nombreUsuario);
            if (tabla.Rows.Count == 0)
            {
                return false;
            }
            string passwordBD = tabla.Rows[0]["Passwords"].ToString();
            if (password == passwordBD)
            {
                return true;
            }
            return false;
        }
        public bool Recovery(string nombreUsuario, string password)
        {
            UsuarioDAL usuarioDal = new UsuarioDAL();
            if(usuarioDal.ModificarPassword(nombreUsuario, password))
            {
                return true;
            }
            return false;
        }
        public int ObtenerIdPorNombre(string nombreUsuario)
        {
            UsuarioDAL usuarioDal = new UsuarioDAL();
            return Convert.ToInt32(usuarioDal.ObtenerIdPorNombre(nombreUsuario).Rows[0]["IdUser"]);
        }
        public int ObtenerRolPorNombre(string nombreUsuario)
        {
            UsuarioDAL usuarioDal = new UsuarioDAL();
            return usuarioDal.ObtenerRolPorNombre(nombreUsuario);
        }
        public bool ExisteUsuario(int idUsuario)
        {
            UsuarioDAL usuarioDal = new UsuarioDAL();
            return usuarioDal.ExisteUsuario(idUsuario);
        }
        public int ObtenerIdMedicoPorIdUsuario(int idUsuario)
        {
            UsuarioDAL usuarioDal = new UsuarioDAL();
            return usuarioDal.ObtenerIdMedicoPorIdUsuario(idUsuario);
        }
    }
}