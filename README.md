# AuthApi

API RESTful de autenticación y gestión de acceso construida con **ASP.NET Core**, **Entity Framework Core** y **PostgreSQL**, con hash de contraseñas mediante **Argon2**, activación de cuenta por código de 6 dígitos vía **MailKit (SMTP)** y emisión de tokens **JWT**.

---

## Para qué sirve esta API

`AuthApi` centraliza el ciclo de acceso de usuarios para aplicaciones web o móviles:

* **Registro de usuarios (`POST /api/auth/register`):** Normaliza el correo, valida duplicados, asigna el rol por defecto (`USER`), hashea la contraseña con **Argon2**, crea el usuario deshabilitado (`Enabled = false`), genera un código de activación de 6 dígitos con expiración y envía un correo con el código y el enlace hacia la pantalla de activación del frontend.
* **Activación de cuenta (`POST /api/auth/activate-account`):** Valida que el código de 6 dígitos exista, no haya sido utilizado y no esté expirado; si todo es válido, habilita la cuenta (`Enabled = true`) y marca la fecha de validación.
* **Inicio de sesión (`POST /api/auth/login`):** Verifica credenciales contra **Argon2**, comprueba que la cuenta esté activa y no bloqueada, y devuelve un **JWT** junto con los datos básicos del usuario.

---

## Stack tecnológico

* **Framework:** ASP.NET Core Web API
* **ORM / Base de datos:** Entity Framework Core + PostgreSQL
* **Seguridad / Auth:** Argon2 + JWT Bearer (`System.IdentityModel.Tokens.Jwt` / `Microsoft.IdentityModel.Tokens`)
* **Correo:** MailKit (SMTP)

---

## Qué configurar y qué mover (`appsettings.json`)

Antes de ejecutar el proyecto, revisa y ajusta las secciones de configuración según tu entorno (desarrollo local con Docker/MailDev o producción):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=auth_db;Username=postgres;Password=TU_PASSWORD"
  },
  "MailSettings": {
    "Host": "localhost",
    "Port": 1025,
    "SenderName": "AuthApi",
    "SenderEmail": "no-reply@authapi.local",
    "Username": "",
    "Password": "",
    "EnableSsl": false
  },
  "Mailing": {
    "ActivationUrl": "http://localhost:4200/activate-account"
  },
  "Jwt": {
    "SecretKey": "CAMBIA_ESTA_CLAVE_POR_UNA_LARGA_Y_SECRETA_MIN_32_CHARS",
    "Issuer": "AuthApi",
    "Audience": "AuthApiClient",
    "ExpirationMinutes": 60
  }
}
```

### Qué conviene mover o cambiar según el entorno

* **`ConnectionStrings:DefaultConnection`:** Cambia host, puerto, nombre de base de datos y credenciales según tu instancia de PostgreSQL.
* **`MailSettings`:** En local puedes usar **MailDev** o **Mailtrap**; en producción apunta a tu proveedor SMTP real, habilita SSL/TLS y guarda credenciales en variables de entorno o *User Secrets* (no dejes secretos reales en el repositorio).
* **`Mailing:ActivationUrl`:** Apunta a la ruta de tu frontend donde el usuario ingresa el código de 6 dígitos (por ejemplo `http://localhost:4200/activate-account` en desarrollo o tu dominio real en producción).
* **`Jwt:SecretKey` y `Jwt:ExpirationMinutes`:** Usa una clave secreta robusta en producción y ajusta la duración del token según el nivel de seguridad que requieras.

---

## Cómo usar la API

### 1. Preparar base de datos y servicios
1. Levanta **PostgreSQL** (y tu servidor de correo de pruebas como **MailDev**, si aplica).
2. Aplica las migraciones de Entity Framework Core para crear las tablas de roles, usuarios y tokens:
   ```bash
   dotnet ef database update
   ```
3. Inicia la API:
   ```bash
   dotnet run
   ```

### 2. Flujo de uso (Endpoints)

> Revisa la ruta base de tu controlador (`[Route("api/[controller]")]` -> `/api/auth` si el controlador se llama `AuthController`).

#### A) Registrar usuario
* **Endpoint:** `POST /api/auth/register`
* **Body:**
  ```json
  {
    "firstName": "Cristian",
    "lastName": "Avendano",
    "dateOfBirth": "2006-01-10",
    "email": "usuario@ejemplo.com",
    "password": "PasswordSeguro123!"
  }
  ```
* **Respuestas:**
  * `201 Created`: Usuario creado y correo de activación enviado.
  * `400 Bad Request`: Datos inválidos, correo ya registrado o rol por defecto faltante.

#### B) Activar cuenta
* **Endpoint:** `POST /api/auth/activate-account`
* **Body:**
  ```json
  {
    "token": "123456"
  }
  ```
* **Respuestas:**
  * `200 OK`: Cuenta activada.
  * `400 Bad Request`: Código inválido, ya usado o expirado.

#### C) Iniciar sesión
* **Endpoint:** `POST /api/auth/login`
* **Body:**
  ```json
  {
    "email": "usuario@ejemplo.com",
    "password": "PasswordSeguro123!"
  }
  ```
* **Respuestas:**
  * `200 OK`: Devuelve el token JWT y datos del usuario (`token`, `email`, `fullName`, `role`).
  * `400 Bad Request`: Cuenta aún no activada o bloqueada.
  * `401 Unauthorized`: Correo o contraseña incorrectos.

---

## Notas de desarrollo

* Las contraseñas no se almacenan en texto plano; se verifican mediante **Argon2**.
* Para endpoints protegidos en el futuro, envía el JWT en el header `Authorization: Bearer <tu_token>`.
