using CapaDatos;
using CapaDeDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeNegocios.CONFIGURACION
{
    public class csEmpresa : IEmpresa
    {
        #region Propiedades y llamadas a clases

        // Datos de la empresa
        public string RUC { get; set; }
        public string RazonSocial { get; set; }
        public string Direccion { get; set; }
        public string Ciudad { get; set; }
        public string Provincia { get; set; }
        public string Pais { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public byte[] FotoEmpresa { get; set; }

        // Interface de conexión a la base de datos
        private readonly IConexionbd _conexion;

        #endregion

        #region Constructores

        public csEmpresa()
        {
            // Inicializamos la conexión usando la interfaz
            this._conexion = new csConexionbd();
        }

        #endregion

        #region Metodos

        // --- Lectura de Datos ---

        public DataTable ObtenerUltimaEmpresa()
        {
            // Trae los datos registrados de la empresa
            return _conexion.RetornaDataTableSP("dbo.EMPRESA_OBTENER_ULTIMA");
        }

        // --- Escritura de Datos ---

        public int GuardarEmpresa()
        {
            // Creamos la lista de datos para enviar a la base de datos
            SqlParameter[] parametros =
            {
                CrearParametro("@RUC", SqlDbType.Char, 25, RUC),
                CrearParametro("@RAZON_SOCIAL", SqlDbType.Char, 60, RazonSocial),
                CrearParametro("@DIRECCION_EMPRESA", SqlDbType.Char, 60, Direccion),
                CrearParametro("@CIUDAD", SqlDbType.Char, 60, Ciudad),
                CrearParametro("@PROVINCIA", SqlDbType.Char, 60, Provincia),
                CrearParametro("@PAIS", SqlDbType.Char, 60, Pais),
                CrearParametro("@TELEFONO_EMPRESA", SqlDbType.Char, 15, Telefono),
                CrearParametro("@CORREO_ELECTRONICO_EMPRESA", SqlDbType.Char, 100, Correo),
                new SqlParameter("@FOTO_EMPRESA", SqlDbType.VarBinary, -1) { Value = (object)FotoEmpresa ?? DBNull.Value }
            };

            // Ejecuta el procedimiento y devuelve el resultado (1 o -2)
            return _conexion.EjecutarScalarSP("dbo.EMPRESA_GUARDAR", parametros);
        }

        // --- Funciones de Ayuda (Para no repetir código) ---

        // Esta función nos ayuda a crear los parámetros de texto de forma rápida
        private SqlParameter CrearParametro(string nombre, SqlDbType tipo, int tamaño, string valor)
        {
            return new SqlParameter(nombre, tipo, tamaño)
            {
                Value = (object)(valor ?? "")
            };
        }

        #endregion

        #region Otros

        // Aquí irían eventos vacíos si fuera un formulario

        #endregion
    }
}