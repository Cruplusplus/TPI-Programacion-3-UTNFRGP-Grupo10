using System.Collections.Generic;
using TPINT_GRUPO_10_PR3.Datos;
using TPINT_GRUPO_10_PR3.Entidades;

namespace TPINT_GRUPO_10_PR3.Negocio
{
    public class UbicacionBLL
    {
        private readonly UbicacionDAL ubicacionDal = new UbicacionDAL();

        public List<Provincia> ListarProvincias()
        {
            return ubicacionDal.ListarProvincias();
        }

        public List<Localidad> ListarLocalidades(int idProvincia)
        {
            return ubicacionDal.ListarLocalidades(idProvincia);
        }

        public int ObtenerProvinciaPorLocalidad(int idLocalidad)
        {
            return ubicacionDal.ObtenerProvinciaPorLocalidad(idLocalidad);
        }
    }
}
