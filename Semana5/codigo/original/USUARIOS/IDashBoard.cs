using System.Data;

namespace CapaDeNegocios.USUARIOS
{
    public interface IDashBoard
    {
        int ObtenerTrabajadoresActivos();
        int ObtenerProduccionMes();
        int ObtenerEmbarquesMes();
        DataTable ObtenerSaludInventario();
        DataTable ObtenerRankingTareas();
    }
}
