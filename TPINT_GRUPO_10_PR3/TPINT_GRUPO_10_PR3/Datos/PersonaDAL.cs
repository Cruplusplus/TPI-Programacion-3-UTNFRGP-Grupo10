namespace TPINT_GRUPO_10_PR3.Datos
{
    public class PersonaDAL
    {
        private readonly AccesoDatos datos = new AccesoDatos();

        public bool ExisteDni(string dni)
        {
            try
            {
                datos.SetearConsulta("SELECT COUNT(1) FROM Persona WHERE Dni = @Dni");
                datos.SetearParametro("@Dni", dni.Trim());
                return datos.EjecutarScalar() > 0;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }
    }
}
