using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeNegocios
{
    public static class csUserLoginCache
    {
        public static long IdUsuario { get; set; }
        public static long IdTrabajador { get; set; }
        public static string Nombres { get; set; }
        public static string Apellidos { get; set; }
        public static string Rol { get; set; }
        public static string Correo { get; set; }

        // PERMISOS
        public static int P_Gestion { get; set; }
        public static int P_Produccion { get; set; }
        public static int P_Embarques { get; set; }
        public static int P_Inventario { get; set; }
        public static int P_Reportes { get; set; }
        public static int P_Configuracion { get; set; }
    }
}
