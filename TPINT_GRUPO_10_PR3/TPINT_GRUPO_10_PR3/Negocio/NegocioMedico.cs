using System;
using System.Collections.Generic;
using TPINT_GRUPO_10_PR3.Datos;
using TPINT_GRUPO_10_PR3.Entidades;

namespace TPINT_GRUPO_10_PR3.Negocio
{
    public class NegocioMedico
    {
        private readonly DaoMedicos dao = new DaoMedicos();

        public List<Medico> Listar(string filtro = "", int idEspecialidad = 0, int dia = -1)
        {
            return dao.Listar(filtro, idEspecialidad, dia);
        }

        public Medico ObtenerPorId(int idMedico)
        {
            if (idMedico <= 0)
                throw new Exception("El identificador del medico no es valido.");

            return dao.ObtenerPorId(idMedico);
        }

        public void Agregar(Medico nuevo)
        {
            ValidarDatosCompletos(nuevo, esAlta: true);

            if (dao.ExisteDni(nuevo.Dni))
                throw new Exception("Ya existe una persona registrada con ese DNI.");

            if (dao.ExisteLegajo(nuevo.Legajo))
                throw new Exception("Ya existe un medico registrado con ese Legajo.");

            if (dao.ExisteNombreUsuario(nuevo.Usuario.NombreUsuario))
                throw new Exception("El nombre de usuario ya esta en uso. Elija otro.");

            dao.Agregar(nuevo);
        }

        public void Modificar(Medico medico)
        {
            if (medico.IdPersona <= 0)
                throw new Exception("No se pudo identificar el medico a modificar.");

            ValidarDatosCompletos(medico, esAlta: false);

            if (dao.ExisteDniEnOtroMedico(medico.Dni, medico.IdPersona))
                throw new Exception("El DNI ya esta registrado en otro medico.");

            if (dao.ExisteLegajoEnOtroMedico(medico.Legajo, medico.IdPersona))
                throw new Exception("El legajo ya esta registrado en otro medico.");

            dao.Modificar(medico);
        }

        public void Eliminar(int idMedico)
        {
            if (idMedico <= 0)
                throw new Exception("No se pudo identificar el medico a eliminar.");

            dao.Eliminar(idMedico);
        }

        // Métodos puente para combos de la vista
        public List<Especialidad> ListarEspecialidades()
        {
            return dao.ListarEspecialidades();
        }

        public List<Provincia> ListarProvincias()
        {
            return dao.ListarProvincias();
        }

        public List<Localidad> ListarLocalidades(int idProvincia)
        {
            return dao.ListarLocalidades(idProvincia);
        }

        public int ObtenerProvinciaPorLocalidad(int idLocalidad)
        {
            return dao.ObtenerProvinciaPorLocalidad(idLocalidad);
        }

        // Validaciones de unicidad para la vista
        public bool ExisteDni(string dni)
        {
            return dao.ExisteDni(dni);
        }

        public bool ExisteLegajo(string legajo)
        {
            return dao.ExisteLegajo(legajo);
        }

        public bool ExisteNombreUsuario(string nombreUsuario)
        {
            return dao.ExisteNombreUsuario(nombreUsuario);
        }

        // ==================== VALIDACIONES PRIVADAS ====================

        private void ValidarDatosCompletos(Medico med, bool esAlta)
        {
            if (med == null)
                throw new Exception("Los datos del medico no pueden estar vacios.");

            ValidarCamposObligatorios(med);
            ValidarFormatos(med);
            ValidarSelecciones(med);
            ValidarFechaNacimiento(med);

            if (esAlta)
                ValidarCredencialesAlta(med);

            ValidarHorarios(med);
        }

