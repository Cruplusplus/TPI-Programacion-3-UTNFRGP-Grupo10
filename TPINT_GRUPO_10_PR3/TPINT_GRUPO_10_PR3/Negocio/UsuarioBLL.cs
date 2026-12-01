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
            DataTable tabla = new UsuarioDAL().obtenerUserPorNombre(nombreUsuario);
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
            if(usuarioDal.modificarPassword(nombreUsuario, password))
            {
                return true;
            }
            return false;
        }
        public int obtenerIdPorNombre(string nombreUsuario)
        {
            UsuarioDAL usuarioDal = new UsuarioDAL();
            return Convert.ToInt32(usuarioDal.obtenerIdPorNombre(nombreUsuario).Rows[0]["IdUser"]);
        }
        public int obtenerRolPorNombre(string nombreUsuario)
        {
            UsuarioDAL usuarioDal = new UsuarioDAL();
            return usuarioDal.obtenerRolPorNombre(nombreUsuario);
        }
        public bool existeUser(int IdUser)
        {
            UsuarioDAL usuarioDal = new UsuarioDAL();
            return usuarioDal.ExisteUser(IdUser);
        }
        public int obtenerIdMedicoPorIdUser(int IdUser)
        {
            UsuarioDAL usuarioDal = new UsuarioDAL();
            return usuarioDal.obtenerIdMedicoPorIdUser(IdUser);
        }
    }
}