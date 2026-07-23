# 🚀 Guía de Prueba Rápida - Identity con Roles

## Primeros Pasos (5 minutos)

### 1. Ejecutar la Aplicación
```bash
cd "ClaseEF 1"
dotnet run
```
La aplicación estará en: `https://localhost:7123` (o el puerto que muestre)

---

## 📝 Escenario 1: Usuario Sin Autenticación

1. Accede a la página de inicio
2. Verás un mensaje pidiendo que **inicies sesión** o **crees una cuenta**
3. En la navegación solo verás "Inicio"
4. Si intentas acceder a `/Citas`, serás redirigido a login

---

## ✅ Escenario 2: Usuario Admin (Preconfigurado)

1. Haz clic en **"Iniciar Sesión"**
2. Usa:
   - **Email**: `admin@clinica.com`
   - **Contraseña**: `Admin123`
   - **Recuérdame**: Puedes marcarlo

3. ✔️ **Verás acceso a todos los módulos**:
   - Clínicas
   - Especialidades
   - Pacientes
   - Servicios
   - Citas

4. Prueba crear una clínica:
   - Navega a **Clínicas**
   - Haz clic en **Crear Nueva**
   - Completa el formulario
   - Haz clic en **Guardar**

---

## 👥 Escenario 3: Crear Usuario Cliente

1. Haz clic en **"Crear Cuenta"** (o **Cerrar Sesión** si estás logged in)
2. Completa el formulario:
   - **Nombre Completo**: `Juan Cliente`
   - **Correo**: `cliente@clinica.com`
   - **Contraseña**: `cliente123`
   - **Confirmar Contraseña**: `cliente123`
   - **Tipo de Usuario**: **Cliente** ⬅️ IMPORTANTE

3. Haz clic en **"Crear Cuenta"**
4. Inicia sesión con estas credenciales

5. ⚠️ **Verás restricciones**:
   - Solo "Citas" aparece en la navegación
   - Si intentas acceder a `/Clinicas`, obtendrás "Acceso Denegado"

6. Prueba crear una cita:
   - Haz clic en **Citas**
   - Haz clic en **Crear Nueva Cita**
   - Completa el formulario y guarda

---

## 👨‍💼 Escenario 4: Crear Usuario Inventario

1. **Cerrar Sesión** (si estás como Cliente)
2. Haz clic en **"Crear Cuenta"**
3. Completa el formulario:
   - **Nombre Completo**: `María Inventario`
   - **Correo**: `inventario@clinica.com`
   - **Contraseña**: `inventario123`
   - **Confirmar Contraseña**: `inventario123`
   - **Tipo de Usuario**: **Inventario** ⬅️ IMPORTANTE

4. Inicia sesión con estas credenciales

5. ✔️ **Tendrás acceso completo**:
   - Clínicas
   - Especialidades
   - Pacientes
   - Servicios
   - Citas

---

## 🔒 Escenario 5: Probar Acceso Denegado

1. **Siendo Cliente**: 
   - Intenta acceder a `https://localhost:7123/Clinicas`
   - Deberías ver una página de "Acceso Denegado"

2. **Siendo Inventario**:
   - Tendrás acceso a `/Clinicas` sin problemas

---

## 🔄 Cambiar de Usuario

### Opción 1: Cerrar Sesión
1. Haz clic en tu **nombre de usuario** en la barra de navegación
2. Haz clic en **"Cerrar Sesión"**
3. Accede a **"Iniciar Sesión"** e ingresa otro usuario

### Opción 2: Usar Incógnito
- Abre una ventana de **navegación privada/incógnito**
- La sesión será independiente

---

## 🗄️ Ver Información de la Base de Datos

### SQL Server Management Studio (SSMS)
1. Abre SSMS
2. Conéctate a: `(localdb)\MSSQLLocalDB`
3. Expande **Databases**
4. Encontrarás **CASO_PRACTICO_MEDICO**
5. Explora las tablas:
   - `AspNetUsers` - Usuarios registrados
   - `AspNetRoles` - Roles disponibles
   - `AspNetUserRoles` - Asignaciones de rol a usuario
   - `CITAS`, `Clinicas`, etc. - Tablas de negocio

### Query de Prueba
```sql
-- Ver todos los usuarios
SELECT Id, UserName, Email, FullName FROM AspNetUsers;

-- Ver roles de cada usuario
SELECT u.UserName, r.Name as RoleName
FROM AspNetUsers u
INNER JOIN AspNetUserRoles ur ON u.Id = ur.UserId
INNER JOIN AspNetRoles r ON ur.RoleId = r.Id;

-- Ver roles disponibles
SELECT * FROM AspNetRoles;
```

---

## 📋 Resumen de Cambios

| Componente | Cambio |
|-----------|--------|
| **Autenticación** | Agregada con ASP.NET Identity |
| **Roles** | 2 roles: Inventario y Cliente |
| **Base de Datos** | Tablas de Identity agregadas |
| **Controladores** | Protegidos con `[Authorize]` |
| **Vistas** | Navegación dinámica según rol |
| **Usuario Admin** | admin@clinica.com / Admin123 |

---

## ⚙️ Comandos Útiles

```bash
# Ver estado de LocalDB
sqllocaldb info mssqllocaldb

# Iniciar LocalDB
sqllocaldb start mssqllocaldb

# Ver migraciones
dotnet ef migrations list

# Ver cambios pendientes en la BD
dotnet ef migrations add <nombre> --dry-run

# Recrear base de datos
dotnet ef database drop --force
dotnet ef database update
```

---

## 🎓 Conceptos Aprendidos

✅ **Identity Framework**
- Gestión de usuarios y autenticación
- Roles y autorización

✅ **Control de Acceso**
- Atributo `[Authorize]`
- Atributo `[Authorize(Roles="...")]`
- Redireccionamiento a login

✅ **Flujo de Autenticación**
- Registro → Validation → Creación de usuario
- Login → Búsqueda → Validación de contraseña → Cookie

✅ **Personalización**
- `ApplicationUser` con campos adicionales
- Roles personalizados

---

¡Listo! Prueba todos los escenarios y verifica que el sistema funcione correctamente. 🎉
