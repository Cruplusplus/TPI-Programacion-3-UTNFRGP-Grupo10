using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace TPINT_GRUPO_10_PR3.Datos
{
    public class UsuarioDAL
    {
        private readonly AccesoDatos ds = new AccesoDatos();

        public DataTable ObtenerUsuarios()
        {
            string sql = "SELECT * FROM Users";
            return ds.ObtenerTabla("Users", sql);
        }
        public bool ExisteUsuario(int idUsuario)
        {
            string sql = "SELECT COUNT(*) FROM Users WHERE IdUser = @IdUser";
            SqlParameter[] parametros =
            {
                new SqlParameter("@IdUser", idUsuario)
            };
            DataTable tabla = ds.ObtenerTabla("Users", sql, parametros);
            return Convert.ToInt32(tabla.Rows[0][0]) > 0;
        }
        public DataTable ObtenerUsuarioPorNombre(string nombreUsuario)
        {
            string sql = "SELECT * FROM Users WHERE NombreUser = @NombreUser";
            SqlParameter[] parametros =
            {
                new SqlParameter("@NombreUser", nombreUsuario)
            };
            return ds.ObtenerTabla("Users", sql, parametros);
        }

        public bool ModificarUsuario(int idUsuario, string nombreUsuario, int idRol)
        {
            string sql = "UPDATE Users SET NombreUser = @NombreUser, IdRol = @IdRol WHERE IdUser = @IdUser";
            SqlParameter[] parametros =
            {
                new SqlParameter("@IdUser", idUsuario),
                new SqlParameter("@NombreUser", nombreUsuario),
                new SqlParameter("@IdRol", idRol)
            };
            return ds.EjecutarComando(sql, parametros) > 0;
        }

        public bool ExisteNombreUsuario(string nombreUsuario)
        {
            string sql = "SELECT COUNT(*) FROM Users WHERE NombreUser = @NombreUser";
            SqlParameter[] parametros =
            {
                new SqlParameter("@NombreUser", nombreUsuario)
            };
            DataTable tabla = ds.ObtenerTabla("Users", sql, parametros);
            return Convert.ToInt32(tabla.Rows[0][0]) > 0;
        }

        public DataTable ObtenerPassword(string nombreUsuario)
        {
            string sql = "SELECT Passwords FROM Users WHERE NombreUser = @NombreUser";
            SqlParameter[] parametros =
            {
                new SqlParameter("@NombreUser", nombreUsuario)
            };
            return ds.ObtenerTabla("Users", sql, parametros);
        }

        public bool ModificarPassword(string nombreUsuario, string nuevaPassword)
        {
            if (ObtenerUsuarioPorNombre(nombreUsuario).Rows.Count == 0)
            {
                throw new Exception("El usuario no existe.");
            }

            string sql = "UPDATE Users SET Passwords = @NuevaPassword WHERE NombreUser = @NombreUser";
            SqlParameter[] parametros =
            {
                new SqlParameter("@NombreUser", nombreUsuario),
                new SqlParameter("@NuevaPassword", nuevaPassword)
            };
            return ds.EjecutarComando(sql, parametros) > 0;
        }
        public DataTable ObtenerIdPorNombre(string nombreUsuario)
        {
            string sql = "SELECT IdUser FROM Users WHERE NombreUser = @NombreUser";
            SqlParameter[] parametros =
            {
                new SqlParameter("@NombreUser", nombreUsuario)
            };
            return ds.ObtenerTabla("Users", sql, parametros);
        }
        public int ObtenerRolPorNombre(string nombreUsuario)
        {
            string sql = "SELECT IdRol FROM Users WHERE NombreUser = @NombreUser";
            SqlParameter[] parametros =
            {
                new SqlParameter("@NombreUser", nombreUsuario)
            };
            DataTable dt = ds.ObtenerTabla("Users", sql, parametros);
            if (dt.Rows.Count == 0) return -1;
            return Convert.ToInt32(dt.Rows[0]["IdRol"]);
        }
        public int ObtenerIdMedicoPorIdUsuario(int idUser)
        {
            string sql = "SELECT IdMedico FROM Medico WHERE IdUser = @IdUser AND EstadoMedico = 1";
            SqlParameter[] parametros =

           {
                new SqlParameter("@IdUser", idUser)
           };
            DataTable dt = ds.ObtenerTabla("Medico", sql, parametros);
            if (dt.Rows.Count == 0) return -1;
            return Convert.ToInt32(dt.Rows[0]["IdMedico"]);
        }
    }
}