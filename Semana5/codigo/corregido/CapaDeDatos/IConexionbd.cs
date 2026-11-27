using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace CapaDeDatos
{
    public interface IConexionbd
    {
        bool abrirConexion();
        void cerrarConexion();
        DataTable RetornaDataTableSP(string nombreSP, params SqlParameter[] parametros);
        int EjecutarScalarSP(string nombreSP, params SqlParameter[] parametros);
    }
}

