# 📚 Resumen Técnico - Identity Implementation

## Archivos Creados (7 archivos nuevos)

### 1. **Models/ApplicationUser.cs**
```csharp
- Clase que extiende IdentityUser
- Campos adicionales: FullName, CreatedAt
- Mapeo automático con Identity
```

### 2. **Controllers/AccountController.cs**
```csharp
- Register (GET/POST): Registra nuevos usuarios
- Login (GET/POST): Autentica usuarios
- Logout (POST): Cierra sesión
- AccessDenied (GET): Página de acceso denegado
- Validación de roles durante registro
```

### 3-5. **ViewModels/**
- `LoginViewModel.cs` - Email, Password, RememberMe
- `RegisterViewModel.cs` - FullName, Email, Password, ConfirmPassword, Role

### 6-8. **Views/Account/**
- `Login.cshtml` - Formulario de inicio de sesión
- `Register.cshtml` - Formulario de registro con selector de rol
- `AccessDenied.cshtml` - Página cuando no tienes permisos

---

## Archivos Modificados (5 archivos)

### 1. **Program.cs**
```csharp
// Líneas agregadas:
- using ClaseEF.Models;
- using Microsoft.AspNetCore.Identity;

// Servicios agregados:
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {...})
	.AddEntityFrameworkStores<ClaseEfContext>()
	.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options => {...});

// Código de inicialización de roles y usuario admin (líneas 29-62)
using (var scope = app.Services.CreateScope()) { ... }

// En el middleware:
app.UseAuthentication();    // ANTES de UseAuthorization()
app.UseAuthorization();
```

### 2. **Data/ClaseEfContext.cs**
```csharp
// Cambios:
- Hereda de: IdentityDbContext<ApplicationUser>
  (antes era: DbContext)

- using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

- En OnModelCreating:
  base.OnModelCreating(modelBuilder);  // PRIMERO
  // ... resto de configuración
```

### 3. **Controllers/*.cs** (5 archivos)
```csharp
// Agregado en cada controlador:
using Microsoft.AspNetCore.Authorization;

[Authorize(Roles = "Inventario")]  // En ClinicasController, etc.
public class [NombreController] : Controller { ... }

// CitasController solo tiene [Authorize] (acceso a ambos roles)
```

### 4. **Views/Shared/_Layout.cshtml**
```razor
// Cambios en la barra de navegación:
- Items filtrados por rol (if User.IsInRole("Inventario"))
- Información del usuario autenticado
- Botones de Login/Logout
- Muestra el rol actual del usuario
```

### 5. **Views/_ViewImports.cshtml**
```razor
// Agregado:
@using ClaseEF.ViewModels
```

---

## Base de Datos

### Tablas Agregadas por Identity
```
AspNetUsers              - Información de usuarios
AspNetRoles             - Roles disponibles
AspNetUserRoles         - Asignación usuario <-> rol
AspNetUserClaims        - Claims de usuario
AspNetRoleClaims        - Claims de rol
AspNetUserLogins        - Logins externos (no usado)
AspNetUserTokens        - Tokens de usuario
```

### Tablas Existentes (Mantenidas)
```
CITAS
Clinicas
Especialidades
Pacientes
Servicios
```

---

## Roles del Sistema

### Rol: Inventario
- **Descripción**: Administrador del sistema
- **Acceso**:
  - ✅ Clínicas (CRUD)
  - ✅ Especialidades (CRUD)
  - ✅ Pacientes (CRUD)
  - ✅ Servicios (CRUD)
  - ✅ Citas (CRUD)
- **Atributo**: `[Authorize(Roles = "Inventario")]`

### Rol: Cliente
- **Descripción**: Usuario regular con acceso limitado
- **Acceso**:
  - ✅ Citas (CRUD)
  - ❌ Clínicas
  - ❌ Especialidades
  - ❌ Pacientes
  - ❌ Servicios
- **Atributo**: `[Authorize]` (sin restricción de rol específico)

---

## Flujo de Autenticación

```
┌─────────────────┐
│ Usuario accede  │
│ a aplicación    │
└────────┬────────┘
		 │
		 ▼
	¿Autenticado?
	/         \
   NO         SÍ
   │          │
   │    ¿Rol autorizado?
   │      /           \
   │    SÍ             NO
   │     │              │
   ▼     ▼              ▼
 Login  Acceso      Acceso
	   Permitido    Denegado
```

---

## Validaciones Implementadas

### En Register
```csharp
✓ FullName: Requerido, max 150 chars
✓ Email: Requerido, formato válido
✓ Password: Requerido, min 6 chars
✓ ConfirmPassword: Debe coincidir con Password
✓ Role: Requerido, solo "Inventario" o "Cliente"
```

### Contraseña
```
Requisitos configurados:
✓ Longitud mínima: 6 caracteres
✗ No requiere caracteres especiales
✗ No requiere mayúsculas
✗ No requiere números
(Configurado en Program.cs para desarrollo)
```

---

## Configuración de Cookies

