namespace CapaDeNegocios.USUARIOS
{
    public interface IAuditoria
    {
        int RegistrarAccion(long idUsuario, string tipoEvento, string entidadAfectada, long idEntidadAfectada, string valorAnterior = null, string valorNuevo = null, string terminal = null);
    }
}
