# Análisis estático de código fuente — Grupo 4

**Universidad Técnica Estatal de Quevedo** · Ingeniería de Software · Verificación y Validación de Software
Quinto semestre — Paralelo B · Docente: José Steven Cordero Bazurto

**Integrantes**
- Tahiny Mel Chavarría Cuenca
- Edson Daniel Fuertes Arraes
- Génesis Adriana Gutiérrez Ortega

## Descripción
Práctica de análisis estático sobre el módulo de usuarios (`CapaDeNegocios/USUARIOS`) y la capa de acceso a datos (`CapaDeDatos/csConexionbd.cs`) del prototipo de escritorio de la finca "San Rafael" (C#, .NET Framework 4.8). Se compara una inspección manual con los resultados de **Roslyn Analyzers** y se documentan las correcciones aplicadas.

## Estructura
```
Semana5/
├── informe/           Informe en LaTeX y PDF
└── codigo/
    ├── original/          Código tal como se analizó
    ├── corregido/         Código con las correcciones C-1 a C-5
    ├── analisis/          Configuración de Roslyn Analyzers y resultados
    ├── correcciones.diff  Diferencias entre original y corregido
    └── README.md          Instrucciones para reproducir el análisis
```

## Correcciones aplicadas
| ID | Hallazgo | Corrección |
|----|----------|------------|
| C-1 | H-01 | Credenciales de base de datos y correo leídas desde variables de entorno |
| C-2 | H-04 | Código de recuperación generado con `RandomNumberGenerator` |
| C-3 | H-05 | Validación de valores nulos en inicio de sesión y contraseñas |
| C-4 | H-06 | Cifrado de contraseñas centralizado en `csSeguridad` |
| C-5 | H-07 | Captura de excepciones específicas en el envío de correo |

**Resultado:** las advertencias bajaron de 43 a 36 y se eliminó la única alerta de seguridad detectada por la herramienta.

## Reproducir el análisis
Requiere .NET 8 SDK:
```
cd Semana5/codigo/analisis
dotnet build -nologo -v q
dotnet build -nologo -v q -p:CodigoFuente=../corregido -p:ErrorLog=resultados_corregido.sarif
```

> Las credenciales reales del código original se reemplazaron por `<OCULTA>` antes de publicar este repositorio.