```csharp
options.LoginPath = "/Account/Login"
options.LogoutPath = "/Account/Logout"
options.AccessDeniedPath = "/Account/AccessDenied"
options.ExpireTimeSpan = 14 días (predeterminado)
```

---

## Usuario Admin Predeterminado

Se crea automáticamente en el startup:

```csharp
Email: admin@clinica.com
Contraseña: Admin123
Nombre: Administrador
Rol: Inventario
EmailConfirmed: true
```

**Ubicación del código**: `Program.cs` líneas 29-62

---

## Flujo de Registro

```
Usuario completa formulario
			↓
Validación de modelo
			↓
Validación de rol
			↓
¿Rol válido?
	  /    \
	NO     SÍ
	 │      │
	 │   Crear ApplicationUser
	 │      │
	 │   Asignar rol
	 │      │
	 │   ¿Creación exitosa?
	 │      /        \
	 │    NO         SÍ
	 │     │          │
	 └─→Error    Redirigir a Login
```

---

## Flujo de Login

```
Usuario ingresa credenciales
			↓
Validación de formato
			↓
PasswordSignInAsync()
			↓
¿Válido?
  /   \
 NO   SÍ
  │    │
  │   Crear cookie
  │    │
  │   ¿ReturnUrl?
  │    /       \
  │   SÍ       NO
  │    │        │
  │  Redir a   Redir a
  │  ReturnUrl  Home
  │
Error en
validación
```

---

## Atributos de Autorización Utilizados

### [Authorize]
```csharp
// Requiere autenticación (ambos roles)
[Authorize]
public class CitasController : Controller { ... }
```

### [Authorize(Roles="Inventario")]
```csharp
// Requiere autenticación + rol específico
[Authorize(Roles = "Inventario")]
public class ClinicasController : Controller { ... }
```

---

## Verificación de Rol en Vistas

### En Razor (.cshtml)
```razor
@if (User.IsInRole("Inventario"))
{
	// Mostrar contenido solo para Inventario
}

@if (User.Identity?.IsAuthenticated ?? false)
{
	// Mostrar contenido si está autenticado
}

@User.Identity?.Name  // Nombre del usuario (Email)
@User.FindFirst(ClaimTypes.Role)?.Value  // Rol del usuario
```

---

## Manejo de Excepciones

### Login fallido
- Modelo válido pero credenciales inválidas
- Mensaje: "Correo o contraseña inválidos"
- Usuario redirigido nuevamente a formulario

### Registro duplicado
- Email ya existe
- Identity retorna error
- Mensaje mostrado en validación

### Acceso denegado
- Usuario autenticado pero sin rol correcto
- Redirigido a `/Account/AccessDenied`
- Página indica restricción

---

## Paquetes NuGet Agregados

```xml
<PackageReference Include="Microsoft.AspNetCore.Identity.EntityFrameworkCore" Version="9.0.6" />
```

**Proporciona:**
- IdentityDbContext
- IdentityUser, IdentityRole
- UserManager, SignInManager
- RoleManager
- Token providers

---

## Comandos EF Utilizados

```bash
# Crear migración inicial
dotnet ef migrations add InitialWithIdentity

# Aplicar migración a BD
dotnet ef database update

# Remover migración
dotnet ef migrations remove

# Descartar BD completa
dotnet ef database drop --force
```

---

## Seguridad

### Implementado
✅ Contraseñas hasheadas con ASP.NET Identity
✅ Protección CSRF con cookies de sesión
✅ Control de acceso por rol
✅ Validación en servidor

### No Implementado (Para Producción)
⚠️ HTTPS obligatorio (development solo)
⚠️ Autenticación multifactor
⚠️ Rate limiting en login
⚠️ Políticas de contraseña complejas

---

## Estructura de Clase ApplicationUser

```csharp
public class ApplicationUser : IdentityUser
{
	// Heredado de IdentityUser:
	public string? UserName { get; set; }
	public string? Email { get; set; }
	public string PasswordHash { get; set; }
	// ... 20+ propiedades más

	// Personalizado:
	public string? FullName { get; set; }
	public DateTime CreatedAt { get; set; }
}
```

---

## Migración de Base de Datos

La migración `InitialWithIdentity` incluye:
- Todas las tablas de Identity
- Todas las tablas existentes (CITAS, Clinicas, etc.)
- Índices y restricciones
- Foreign keys

---

## URLs Importantes

| Ruta | Descripción | Autenticación Requerida |
|------|-------------|-------------------------|
| `/` | Inicio | No |
| `/Account/Register` | Registro | No |
| `/Account/Login` | Login | No |
| `/Account/Logout` | Logout | Sí |
| `/Account/AccessDenied` | Acceso denegado | Opcional |
| `/Citas` | Gestión de citas | Sí (Inventario o Cliente) |
| `/Clinicas` | Gestión de clínicas | Sí (Inventario) |
| `/Especialidades` | Gestión de especialidades | Sí (Inventario) |
| `/Pacientes` | Gestión de pacientes | Sí (Inventario) |
| `/Servicios` | Gestión de servicios | Sí (Inventario) |

---

¡Implementación completada exitosamente! ✅
