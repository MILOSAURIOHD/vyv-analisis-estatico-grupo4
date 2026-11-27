using CapaDatos;
using CapaDeDatos;
using CapaDeNegocios.CONFIGURACION;
using CapaDeNegocios.USUARIOS;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Security.Cryptography;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace CapaDeNegocios
{
    public class csUsuario : IUsuario
    {
        #region Propiedades y Variables

        private readonly IConexionbd _conexion;

        #endregion

        #region Constructores

        public csUsuario()
        {
            this._conexion = new csConexionbd();
        }

        #endregion

        #region Métodos de Lectura (Usuarios)

        public DataTable ListarUsuarios()
        {
            // Reutilizamos la lógica de buscar enviando todo vacío
            return BuscarUsuarios("", "", "", "", "", "");
        }

        public DataTable BuscarUsuarios(string nom, string ape, string ced, string usu, string rol, string correo)
        {
            return _conexion.RetornaDataTableSP("SUSUARIO",
                new SqlParameter("@NOMBRES", nom ?? ""),
                new SqlParameter("@APELLIDOS", ape ?? ""),
                new SqlParameter("@CEDULA", ced ?? ""),
                new SqlParameter("@USUARIO", usu ?? ""),
                new SqlParameter("@ROL", rol ?? ""),
                new SqlParameter("@CORREO", correo ?? "")
            );
        }

        public DataTable ObtenerDatosUsuarioPorIdUsuario(long idUsuario)
        {
            return _conexion.RetornaDataTableSP("SP_OBTENER_USUARIO_TRABAJADOR",
                new SqlParameter("@IDUSUARIO", SqlDbType.BigInt) { Value = idUsuario }
            );
        }

        public byte[] ObtenerFotoPerfil(long idUsuario)
        {
            try
            {
                DataTable dt = _conexion.RetornaDataTableSP("OBTENER_FOTO_USUARIO",
                    new SqlParameter("@IDUSUARIO", idUsuario)
                );

                if (dt != null && dt.Rows.Count > 0)
                {
                    if (dt.Columns.Contains("INDICADOR_ERROR")) return null;

                    if (dt.Rows[0]["FOTO_USUARIO"] != DBNull.Value)
                    {
                        return (byte[])dt.Rows[0]["FOTO_USUARIO"];
                    }
                }
            }
            catch (Exception)
            {
                // Manejo de error silencioso o log
            }
            return null;
        }

        #endregion

        #region Métodos CRUD (Escritura)

        public long InsertarUsuario(string usuario, string contrasena, long idTrabajador, byte[] fotoPerfil)
        {
            if (string.IsNullOrEmpty(contrasena))
                throw new ArgumentException("La contraseña no puede estar vacía.");

            string passCifrada = csSeguridad.CifrarContrasena(contrasena);

            DataTable dt = _conexion.RetornaDataTableSP("IUSUARIO",
                new SqlParameter("@USUARIO", usuario),
                new SqlParameter("@CONTRASENA", passCifrada),
                new SqlParameter("@IDTRABAJADOR", idTrabajador),
                new SqlParameter("@FOTO_USUARIO", fotoPerfil ?? (object)DBNull.Value)
            );

            if (dt == null || dt.Rows.Count == 0) return -2;
            return Convert.ToInt64(dt.Rows[0]["IDUSUARIO"]);
        }

        public int ActualizarUsuario(long idUsuario, string usuario, string contrasena, long idTrabajador, byte[] fotoPerfil)
        {
            string passCifrada = csSeguridad.CifrarContrasena(contrasena);

            DataTable dt = _conexion.RetornaDataTableSP("UUSUARIO",
                new SqlParameter("@IDUSUARIO", SqlDbType.BigInt) { Value = idUsuario },
                new SqlParameter("@USUARIO", SqlDbType.NVarChar, 50) { Value = usuario },
                new SqlParameter("@CONTRASENA", SqlDbType.NVarChar, 255) { Value = passCifrada },
                new SqlParameter("@IDTRABAJADOR", SqlDbType.BigInt) { Value = idTrabajador }, // NUEVO PARÁMETRO
                new SqlParameter("@FOTO_USUARIO", SqlDbType.VarBinary) { Value = (object)fotoPerfil ?? DBNull.Value }
            );

            if (dt != null && dt.Rows.Count > 0)
                return Convert.ToInt32(dt.Rows[0]["ACTUALIZADO"]);

            return 0;
        }

        public string EliminarUsuario(long idEliminar, long idSesionActual)
        {
            DataTable dt = _conexion.RetornaDataTableSP("DUSUARIO",
                new SqlParameter("@IDUSUARIO", idEliminar),
                new SqlParameter("@IDUSUARIO_SESION", idSesionActual)
            );

            if (dt != null && dt.Rows.Count > 0)
            {
                if (dt.Columns.Contains("RESULTADO") && Convert.ToInt32(dt.Rows[0]["RESULTADO"]) == 1)
                    return "OK";

                return dt.Rows[0]["MENSAJE_ERROR"].ToString();
            }
            return "Error al conectar con la base de datos.";
        }

        #endregion

        #region Seguridad y Recuperación

        public DataTable SolicitarRecuperacion(string usuarioTxt)
        {
            return _conexion.RetornaDataTableSP("SP_SOLICITAR_RECUPERACION",
                new SqlParameter("@USUARIO", usuarioTxt)
            );
        }

        public void GuardarCodigo(long idUsuario, string codigo)
        {
            _conexion.RetornaDataTableSP("SP_GUARDAR_CODIGO_RECUPERACION",
                new SqlParameter("@IDUSUARIO", idUsuario),
                new SqlParameter("@CODIGO", codigo)
            );
        }

        public DataTable ValidarCodigo(long idUsuario, string codigo)
        {
            if (!string.IsNullOrEmpty(codigo))
            {
                codigo = codigo.Replace("\u00A0", "").Replace("\t", "").Replace("\n", "").Replace("\r", "").Trim();
            }

            return _conexion.RetornaDataTableSP("SP_VALIDAR_CODIGO",
                new SqlParameter("@IDUSUARIO", idUsuario),
                new SqlParameter("@CODIGO_INGRESADO", codigo)
            );
        }

        public bool ResetearContrasena(long idUsuario, string nuevaPass)
        {
            string passCifrada = csSeguridad.CifrarContrasena(nuevaPass);

            DataTable dt = _conexion.RetornaDataTableSP("SP_RESETEAR_PASS_DIRECTO",
                new SqlParameter("@IDUSUARIO", idUsuario),
                new SqlParameter("@NUEVA_PASS", passCifrada)
            );
            return dt != null && dt.Rows.Count > 0;
        }

        #endregion

        #region Utilidades y Validaciones

        public bool ValidarFortalezaContrasena(string password, out string mensajeError)
        {
            mensajeError = "";
            // H-04: una contraseña nula se rechaza en lugar de provocar NullReferenceException
            if (string.IsNullOrEmpty(password))
            {
                mensajeError = "La contraseña no puede estar vacía.";
                return false;
            }
            if (password.Length < 8)
            {
                mensajeError = "La contraseña debe tener al menos 8 caracteres.";
                return false;
            }
            if (!Regex.IsMatch(password, @"[A-Z]"))
            {
                mensajeError = "La contraseña debe incluir al menos una letra mayúscula.";
                return false;
            }
            if (!Regex.IsMatch(password, @"[0-9]"))
            {
                mensajeError = "La contraseña debe incluir al menos un número.";
                return false;
            }
            if (!Regex.IsMatch(password, @"[!@#$%^&*(),.??""{}|<>]"))
            {
                mensajeError = "La contraseña debe incluir al menos un carácter especial (ej: @, #, $, %).";
                return false;
            }
            return true;
        }

        public string GenerarCodigoAlfanumerico(int longitud = 6)
        {
            // H-03: RandomNumberGenerator es criptográficamente seguro; Random es predecible
            const string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            // Se descartan los bytes >= 248 (4 x 62) para que cada carácter tenga la misma probabilidad
            int limite = 256 - (256 % caracteres.Length);
            char[] codigo = new char[longitud];
            byte[] buffer = new byte[1];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                int i = 0;
                while (i < longitud)
                {
                    rng.GetBytes(buffer);
                    if (buffer[0] >= limite) continue;
                    codigo[i++] = caracteres[buffer[0] % caracteres.Length];
                }
            }
            return new string(codigo);
        }

        #endregion

        #region Envío de Correo

        public bool EnviarCorreoRecuperacion(string correoDestino, string codigo)
        {
            try
            {
                // 1. Obtener datos de la empresa
                csEmpresa empresaObj = new csEmpresa();
                DataTable dtEmp = empresaObj.ObtenerUltimaEmpresa();

                string nombreEmp = "Sistema de Producción";
                string rucEmp = "", dirEmp = "", telEmp = "", correoContactoEmp = "";
                byte[] fotoBytes = null;

                if (dtEmp != null && dtEmp.Rows.Count > 0)
                {
                    DataRow dr = dtEmp.Rows[0];
                    nombreEmp = dr["RAZON_SOCIAL"].ToString().Trim();
                    rucEmp = dr["RUC"].ToString().Trim();
                    dirEmp = dr["DIRECCION_EMPRESA"].ToString().Trim();
                    telEmp = dr["TELEFONO_EMPRESA"].ToString().Trim();
                    correoContactoEmp = dr["CORREO_ELECTRONICO_EMPRESA"].ToString().Trim();
                    if (dr["FOTO_EMPRESA"] != DBNull.Value) fotoBytes = (byte[])dr["FOTO_EMPRESA"];
                }

                // 2. H-01: credenciales SMTP leídas del entorno, no del código fuente
                string correoEmisor = Environment.GetEnvironmentVariable("FINCA_SMTP_USUARIO");
                string passwordEmisor = Environment.GetEnvironmentVariable("FINCA_SMTP_CLAVE");
                if (string.IsNullOrEmpty(correoEmisor) || string.IsNullOrEmpty(passwordEmisor)) return false;

                using (MailMessage mail = new MailMessage())
                {
                    mail.To.Add(correoDestino);
                    mail.From = new MailAddress(correoEmisor, nombreEmp);
                    mail.Subject = "Código de Recuperación";

                    string htmlBody = GenerarHtmlCorreo(codigo, nombreEmp, rucEmp, dirEmp, telEmp, correoContactoEmp);

                    AlternateView htmlView = AlternateView.CreateAlternateViewFromString(htmlBody, null, MediaTypeNames.Text.Html);

                    if (fotoBytes != null && fotoBytes.Length > 0)
                    {
                        // Usamos LinkedResource dentro de un bloque usando un stream que no cerramos hasta el envío
                        MemoryStream ms = new MemoryStream(fotoBytes);
                        LinkedResource logoResource = new LinkedResource(ms, ObtenerMimeType(fotoBytes))
                        {
                            ContentId = "LogoEmpresa"
                        };
                        htmlView.LinkedResources.Add(logoResource);
                    }

                    mail.AlternateViews.Add(htmlView);

                    using (SmtpClient client = new SmtpClient("smtp.gmail.com", 587))
                    {
                        client.Credentials = new NetworkCredential(correoEmisor, passwordEmisor);
                        client.EnableSsl = true;
                        client.Send(mail);
                    }
                }

                return true;
            }
            // H-05: solo se capturan los fallos esperados del envío; el resto se propaga
            catch (SmtpException ex)
            {
                Debug.WriteLine("Error enviando correo: " + ex.Message);
                return false;
            }
            catch (FormatException ex)
            {
                Debug.WriteLine("Correo de destino no válido: " + ex.Message);
                return false;
            }
        }

        private string GenerarHtmlCorreo(string codigo, string nombre, string ruc, string dir, string tel, string email)
        {
            // Separamos el HTML para mantener limpio el método de envío
            return $@"
                <html>
                <body style='font-family: Segoe UI, Tahoma, Geneva, Verdana, sans-serif; color: #333; background-color: #f4f4f4; margin: 0; padding: 20px;'>
                    <center>
                        <table width='100%' border='0' cellpadding='0' cellspacing='0' style='max-width: 600px; background-color: #ffffff; border-radius: 12px; box-shadow: 0 4px 10px rgba(0,0,0,0.05); overflow: hidden;'>
                            <tr>
                                <td style='padding: 40px 30px;'>
                                    <div style='text-align: center; margin-bottom: 35px;'>
                                        <img src='cid:LogoEmpresa' style='max-width: 180px; height: auto; display: block; margin: 0 auto;' alt='Logo'/>
                                    </div>
                                    <h2 style='color: #2c3e50; text-align: center; font-size: 24px; margin: 0 0 20px 0;'>Recuperación de Acceso</h2>
                                    <p style='font-size: 16px; line-height: 1.5; text-align: center; color: #555; margin-bottom: 30px;'>
                                        Hola. Hemos recibido una solicitud para restablecer tu contraseña. Usa el siguiente código:
                                    </p>
                                    <div style='background-color: #fff0e6; border-radius: 8px; padding: 25px; text-align: center; border: 2px dashed #e67e22; margin: 30px auto; max-width: 80%;'>
                                        <span style='font-size: 32px; font-weight: bold; letter-spacing: 6px; color: #d35400; display: block;'>{codigo}</span>
                                        <p style='margin: 10px 0 0 0; font-size: 13px; color: #a67c5b;'>Expira en 10 min.</p>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td style='background-color: #f8f9fa; padding: 30px; color: #7f8c8d; font-size: 13px; line-height: 1.8; border-top: 1px solid #eee;'>
                                    <strong style='font-size: 15px; color: #333; display: block; margin-bottom: 10px;'>{nombre}</strong>
                                    🏢 RUC: {ruc}<br>📍 Dir: {dir}<br>📞 Tel: {tel}<br>✉️ Email: {email}
                                </td>
                            </tr>
                        </table>
                    </center>
                </body>
                </html>";
        }

        private string ObtenerMimeType(byte[] imagenBytes)
        {
            if (imagenBytes == null || imagenBytes.Length < 4) return "image/png";
            if (imagenBytes[0] == 0x42 && imagenBytes[1] == 0x4D) return "image/bmp";
            if (imagenBytes[0] == 0x47 && imagenBytes[1] == 0x49 && imagenBytes[2] == 0x46) return "image/gif";
            if (imagenBytes[0] == 0x89 && imagenBytes[1] == 0x50 && imagenBytes[2] == 0x4E && imagenBytes[3] == 0x47) return "image/png";
            if (imagenBytes[0] == 0xFF && imagenBytes[1] == 0xD8) return "image/jpeg";
            return "image/png";
        }

        #endregion
    }
}