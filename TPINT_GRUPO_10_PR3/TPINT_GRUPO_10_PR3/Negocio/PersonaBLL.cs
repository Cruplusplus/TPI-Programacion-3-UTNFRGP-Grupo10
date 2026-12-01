using TPINT_GRUPO_10_PR3.Datos;

namespace TPINT_GRUPO_10_PR3.Negocio
{
    public class PersonaBLL
    {
        private readonly PersonaDAL personaDal = new PersonaDAL();

        public bool ExisteDni(string dni)
        {
            if (string.IsNullOrWhiteSpace(dni))
                return false;

            return personaDal.ExisteDni(dni);
        }
    }
}
