using CapaDatos;
using CapaDeDatos;
using System;
using System.Data;
using System.Data.SqlClient;

namespace CapaDeNegocios.USUARIOS
{
    public class csAuditoria : IAuditoria
    {
        #region Propiedades y llamadas a clases

        private readonly IConexionbd _conexion;

        #endregion

        #region Constructores

        public csAuditoria()
        {
            // Instanciamos tu clase de conexión centralizada
            this._conexion = new csConexionbd();
        }

        #endregion

        #region Metodos

        public int RegistrarAccion(long idUsuario, string tipoEvento, string entidadAfectada, long idEntidadAfectada, string valorAnterior = null, string valorNuevo = null, string terminal = null)
        {
            // Si no se envía la terminal, tomamos el nombre de la PC y su IP automáticamente
            if (string.IsNullOrEmpty(terminal))
            {
                string nombrePC = Environment.MachineName;
                string ipPC = "IP_Desconocida";

                try
                {
                    // Obtenemos la IP local (IPv4) de la máquina
                    var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
                    foreach (var ip in host.AddressList)
                    {
                        if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                        {
                            ipPC = ip.ToString();
                            break;
                        }
                    }
                }
                catch
                {
                    // Si por alguna razón de red falla, se quedará como "IP_Desconocida" para no tumbar el proceso
                }

                // GUARDADO: Aquí concatenamos Nombre y la IP. 
                // Si SOLO quieres la IP, cambia esta línea por: terminal = ipPC;
                terminal = $"{nombrePC} ({ipPC})";
            }

            // Usamos tu método estándar RetornaDataTableSP
            DataTable dt = _conexion.RetornaDataTableSP(
                "IAUDITORIA",
                new SqlParameter("@IDUSUARIO", idUsuario),
                new SqlParameter("@TIPO_EVENTO", SqlDbType.VarChar, 50) { Value = tipoEvento },
                new SqlParameter("@ENTIDAD_AFECTADA", SqlDbType.VarChar, 100) { Value = entidadAfectada },
                new SqlParameter("@IDENTIDAD_AFECTADA", idEntidadAfectada),
                // Manejamos DBNull para evitar errores en SQL si los valores son nulos
                new SqlParameter("@VALOR_ANTERIOR", SqlDbType.NVarChar, -1) { Value = string.IsNullOrEmpty(valorAnterior) ? (object)DBNull.Value : valorAnterior },
                new SqlParameter("@VALOR_NUEVO", SqlDbType.NVarChar, -1) { Value = string.IsNullOrEmpty(valorNuevo) ? (object)DBNull.Value : valorNuevo },
                new SqlParameter("@TERMINAL", SqlDbType.VarChar, 100) { Value = terminal }
            );

            return ProcesarRespuestaSP(dt);
        }


        // --- Funciones de Apoyo ---
        private int ProcesarRespuestaSP(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0) return -2;
            DataRow dr = dt.Rows[0];

            if (dt.Columns.Contains("INDICADOR_ERROR"))
                return Convert.ToInt32(dr["INDICADOR_ERROR"]);

            // Si el SP de auditoría devuelve el ID insertado
            if (dt.Columns.Contains("IDAUDITORIA"))
                return Convert.ToInt32(dr["IDAUDITORIA"]);

            return 1;
        }

        #endregion
    }
}
