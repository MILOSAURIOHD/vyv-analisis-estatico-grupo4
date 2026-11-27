using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeNegocios.USUARIOS
{
    public interface IInicioSesion
    {
        // Propiedades de entrada
        string Usuario { get; set; }
        string Contrasena { get; set; }

        // Propiedades de salida (Datos del Usuario)
        long IdUsuario { get; }
        long IdTrabajador { get; }
        long IdRol { get; }
        string CorreoElectronico { get; }
        string Nombres { get; }
        string Apellidos { get; }
        string NombreRol { get; }
        string MensajeError { get; }

        // Propiedades de Permisos
        int PermisoGestion { get; }
        int PermisoProduccion { get; }
        int PermisoEmbarques { get; }
        int PermisoInventario { get; }
        int PermisoReportes { get; }
        int PermisoConfiguracion { get; }

        // Métodos
        bool ValidarUsuario();
    }
}
