using CapaDeDatos;
using System;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class csConexionbd:IConexionbd
    {
        private SqlConnection oCon;
        private string cadenaConexion;

        public csConexionbd()
        {
            cadenaConexion = @"Server=DESKTOP-DRDGLES\SQLEXPRESSDANIEL;Database=bdFincaSanRafael;User Id=sa;Password=<OCULTA>;";
        }

        public bool abrirConexion()
        {
            oCon = new SqlConnection(cadenaConexion);

            try
            {
                oCon.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void cerrarConexion()
        {
            if (oCon != null && oCon.State == ConnectionState.Open)
                oCon.Close();
        }

        // 1) SP que devuelve tabla (para DataGridView)
        public DataTable RetornaDataTableSP(string nombreSP, params SqlParameter[] parametros)
        {
            if (!abrirConexion()) return null;

            try
            {
                using (SqlCommand cmd = new SqlCommand(nombreSP, oCon))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (parametros != null && parametros.Length > 0)
                        cmd.Parameters.AddRange(parametros);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt); 
                        return dt;
                    }
                }
            }
            finally
            {
                cerrarConexion();
            }
        }

        // 2) SP que ejecuta y devuelve un solo valor (ideal para IROL: IDROL o -1/-2)
        public int EjecutarScalarSP(string nombreSP, params SqlParameter[] parametros)
        {
            if (!abrirConexion()) return -2;

            try
            {
                using (SqlCommand cmd = new SqlCommand(nombreSP, oCon))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (parametros != null && parametros.Length > 0)
                        cmd.Parameters.AddRange(parametros);

                    object r = cmd.ExecuteScalar();
                    if (r == null || r == DBNull.Value) return -2;

                    return Convert.ToInt32(r);
                }
            }
            catch
            {
                return -2;
            }
            finally
            {
                cerrarConexion();
            }
        }

    }
}
