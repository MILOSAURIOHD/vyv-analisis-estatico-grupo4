using CapaDatos;
using CapaDeDatos;
using CapaDeNegocios.USUARIOS;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace CapaDeNegocios
{
    public class csInicioSesion : IInicioSesion
    {
        #region Propiedades y llamadas a clases

        // Entrada de credenciales
        public string Usuario { get; set; }
        public string Contrasena { get; set; }

        // Datos del Usuario (Resultados)
        public long IdUsuario { get; private set; }
        public long IdTrabajador { get; private set; }
        public long IdRol { get; private set; }
        public string CorreoElectronico { get; private set; }
        public string Nombres { get; private set; }
        public string Apellidos { get; private set; }
        public string NombreRol { get; private set; }
        public string MensajeError { get; private set; }

        // Permisos del sistema
        public int PermisoGestion { get; private set; }
        public int PermisoProduccion { get; private set; }
        public int PermisoEmbarques { get; private set; }
        public int PermisoInventario { get; private set; }
        public int PermisoReportes { get; private set; }
        public int PermisoConfiguracion { get; private set; }

        // Interface de conexión
        private readonly IConexionbd _conexion;

        #endregion

        #region Constructores

        public csInicioSesion()
        {
            // Inicializamos la conexión mediante la interfaz
            this._conexion = new csConexionbd();
        }

        #endregion

        #region Metodos

        // --- Logica de Seguridad ---

        public bool ValidarUsuario()
        {
            string contrasenaCifrada = CifrarContrasena(Contrasena);

            // Preparamos los parámetros para el SP de Login
            SqlParameter[] p = {
                new SqlParameter("@Usuario", SqlDbType.VarChar, 20) { Value = Usuario },
                new SqlParameter("@Contrasena", SqlDbType.VarChar, 64) { Value = contrasenaCifrada }
            };

            DataTable dt = _conexion.RetornaDataTableSP("spLoginUsuario", p);

            // Si la tabla es nula o vacía, las credenciales no existen
            if (dt == null || dt.Rows.Count == 0) return false;

            DataRow dr = dt.Rows[0];

            // 1. Validamos el ID del usuario
            IdUsuario = dr["IDUSUARIO"] != DBNull.Value ? Convert.ToInt64(dr["IDUSUARIO"]) : 0;

            // CASO: Usuario Inactivo o con error (ID = -1)
            if (IdUsuario == -1)
            {
                if (dt.Columns.Contains("MENSAJE_ERROR"))
                {
                    MensajeError = dr["MENSAJE_ERROR"].ToString();
                }
                return true;
            }

            // CASO: Usuario Correcto (Llenamos el perfil y permisos)
            CargarDatosPerfil(dr);
            CargarPermisos(dr);

            return true;
        }

        private string CifrarContrasena(string contrasena)
        {
            // Algoritmo SHA256 para proteger la contraseña
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(contrasena);
                byte[] hash = sha.ComputeHash(bytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hash)
                    sb.Append(b.ToString("x2"));

                return sb.ToString();
            }
        }

        // --- Funciones de Apoyo (Carga de datos) ---

        private void CargarDatosPerfil(DataRow dr)
        {
            IdTrabajador = dr["IDTRABAJADOR"] != DBNull.Value ? Convert.ToInt64(dr["IDTRABAJADOR"]) : 0;
            CorreoElectronico = dr["CORREO_ELECTRONICO"]?.ToString() ?? "";
            IdRol = dr["IDROL"] != DBNull.Value ? Convert.ToInt64(dr["IDROL"]) : 0;
            NombreRol = dr["NOMBREROL"]?.ToString() ?? "";
            Nombres = dr["NOMBRES"]?.ToString() ?? "";
            Apellidos = dr["APELLIDOS"]?.ToString() ?? "";
        }

        private void CargarPermisos(DataRow dr)
        {
            PermisoGestion = dr["P_GESTION"] != DBNull.Value ? Convert.ToInt32(dr["P_GESTION"]) : 0;
            PermisoProduccion = dr["P_PRODUCCION"] != DBNull.Value ? Convert.ToInt32(dr["P_PRODUCCION"]) : 0;
            PermisoEmbarques = dr["P_EMBARQUES"] != DBNull.Value ? Convert.ToInt32(dr["P_EMBARQUES"]) : 0;
            PermisoInventario = dr["P_INVENTARIO"] != DBNull.Value ? Convert.ToInt32(dr["P_INVENTARIO"]) : 0;
            PermisoReportes = dr["P_REPORTES"] != DBNull.Value ? Convert.ToInt32(dr["P_REPORTES"]) : 0;
            PermisoConfiguracion = dr["P_CONFIGURACION"] != DBNull.Value ? Convert.ToInt32(dr["P_CONFIGURACION"]) : 0;
        }

        #endregion

        #region Otros
        // Sin eventos de UI en esta clase
        #endregion
    }
}