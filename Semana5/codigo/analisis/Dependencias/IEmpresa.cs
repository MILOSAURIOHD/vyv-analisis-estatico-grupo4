using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeNegocios.CONFIGURACION
{
    public interface IEmpresa
    {
        // Propiedades de datos
        string RUC { get; set; }
        string RazonSocial { get; set; }
        string Direccion { get; set; }
        string Ciudad { get; set; }
        string Provincia { get; set; }
        string Pais { get; set; }
        string Telefono { get; set; }
        string Correo { get; set; }
        byte[] FotoEmpresa { get; set; }

        // Métodos
        DataTable ObtenerUltimaEmpresa();
        int GuardarEmpresa();
    }
}
