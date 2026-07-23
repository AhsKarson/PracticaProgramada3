# ClaseEF - Sistema de Gestión Médica con Identity y Roles

## 📋 Descripción

Este proyecto es una aplicación ASP.NET MVC con Entity Framework Core y SQL Server, implementada con un **sistema de autenticación Identity** que incluye **dos roles de usuario**:

- **Inventario**: Rol de administrador con acceso completo al sistema
- **Cliente**: Rol con acceso limitado a ciertos módulos

## 🎯 Características Implementadas

### ✅ Autenticación y Autorización
- Sistema de registro e inicio de sesión con **ASP.NET Identity**
- **Dos roles predefinidos**: Inventario y Cliente
- Cookies de sesión seguras
- Usuario administrador por defecto (admin@clinica.com / Admin123)

### ✅ Control de Acceso por Rol
- **Inventario**: Acceso a Clínicas, Especialidades, Pacientes, Servicios y Citas
- **Cliente**: Acceso únicamente a Citas
- Vistas filtradas según el rol del usuario
- Barra de navegación dinámica que muestra/oculta opciones según el rol

### ✅ Base de Datos
- Integración con **SQL Server LocalDB**
- Tablas de Identity (AspNetUsers, AspNetRoles, etc.)
- Tablas existentes: CITAS, Clinicas, Especialidades, Pacientes, Servicios
- Migraciones EF Core para manejar cambios

### ✅ Interfaz de Usuario
- Formularios de login y registro elegantes
- Página de acceso denegado
- Información del usuario autenticado en la barra de navegación
- Alertas dinámicas según el rol

---

## 🚀 Cómo Usar

### 1. **Crear una Cuenta**
- Ve a la página de inicio (sin autenticar)
- Haz clic en "Crear Cuenta" o usa el botón en la barra de navegación
- Completa el formulario con:
  - **Nombre completo**: Tu nombre
  - **Correo**: Tu email
  - **Contraseña**: Al menos 6 caracteres
  - **Tipo de Usuario**: 
	- Inventario (para acceso completo)
	- Cliente (para acceso limitado)

### 2. **Iniciar Sesión**
- Usa tu correo y contraseña
- Marca "Recuérdame" para mantener la sesión activa

### 3. **Acceder a los Módulos**
- Si eres **Inventario**: Tendrás acceso a todos los módulos
- Si eres **Cliente**: Solo verás Citas en la navegación

### 4. **Cerrar Sesión**
- Haz clic en "Cerrar Sesión" en la barra de navegación

---

## 📊 Usuario Administrador de Prueba

Se crea automáticamente al iniciar la aplicación:

```
Email: admin@clinica.com
Contraseña: Admin123
Rol: Inventario
```

---

## 🏗️ Estructura del Proyecto

```
ClaseEF 1/
├── Controllers/
│   ├── AccountController.cs          ← Autenticación (Login, Register, Logout)
│   ├── CitasController.cs            ← Gestión de Citas [Authorize]
│   ├── ClinicasController.cs         ← Gestión de Clínicas [Authorize(Roles="Inventario")]
│   ├── EspecialidadesController.cs   ← Gestión de Especialidades [Authorize(Roles="Inventario")]
│   ├── PacientesController.cs        ← Gestión de Pacientes [Authorize(Roles="Inventario")]
│   ├── ServiciosController.cs        ← Gestión de Servicios [Authorize(Roles="Inventario")]
│   └── HomeController.cs
├── Models/
│   ├── ApplicationUser.cs            ← Usuario personalizado con Identity
│   ├── CITA.cs
│   ├── Clinica.cs
│   ├── Especialidade.cs
│   ├── Paciente.cs
│   ├── Servicio.cs
│   └── ...
├── ViewModels/
│   ├── LoginViewModel.cs             ← Formulario de login
│   ├── RegisterViewModel.cs          ← Formulario de registro
│   ├── CitaFormViewModel.cs
│   └── ...
├── Views/
│   ├── Account/
│   │   ├── Login.cshtml              ← Página de inicio de sesión
│   │   ├── Register.cshtml           ← Página de registro
│   │   └── AccessDenied.cshtml       ← Página de acceso denegado
│   ├── Citas/
│   ├── Clinicas/
│   ├── Especialidades/
│   ├── Pacientes/
│   ├── Servicios/
│   ├── Home/
│   └── Shared/
│       └── _Layout.cshtml            ← Layout con navegación dinámica
├── Data/
│   └── ClaseEfContext.cs             ← DbContext con Identity
├── Migrations/
│   └── InitialWithIdentity.cs        ← Migración con tablas de Identity
├── Program.cs                        ← Configuración de servicios
└── appsettings.json                  ← Configuración (conexión a BD)
```

---

## 🔐 Detalles Técnicos

### Configuración de Identity en Program.cs

```csharp
// Servicios de Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
	options.Password.RequiredLength = 6;
	options.Password.RequireNonAlphanumeric = false;
	// ... más configuraciones
})
.AddEntityFrameworkStores<ClaseEfContext>()
.AddDefaultTokenProviders();

// Rutas de autenticación
builder.Services.ConfigureApplicationCookie(options =>
{
	options.LoginPath = "/Account/Login";
	options.LogoutPath = "/Account/Logout";
	options.AccessDeniedPath = "/Account/AccessDenied";
});

// Crear roles y usuario admin
// (Código que se ejecuta al iniciar la aplicación)
```

