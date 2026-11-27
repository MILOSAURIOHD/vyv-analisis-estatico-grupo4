# Semana 5 — Análisis estático (Grupo 4)

Módulo evaluado: `CapaDeNegocios/USUARIOS` + `CapaDeDatos/csConexionbd.cs` del prototipo FincaSanRafael (C#, .NET Framework 4.8).

## Carpetas
- `original/`: código tal como se analizó. Las dos credenciales reales se reemplazaron por `<OCULTA>` para poder publicarlo.
- `corregido/`: código con las correcciones C-1 a C-5 (incluye la clase nueva `USUARIOS/csSeguridad.cs`).
- `analisis/`: proyecto auxiliar de Roslyn Analyzers, salidas (`build_*.txt`) y resultados SARIF.
- `correcciones.diff`: diferencias entre original y corregido.

## Reproducir el análisis (.NET 8 SDK)
```
cd analisis
dotnet build -nologo -v q
dotnet build -nologo -v q -p:CodigoFuente=../corregido -p:ErrorLog=resultados_corregido.sarif
```
En Windows puedes borrar `Stubs/` y `nuget.config` y agregar el paquete `System.Data.SqlClient`.

## Llevar las correcciones al proyecto real
1. Copiar los archivos de `corregido/` sobre la solución.
2. Agregar `<Compile Include="USUARIOS\csSeguridad.cs" />` en `CapaDeNegocios.csproj`.
3. Definir las variables de entorno (en cmd):
```
setx FINCA_DB_CONEXION "Server=...;Database=bdFincaSanRafael;User Id=...;Password=...;"
setx FINCA_SMTP_USUARIO "correo@uteq.edu.ec"
setx FINCA_SMTP_CLAVE "clave-de-aplicacion"
```
