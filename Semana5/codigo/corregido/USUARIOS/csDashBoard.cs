using CapaDatos;
using CapaDeDatos;
using System.Data;

namespace CapaDeNegocios.USUARIOS
{
    public class csDashBoard : IDashBoard
    {
        private readonly IConexionbd conexion;

        public csDashBoard()
        {
            this.conexion = new csConexionbd();
        }

        public int ObtenerTrabajadoresActivos()
        {
            return conexion.EjecutarScalarSP("sp_Dash_ContarTrabajadoresActivos");
        }

        public int ObtenerProduccionMes()
        {
            return conexion.EjecutarScalarSP("sp_Dash_ProduccionUltimoMes");
        }

        public int ObtenerEmbarquesMes()
        {
            return conexion.EjecutarScalarSP("sp_Dash_EmbarquesUltimoMes");
        }

        public DataTable ObtenerSaludInventario()
        {
            return conexion.RetornaDataTableSP("sp_Dash_ResumenSaludInventario");
        }
        public DataTable ObtenerRankingTareas()
        {
            return conexion.RetornaDataTableSP("sp_Dash_RankingTareasMasRealizadas");
        }

    }
}