# 📱 Sistema de Gestión de Servicio Técnico de Celulares

## 📌 Descripción del proyecto

Este proyecto consiste en el desarrollo de un sistema de escritorio para la gestión de un servicio técnico de celulares.

El sistema permite administrar los equipos que ingresan al servicio técnico, registrando sus datos, la falla que presentan, su estado y la información relacionada con su recepción.

El objetivo principal es facilitar el registro, la consulta y la administración de los equipos, manteniendo organizada la información en una base de datos.


## 🖥️ Vista principal del sistema

La siguiente imagen muestra la pantalla principal del sistema de gestión de servicio técnico de celulares. Desde esta pantalla se pueden visualizar los equipos registrados en la base de datos y acceder a las diferentes operaciones del sistema, como dar de alta, eliminar y modificar registros.

![Pantalla principal del sistema].

<img width="841" height="455" alt="2026-12-26" src="https://github.com/user-attachments/assets/628f13f4-6c12-4a19-9a08-7b68e494479e" />




## 🎯 Objetivo

Desarrollar un sistema informático que permita llevar un control de los celulares recibidos en un servicio técnico, facilitando la gestión de los registros mediante operaciones ABM (Alta, Baja y Modificación), además de la visualización de todos los equipos registrados.

## 🛠️ Tecnologías utilizadas

- **Lenguaje de programación:** C#
- **Entorno de desarrollo:** Visual Studio Community
- **Framework:** .NET Framework 4.7.2
- **Interfaz gráfica:** Windows Forms
- **Base de datos:** MySQL
- **Servidor local:** XAMPP
- **Conector de base de datos:** MySql.Data

## ⚙️ Funcionalidades del sistema

El sistema cuenta con las siguientes funcionalidades:

### 1. Listado de equipos
- Visualizar todos los equipos registrados.
- Mostrar la información en una tabla mediante DataGridView.
- Actualizar el listado para visualizar los cambios realizados.
- La pantalla de listado funciona como pantalla principal del sistema.

### 2. Alta de equipos
Permite registrar un nuevo celular en el sistema mediante un formulario.

Los datos que se pueden ingresar son:
- Marca.
- Modelo.
- Falla del equipo.
- Estado.
- Fecha de recepción.
- Si tiene chip.
- Prestadora telefónica.

### 3. Baja de equipos
Permite buscar un equipo mediante su ID y eliminarlo de la base de datos, previa confirmación del usuario.

### 4. Modificación de equipos
Permite buscar un equipo por su ID, visualizar sus datos y modificar la información registrada.

### 5. Actualización del listado
Permite volver a cargar los registros para visualizar la información actualizada después de realizar operaciones de alta, baja o modificación.

## 🗄️ Base de datos

El sistema utiliza una base de datos MySQL llamada `servicio_tecnico`.

Dentro de ella se encuentra la tabla principal:

**Tabla: `equipos`**

| Campo | Descripción |
|---|---|
| id_equipo | Identificador único del equipo |
| marca | Marca del celular |
| modelo | Modelo del celular |
| falla | Descripción de la falla |
| estado | Estado actual del equipo |
| fecha_recepcion | Fecha en que ingresó al servicio técnico |
| tiene_chip | Indica si el equipo tiene chip |
| prestadora | Empresa telefónica |

El campo `id_equipo` permite identificar cada registro de manera única.

## 📁 Estructura del proyecto

```text
PRUEBA/
│
├── PRUEBA.sln
├── PRUEBA.csproj
├── Program.cs
│
├── Clases/
│   └── CConexion.cs
│
├── Formularios/
│   ├── FrmListado.cs
│   ├── FrmListado.Designer.cs
│   ├── FrmAlta.cs
│   ├── FrmAlta.Designer.cs
│   ├── FrmBaja.cs
│   ├── FrmBaja.Designer.cs
│   ├── FrmModificar.cs
│   └── FrmModificar.Designer.cs
│
├── Properties/
│
├── App.config
├── packages.config
└── .gitignore
```

## 🚀 Instalación y ejecución

Para ejecutar el proyecto se deben seguir estos pasos:

1. Descargar o clonar el repositorio de GitHub.
2. Abrir el archivo `PRUEBA.sln` desde Visual Studio Community.
3. Iniciar XAMPP y activar el servicio MySQL.
4. Ingresar a phpMyAdmin.
5. Crear la base de datos llamada `servicio_tecnico`.
6. Importar el archivo SQL con la estructura de la tabla `equipos`.
7. Verificar la cadena de conexión en el archivo `CConexion.cs`.
8. Restaurar los paquetes NuGet si Visual Studio lo solicita.
9. Ejecutar el proyecto desde Visual Studio.

## 🔌 Conexión a la base de datos

La conexión se realiza mediante la clase `CConexion.cs`, utilizando el conector MySql.Data.

La configuración de conexión debe adaptarse a los datos del servidor MySQL instalado en cada computadora.

## 📚 Operaciones ABM

El sistema implementa las siguientes operaciones:

- **Alta:** permite incorporar nuevos equipos.
- **Baja:** permite eliminar equipos existentes.
- **Modificación:** permite actualizar los datos de los equipos.
- **Listado:** permite consultar todos los registros almacenados.

## 💻 Herramientas de desarrollo

- Visual Studio Community.
- XAMPP.
- phpMyAdmin.
- MySQL.
- Git y GitHub.

## 👩‍💻 Autoría

Proyecto desarrollado con fines educativos, como práctica de programación y desarrollo de aplicaciones de escritorio con C#, Windows Forms y MySQL.

---

**Sistema de Gestión de Servicio Técnico de Celulares**

Proyecto ABM desarrollado en C#.