        private void ValidarCamposObligatorios(Medico med)
        {
            if (string.IsNullOrWhiteSpace(med.Legajo))
                throw new Exception("El legajo es obligatorio.");

            if (string.IsNullOrWhiteSpace(med.Dni))
                throw new Exception("El DNI es obligatorio.");

            if (string.IsNullOrWhiteSpace(med.Nombre))
                throw new Exception("El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(med.Apellido))
                throw new Exception("El apellido es obligatorio.");

            if (string.IsNullOrWhiteSpace(med.Nacionalidad))
                throw new Exception("La nacionalidad es obligatoria.");

            if (string.IsNullOrWhiteSpace(med.Direccion))
                throw new Exception("La direccion es obligatoria.");

            if (string.IsNullOrWhiteSpace(med.CorreoElectronico))
                throw new Exception("El correo electronico es obligatorio.");

            if (string.IsNullOrWhiteSpace(med.Telefono))
                throw new Exception("El telefono es obligatorio.");
        }

        private void ValidarFormatos(Medico med)
        {
            // Legajo: formato MED + números (ej: MED001)
            string legajo = med.Legajo.Trim().ToUpper();
            if (!legajo.StartsWith("MED"))
                throw new Exception("El legajo debe comenzar con 'MED'.");

            string numeros = legajo.Substring(3); // Quita "MED"
            if (string.IsNullOrEmpty(numeros))
                throw new Exception("El legajo debe tener números después de 'MED' (ej: MED001).");

            if (!EsSoloNumeros(numeros))
                throw new Exception("El legajo debe ser 'MED' seguido de solo números (ej: MED001).");

            // DNI: exactamente 8 dígitos
            string dni = med.Dni.Trim();
            if (dni.Length != 8)
                throw new Exception("El DNI debe tener exactamente 8 dígitos.");

            if (!EsSoloNumeros(dni))
                throw new Exception("El DNI debe contener solo números.");

            // Nombre, Apellido, Nacionalidad: solo letras y espacios (2-50)
            ValidarSoloLetrasYEspacios(med.Nombre.Trim(), "nombre");
            ValidarSoloLetrasYEspacios(med.Apellido.Trim(), "apellido");
            ValidarSoloLetrasYEspacios(med.Nacionalidad.Trim(), "nacionalidad");

            // Email: validación simple
            if (!EsEmailValido(med.CorreoElectronico.Trim()))
                throw new Exception("El formato del correo electronico es invalido.");

            // Teléfono: 8-20 chars, solo dígitos, espacios, guiones, paréntesis
            if (!EsTelefonoValido(med.Telefono.Trim()))
                throw new Exception("El telefono solo puede contener numeros, espacios, guiones y parentesis (8-20 caracteres).");
        }

        private void ValidarSoloLetrasYEspacios(string valor, string nombreCampo)
        {
            if (valor.Length < 2 || valor.Length > 50)
                throw new Exception($"El {nombreCampo} debe tener entre 2 y 50 caracteres.");

            foreach (char c in valor)
            {
                if (!char.IsLetter(c) && c != ' ')
                    throw new Exception($"El {nombreCampo} solo puede contener letras y espacios.");
            }
        }

        private bool EsSoloNumeros(string valor)
        {
            foreach (char c in valor)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return true;
        }

        private bool EsEmailValido(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            int arroba = email.IndexOf('@');
            if (arroba <= 0 || arroba != email.LastIndexOf('@'))
                return false; // Debe tener exactamente una @, no al inicio

            string dominio = email.Substring(arroba + 1);
            if (string.IsNullOrWhiteSpace(dominio) || !dominio.Contains("."))
                return false;

            if (dominio.StartsWith(".") || dominio.EndsWith("."))
                return false;

            return true;
        }

        private bool EsTelefonoValido(string telefono)
        {
            if (telefono.Length < 8 || telefono.Length > 20)
                return false;

            foreach (char c in telefono)
            {
                if (!char.IsDigit(c) && c != ' ' && c != '-' && c != '(' && c != ')')
                    return false;
            }
            return true;
        }

        private void ValidarSelecciones(Medico med)
        {
            if (med.IdLocalidad <= 0)
                throw new Exception("Debe seleccionar una localidad valida.");

            if (med.Especialidad == null || med.Especialidad.IdEspecialidad <= 0)
                throw new Exception("Debe seleccionar una especialidad.");
        }

        private void ValidarFechaNacimiento(Medico med)
        {
            DateTime hoy = DateTime.Today;

            if (med.FechaNacimiento > hoy)
                throw new Exception("La fecha de nacimiento no puede ser futura.");

            int edad = hoy.Year - med.FechaNacimiento.Year;
            if (med.FechaNacimiento > hoy.AddYears(-edad))
                edad--;

            if (edad < 21)
                throw new Exception("El medico debe ser mayor de 21 años.");
        }

        private void ValidarCredencialesAlta(Medico med)
        {
            // med.Usuario nunca es null porque ArmarObjetoDesdeFormulario lo instancia
            if (med.Usuario == null)
                throw new Exception("Faltan los datos de usuario de acceso.");

            if (string.IsNullOrWhiteSpace(med.Usuario.NombreUsuario))
                throw new Exception("Debe completar el usuario de acceso.");

            if (string.IsNullOrWhiteSpace(med.Usuario.Password))
                throw new Exception("Debe completar la contraseña de acceso.");

            string usuario = med.Usuario.NombreUsuario.Trim();
            if (usuario.Length < 4 || usuario.Length > 20)
                throw new Exception("El usuario debe tener entre 4 y 20 caracteres.");

            foreach (char c in usuario)
            {
                if (!char.IsLetterOrDigit(c) && c != '.' && c != '-' && c != '_')
                    throw new Exception("El usuario solo puede contener letras, numeros, punto, guion y guion bajo.");
            }
        }

        private void ValidarHorarios(Medico med)
        {
            if (med.Horarios == null || med.Horarios.Count == 0)
                throw new Exception("Debe seleccionar al menos un dia de atencion.");

            foreach (HorarioMedico h in med.Horarios)
            {
                if (h.HoraInicio >= h.HoraFin)
                    throw new Exception("La hora de inicio debe ser anterior a la hora de fin.");
            }
        }
        public int ObtenerIdMedicoPorIdUser(int idUser)
        {
            if (idUser <= 0)
                return 0;

            return dao.ObtenerIdMedicoPorIdUser(idUser);
        }
    }
}