namespace FormCRUDB
{
    public static class SesionActual
    {
        public static int IdUsuario { get; private set; }
        public static string NombreCompleto { get; private set; }
        public static string NombreUsuario { get; private set; }
        public static string Rol { get; private set; }

        public static bool EstaAutenticado
        {
            get { return IdUsuario > 0 && !string.IsNullOrWhiteSpace(Rol); }
        }

        public static void IniciarSesion(int idUsuario, string nombreCompleto, string nombreUsuario, string rol)
        {
            IdUsuario = idUsuario;
            NombreCompleto = nombreCompleto;
            NombreUsuario = nombreUsuario;
            Rol = rol;
        }

        public static void CerrarSesion()
        {
            IdUsuario = 0;
            NombreCompleto = null;
            NombreUsuario = null;
            Rol = null;
        }
    }
}