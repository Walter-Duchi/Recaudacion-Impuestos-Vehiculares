# Recaudación de Impuestos de Vehículos

Sistema de escritorio para la gestión y recaudación de impuestos vehiculares, desarrollado en C# con Windows Forms y .NET 6. Permite registrar vehículos y propietarios, controlar deudas y pagos, generar comprobantes en PDF, enviar notificaciones por correo electrónico, realizar seguimiento de pagos y producir informes de gestión.

---

## Tabla de contenidos

- [Descripción general](#descripción-general)
- [Tecnologías utilizadas](#tecnologías-utilizadas)
- [Arquitectura del proyecto](#arquitectura-del-proyecto)
- [Requisitos previos](#requisitos-previos)
- [Configuración de la base de datos](#configuración-de-la-base-de-datos)
- [Configuración de la cadena de conexión](#configuración-de-la-cadena-de-conexión)
- [Compilación y ejecución](#compilación-y-ejecución)
- [Módulos del sistema](#módulos-del-sistema)
- [Estructura del proyecto](#estructura-del-proyecto)
- [Licencia](#licencia)
- [Preguntas frecuentes](#preguntas-frecuentes)
- [Autor](#autor)

---

## Descripción general

Este sistema automatiza el proceso de recaudación de impuestos vehiculares para una entidad municipal o institución recaudadora. Centraliza la información de personas, vehículos y deudas en una base de datos SQL Server, y ofrece al operador herramientas para registrar pagos, emitir comprobantes PDF, enviar confirmaciones por correo al contribuyente y generar informes de gestión exportables.

El proyecto fue construido aplicando el patrón MVC (Modelo-Vista-Controlador) con capas bien definidas, separando la lógica de acceso a datos (`Controlador`), las entidades del dominio (`Modelo`) y los formularios de usuario (`Vista`).

---

## Tecnologías utilizadas

### Framework y lenguaje
| Tecnología | Versión | Propósito |
|---|---|---|
| C# | 10 | Lenguaje principal de desarrollo |
| .NET | 6.0 (Windows) | Framework de la aplicación |
| Windows Forms | .NET 6 | Framework de interfaz gráfica de escritorio |
| Visual Studio | 2022 | Entorno de desarrollo |

### Base de datos
| Tecnología | Versión | Propósito |
|---|---|---|
| SQL Server Express | 2019+ | Motor de base de datos relacional |
| System.Data.SqlClient | 4.8.6 | Proveedor ADO.NET clásico |
| Microsoft.Data.SqlClient | 5.1.5 | Proveedor ADO.NET moderno con soporte TLS actualizado |

### Librerías NuGet
| Paquete | Versión | Propósito |
|---|---|---|
| itext7 | 8.0.3 | Generación de documentos PDF con iText 7 |
| Microsoft.SqlServer.Server | 1.0.0 | Tipos de servidor SQL Server para compatibilidad |

### Funcionalidades del sistema .NET
| API / Clase | Propósito |
|---|---|
| `SmtpClient` / `MailMessage` | Envío de correos de confirmación de pago vía Gmail SMTP (TLS, puerto 587) |
| `PrintDocument` / `PrintDialog` | Impresión física de comprobantes de pago |
| `SqlDataAdapter` / `DataTable` | Carga de datos relacionales en controles de formulario |
| `SqlParameter` | Parametrización de consultas SQL para prevenir inyección |

---

## Arquitectura del proyecto

El proyecto sigue el patrón MVC con tres capas claramente separadas:

```
Vista (Windows Forms)
    │
    ├── frmMenuPrincipal     — Menú de navegación central
    ├── FrmVehiculo          — ABM de vehículos y propietarios
    ├── frmControlPagos      — Registro de pagos + PDF + correo
    ├── frmSeguimientoPagos  — Consulta y seguimiento del estado de deudas
    ├── frmEnvioCartas       — Envío masivo de notificaciones
    └── frmGeneracionInformes — Exportación de informes de gestión
         │
         ▼
Controlador
    ├── ConeccionSQL         — Gestión del ciclo de vida de SqlConnection (IDisposable)
    └── ManageSQL            — Ejecución de comandos SQL y recuperación de DataTable
         │
         ▼
Modelo
    └── Modelo.cs            — Entidades del dominio de negocio
         │
         ▼
SQL Server (RIV_BD)
    └── Tablas: Persona, Vehiculo, Deuda, Pago
```

`ConeccionSQL` implementa `IDisposable` y gestiona la apertura, cierre y liberación de la conexión. `ManageSQL` es la capa de acceso a datos que expone dos métodos genéricos: `EjecutarSQL` para comandos de escritura (INSERT, UPDATE, DELETE) y `ObtenerDatos` para consultas de lectura que retornan `DataTable`.

---

## Requisitos previos

- [Visual Studio 2022](https://visualstudio.microsoft.com/) con la carga de trabajo **Desarrollo de escritorio de .NET**
- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- [SQL Server Express 2019](https://www.microsoft.com/es-es/sql-server/sql-server-downloads) o superior
- [SQL Server Management Studio (SSMS)](https://learn.microsoft.com/es-es/sql/ssms/download-sql-server-management-studio-ssms) para administrar la base de datos

---

## Configuración de la base de datos

### 1. Crear la base de datos

Abrir SSMS, conectarse a la instancia local y ejecutar:

```sql
CREATE DATABASE RIV_BD;
```

### 2. Crear las tablas

Ejecutar el siguiente script en la base de datos `RIV_BD`:

```sql
CREATE TABLE Persona (
    id       INT IDENTITY(1,1) PRIMARY KEY,
    Nombres  NVARCHAR(100) NOT NULL,
    Apellidos NVARCHAR(100) NOT NULL,
    DNI      NVARCHAR(20)  NOT NULL UNIQUE,
    Correo   NVARCHAR(150)
);

CREATE TABLE Vehiculo (
    id         INT IDENTITY(1,1) PRIMARY KEY,
    id_persona INT NOT NULL REFERENCES Persona(id),
    Placa      NVARCHAR(20)  NOT NULL UNIQUE,
    Modelo     NVARCHAR(100) NOT NULL,
    Anio       INT
);

CREATE TABLE Deuda (
    id          INT IDENTITY(1,1) PRIMARY KEY,
    id_vehiculo INT NOT NULL REFERENCES Vehiculo(id),
    Monto       DECIMAL(10,2) NOT NULL,
    Fecha_Emision DATE NOT NULL,
    Estado      INT NOT NULL DEFAULT 0
);

CREATE TABLE Pago (
    id       INT IDENTITY(1,1) PRIMARY KEY,
    id_deuda INT NOT NULL REFERENCES Deuda(id),
    Tipo     INT NOT NULL,
    Fecha_Pago DATE NOT NULL
);
```

---

## Configuración de la cadena de conexión

La cadena de conexión está definida en dos lugares. Ambos deben apuntar a tu instancia de SQL Server:

### App.config

```xml
<connectionStrings>
    <add name="RecaudaciónImpuestosVehiculos.Properties.Settings.cn"
         connectionString="Data Source=TU_SERVIDOR\SQLEXPRESS;Initial Catalog=RIV_BD;Integrated Security=True"
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

### ConeccionSQL.cs

```csharp
connectionString = "Data Source=TU_SERVIDOR\SQLEXPRESS;Initial Catalog=RIV_BD;Integrated Security=True";
```

Reemplazar `TU_SERVIDOR` por el nombre de tu equipo o instancia SQL Server. Con SQL Server Express instalado localmente, el valor habitual es `(local)\SQLEXPRESS` o `.\SQLEXPRESS`.

---

## Compilación y ejecución

### Desde Visual Studio

1. Abrir el archivo `RecaudaciónImpuestosVehiculos.sln` con Visual Studio 2022.
2. Visual Studio restaurará automáticamente los paquetes NuGet al abrir la solución.
3. Verificar que la cadena de conexión en `App.config` y `ConeccionSQL.cs` apunte a tu instancia SQL Server.
4. Presionar `F5` para compilar y ejecutar en modo debug, o `Ctrl+F5` para ejecutar sin depurador.

### Desde la línea de comandos

```bash
dotnet restore
dotnet build
dotnet run --project RecaudaciónImpuestosVehiculos\RecaudaciónImpuestosVehiculos.csproj
```

### Compilar el ejecutable

```bash
dotnet publish -c Release -r win-x64 --self-contained true
```

El ejecutable se generará en `bin\Release\net6.0-windows\win-x64\publish\`.

---

## Módulos del sistema

### Menú Principal (`frmMenuPrincipal`)
Panel de navegación central desde el que se accede a todos los módulos del sistema. Actúa como formulario padre y gestiona la visibilidad de los formularios hijos.

### Gestión de Vehículos (`FrmVehiculo`)
Registro y administración de vehículos y sus propietarios. Permite dar de alta personas con DNI, nombre, apellido y correo electrónico, asociarles vehículos con placa y modelo, y gestionar las deudas vinculadas a cada unidad.

### Control de Pagos (`frmControlPagos`)
Módulo central del sistema. Desde aquí el operador:
- Registra pagos vinculando un ID de deuda con el tipo de pago (ventanilla o depósito bancario) y la fecha.
- Genera automáticamente un comprobante PDF en el escritorio del usuario usando **iText7** tras confirmar el pago.
- Envía un correo de confirmación al propietario del vehículo a través de **Gmail SMTP** (TLS, puerto 587).
- Permite imprimir el comprobante mediante el diálogo estándar de impresión de Windows.

### Seguimiento de Pagos (`frmSeguimientoPagos`)
Consulta del historial de pagos y estado actual de deudas por propietario, vehículo o período. Permite al operador verificar qué deudas han sido saldadas y cuáles permanecen pendientes.

### Envío de Cartas (`frmEnvioCartas`)
Módulo para el envío masivo o individual de notificaciones por correo electrónico a contribuyentes con deudas pendientes o con pagos próximos a vencer.

### Generación de Informes (`frmGeneracionInformes`)
Producción de reportes de gestión: recaudación por período, vehículos con deudas pendientes, historial de pagos y estadísticas generales. Los informes pueden exportarse como documentos para su archivo o presentación.

---

## Estructura del proyecto

```
RecaudacionImpuestosVehiculos/
├── RecaudaciónImpuestosVehiculos/
│   ├── Controlador/
│   │   ├── ConeccionSQL.cs          # Gestión del ciclo de vida de SqlConnection (IDisposable)
│   │   ├── ManageSQL.cs             # Capa de acceso a datos: EjecutarSQL y ObtenerDatos
│   │   └── controllador.cs          # Clase base del controlador
│   ├── Modelo/
│   │   └── modelo.cs                # Entidades del dominio de negocio
│   ├── Vista/
│   │   ├── frmMenuPrincipal.cs      # Formulario raíz — menú de navegación
│   │   ├── FrmVehiculo.cs           # ABM de vehículos y propietarios
│   │   ├── frmControlPagos.cs       # Registro de pagos, PDF y correo
│   │   ├── frmSeguimientoPagos.cs   # Seguimiento del estado de deudas
│   │   ├── frmEnvioCartas.cs        # Notificaciones a contribuyentes
│   │   ├── frmGeneracionInformes.cs # Informes de gestión
│   │   └── frmUsuarios.cs           # Gestión de usuarios del sistema
│   ├── imagenes/                    # Recursos visuales e ícono de la aplicación
│   ├── App.config                   # Cadena de conexión a SQL Server
│   ├── SuperMain.cs                 # Punto de entrada de la aplicación
│   └── RecaudaciónImpuestosVehiculos.csproj
├── RecaudaciónImpuestosVehiculos.sln
└── LICENSE                          # Licencia CC0 1.0 Universal
```

---

## Licencia

Este proyecto está publicado bajo la licencia **CC0 1.0 Universal** (Creative Commons Zero). El autor renuncia a todos los derechos de autor en la medida en que la ley lo permite, permitiendo que cualquier persona use, modifique y distribuya el proyecto sin restricciones ni atribución obligatoria.

---

## Preguntas frecuentes

**¿Por qué se usan dos proveedores de SqlClient (`System.Data.SqlClient` y `Microsoft.Data.SqlClient`)?**
El proveedor `System.Data.SqlClient` es el clásico incluido en .NET Framework, requerido por algunas dependencias heredadas. `Microsoft.Data.SqlClient` es el proveedor moderno y activamente mantenido por Microsoft, con soporte para versiones más recientes de TLS y autenticación de Azure AD. Ambos coexisten en el proyecto por compatibilidad.

**¿Cómo funciona el envío de correos?**
El módulo de control de pagos usa `SmtpClient` con el servidor `smtp.gmail.com` en el puerto 587 con TLS habilitado. Las credenciales son una cuenta de Gmail configurada con una contraseña de aplicación (App Password), no la contraseña principal de la cuenta. Para usar el sistema con tu propia cuenta, actualizá las credenciales en `frmControlPagos.cs`.

**¿Dónde se guarda el PDF generado tras un pago?**
El comprobante PDF se guarda automáticamente en el escritorio del usuario con el nombre `Pago.pdf`, usando `Environment.GetFolderPath(Environment.SpecialFolder.Desktop)`. Si ya existe un archivo con ese nombre, se sobreescribe.

**¿Qué significa el campo `Tipo` en la tabla `Pago`?**
Es un entero que codifica el método de pago: `1` corresponde a pago en ventanilla y `2` a depósito bancario domiciliado. La conversión entre texto y número se realiza en `ObtenerTipoPagoDesdeTexto()` dentro de `frmControlPagos`.

**¿Cómo se previene la inyección SQL?**
Todas las consultas que reciben datos del usuario se ejecutan con `SqlParameter`, que parametriza los valores antes de enviarlos al motor. Ningún valor de formulario se concatena directamente en las cadenas SQL.

**¿El sistema funciona con SQL Server en un servidor remoto?**
Sí. Solo hay que cambiar `Data Source` en la cadena de conexión por la IP o nombre del servidor remoto y asegurarse de que SQL Server tenga habilitadas las conexiones TCP/IP y el puerto 1433 abierto en el firewall.

**¿Qué versión de iText se usa y tiene alguna restricción de licencia?**
Se usa iText7 versión 8.0.3. iText7 usa una licencia dual: AGPL para proyectos de código abierto, y una licencia comercial para proyectos propietarios. Al estar el proyecto publicado bajo CC0, el uso bajo AGPL es compatible. Si se quiere usar en un producto comercial cerrado, se requiere adquirir la licencia comercial de iText.

---

## Autor

**Walter Alejandro Duchi Rivera**

Desarrollador Full Stack con experiencia en React, .NET y arquitecturas orientadas a eventos con WebSockets.

- GitHub: [@WalterDuchi](https://github.com/Walter-Duchi)
- LinkedIn: [linkedin.com/in/walter-duchi](https://www.linkedin.com/in/walter-duchi/)
- Portafolio Profesional: [Walter Duchi](https://portafolio-theta-ten-87.vercel.app/)
- Correo: [waltduchi@gmail.com](mailto:waltduchi@gmail.com)
- WhatsApp: [+593 993 516 268](https://wa.me/593993516268)

---

*Proyecto desarrollado como parte del portafolio profesional.*