### Protección de Controladores

```csharp
// Citas: Solo autenticados
[Authorize]
public class CitasController : Controller { ... }

// Clínicas: Solo rol Inventario
[Authorize(Roles = "Inventario")]
public class ClinicasController : Controller { ... }

// Servicios: Solo rol Inventario
[Authorize(Roles = "Inventario")]
public class ServiciosController : Controller { ... }
```

### ApplicationUser Personalizado

```csharp
public class ApplicationUser : IdentityUser
{
	public string? FullName { get; set; }
	public DateTime CreatedAt { get; set; } = DateTime.Now;
}
```

---

## 📝 Cambios Realizados

### 1. **Nuevos Archivos Creados**
- `Models/ApplicationUser.cs` - Usuario personalizado
- `Controllers/AccountController.cs` - Controlador de autenticación
- `ViewModels/LoginViewModel.cs` - ViewModel para login
- `ViewModels/RegisterViewModel.cs` - ViewModel para registro
- `Views/Account/Login.cshtml` - Página de login
- `Views/Account/Register.cshtml` - Página de registro
- `Views/Account/AccessDenied.cshtml` - Página de acceso denegado
- `Migrations/InitialWithIdentity.cs` - Migración con tablas de Identity

### 2. **Archivos Modificados**
- `Program.cs` - Agregados servicios de Identity y creación de roles
- `Data/ClaseEfContext.cs` - Herencia de `IdentityDbContext<ApplicationUser>`
- `Controllers/*.cs` - Agregados atributos `[Authorize]` y `[Authorize(Roles="...")]`
- `Views/Shared/_Layout.cshtml` - Navegación dinámica y info del usuario
- `Views/_ViewImports.cshtml` - Imports para ViewModels
- `ClaseEF.csproj` - Agregado paquete `Microsoft.AspNetCore.Identity.EntityFrameworkCore`

### 3. **Configuración**
- `appsettings.json` - Sin cambios (conexión ya existía)

---

## 🔄 Flujo de Trabajo

### Registro de Usuario
1. Usuario accede a `/Account/Register`
2. Completa formulario con datos personales y selecciona rol
3. Sistema valida formulario
4. Se crea `ApplicationUser` con el rol asignado
5. Se redirige a página de login

### Inicio de Sesión
1. Usuario accede a `/Account/Login`
2. Ingresa correo y contraseña
3. Sistema valida credenciales contra Identity
4. Si son correctas, crea cookie de sesión
5. Se redirige a página anterior o a Home
6. Barra de navegación se actualiza con nombre de usuario y rol

### Control de Acceso
1. Usuario solicita acceder a un módulo
2. Atributo `[Authorize]` verifica autenticación
3. Atributo `[Authorize(Roles="...")]` verifica rol
4. Si no cumple: redirige a `/Account/AccessDenied`
5. Si cumple: permite acceso

---

## 🧪 Pruebas Recomendadas

1. **Crear usuario Cliente**
   - Registra con rol "Cliente"
   - Verifica que solo veas "Citas" en navegación

2. **Crear usuario Inventario**
   - Registra con rol "Inventario"
   - Verifica que veas todos los módulos

3. **Acceso Denegado**
   - Siendo Cliente, intenta acceder a `/Clinicas`
   - Deberías ver página de acceso denegado

4. **Usuario Admin**
   - Usa email `admin@clinica.com` con contraseña `Admin123`
   - Verifica acceso total

5. **Gestión de Datos**
   - Crea clínicas, especialidades, servicios (si eres Inventario)
   - Crea citas (cualquier rol autenticado)

---

## 📦 Paquetes NuGet Utilizados

- `Microsoft.AspNetCore.Identity.EntityFrameworkCore` v9.0.6
- `Microsoft.EntityFrameworkCore.SqlServer` v9.0.6
- `Microsoft.EntityFrameworkCore.Design` v9.0.6

---

## ⚙️ Configuración de Base de Datos

### Migración
```bash
cd "ClaseEF 1"
dotnet ef migrations add InitialWithIdentity
dotnet ef database update
```

### Recrear Base de Datos
```bash
dotnet ef database drop --force
dotnet ef database update
```

---

## 🐛 Solución de Problemas

### "El usuario no existe"
- Verifica que el correo sea exactamente igual
- Ten en cuenta mayúsculas/minúsculas en Identity

### "Acceso denegado"
- Verifica tu rol: Haz click en tu nombre en la barra de navegación
- Solicita acceso con el rol correcto al administrador

### "Conexión rechazada"
- Verifica que LocalDB esté corriendo: `sqllocaldb start mssqllocaldb`
- Verifica la cadena de conexión en `appsettings.json`

---

## 📄 Licencia

Este es un proyecto educativo para la Práctica Programada #2.

---

## 👤 Autor

Proyecto base modificado para agregar Identity y Roles en .NET 9
