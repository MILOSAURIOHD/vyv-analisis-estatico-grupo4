using System.Data;

namespace CapaDeNegocios.USUARIOS
{
    public interface IUsuario
    {
        DataTable ListarUsuarios();
        DataTable BuscarUsuarios(string nom, string ape, string ced, string usu, string rol, string correo);
        long InsertarUsuario(string usuario, string contrasena, long idTrabajador, byte[] fotoPerfil);
        int ActualizarUsuario(long idUsuario, string usuario, string contrasena, long idTrabajador, byte[] fotoPerfil);
        string EliminarUsuario(long idEliminar, long idSesionActual);
        byte[] ObtenerFotoPerfil(long idUsuario);
        DataTable ObtenerDatosUsuarioPorIdUsuario(long idUsuario);

        // Métodos de Recuperación y Seguridad
        DataTable SolicitarRecuperacion(string usuarioTxt);
        void GuardarCodigo(long idUsuario, string codigo);
        DataTable ValidarCodigo(long idUsuario, string codigo);
        bool ResetearContrasena(long idUsuario, string nuevaPass);
        bool EnviarCorreoRecuperacion(string correoDestino, string codigo);
        bool ValidarFortalezaContrasena(string password, out string mensajeError);
        string GenerarCodigoAlfanumerico(int longitud = 6);
    }
}
