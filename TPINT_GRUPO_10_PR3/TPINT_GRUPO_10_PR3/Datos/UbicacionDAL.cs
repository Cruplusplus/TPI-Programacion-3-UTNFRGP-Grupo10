using System.Collections.Generic;
using TPINT_GRUPO_10_PR3.Entidades;

namespace TPINT_GRUPO_10_PR3.Datos
{
    public class UbicacionDAL
    {
        private readonly AccesoDatos datos = new AccesoDatos();

        public List<Provincia> ListarProvincias()
        {
            List<Provincia> lista = new List<Provincia>();

            try
            {
                datos.SetearConsulta("SELECT IdProvincia, NombreProvincia FROM Provincia ORDER BY NombreProvincia ASC");
                datos.EjecutarLectura();

                while (datos.Lector.Read())
                {
                    Provincia provincia = new Provincia();
                    provincia.IdProvincia = (int)datos.Lector["IdProvincia"];
                    provincia.NombreProvincia = datos.Lector["NombreProvincia"].ToString();
                    lista.Add(provincia);
                }

                return lista;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public List<Localidad> ListarLocalidades(int idProvincia)
        {
            List<Localidad> lista = new List<Localidad>();

            try
            {
                datos.SetearConsulta("SELECT IdLocalidad, IdProvincia, NombreLocalidad FROM Localidad WHERE IdProvincia = @IdProvincia ORDER BY NombreLocalidad ASC");
                datos.SetearParametro("@IdProvincia", idProvincia);
                datos.EjecutarLectura();

                while (datos.Lector.Read())
                {
                    Localidad localidad = new Localidad();
                    localidad.IdLocalidad = (int)datos.Lector["IdLocalidad"];
                    localidad.IdProvincia = (int)datos.Lector["IdProvincia"];
                    localidad.NombreLocalidad = datos.Lector["NombreLocalidad"].ToString();
                    lista.Add(localidad);
                }

                return lista;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public int ObtenerProvinciaPorLocalidad(int idLocalidad)
        {
            try
            {
                datos.SetearConsulta("SELECT IdProvincia FROM Localidad WHERE IdLocalidad = @IdLocalidad");
                datos.SetearParametro("@IdLocalidad", idLocalidad);
                return datos.EjecutarScalar();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }
    }
}
