# AuthApi

A RESTful authentication and access management API built with **ASP.NET Core**, **Entity Framework Core**, and **PostgreSQL**, featuring **Argon2** password hashing, 6-digit account activation codes sent via **MailKit (SMTP)**, and **JWT** token issuance.

---

## What This API Is For

`AuthApi` centralizes the user access lifecycle for web or mobile applications:

* **User Registration (`POST /api/auth/register`):** Normalizes the email address, checks for duplicates, assigns the default role (`USER`), hashes the password with **Argon2**, creates the user in a disabled state (`Enabled = false`), generates a 6-digit activation code with an expiration window, and sends an email containing both the code and a direct link to the frontend activation screen.
* **Account Activation (`POST /api/auth/activate-account`):** Validates that the 6-digit code exists, has not been used yet, and has not expired; if valid, enables the account (`Enabled = true`) and records the validation timestamp.
* **User Login (`POST /api/auth/login`):** Verifies credentials using **Argon2**, checks that the account is enabled and not locked, and returns a **JWT** along with basic user details.

---

## Tech Stack

* **Framework:** ASP.NET Core Web API
* **ORM / Database:** Entity Framework Core + PostgreSQL
* **Security / Auth:** Argon2 + JWT Bearer (`System.IdentityModel.Tokens.Jwt` / `Microsoft.IdentityModel.Tokens`)
* **Email:** MailKit (SMTP)

---

## Configuration & What to Change (`appsettings.json`)

Before running the project, review and adjust the configuration sections according to your environment (local development with Docker/MailDev or production):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=auth_db;Username=postgres;Password=YOUR_PASSWORD"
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
    "SecretKey": "CHANGE_THIS_KEY_TO_A_LONG_SECRET_AT_LEAST_32_CHARS",
    "Issuer": "AuthApi",
    "Audience": "AuthApiClient",
    "ExpirationMinutes": 60
  }
}
```

### What to Update Per Environment

* **`ConnectionStrings:DefaultConnection`:** Update host, port, database name, and credentials to match your PostgreSQL instance.
* **`MailSettings`:** Locally, you can use **MailDev** or **Mailtrap**; in production, point this to your real SMTP provider, enable SSL/TLS, and store credentials in environment variables or *User Secrets* (never commit real secrets to the repository).
* **`Mailing:ActivationUrl`:** Point this to the frontend route where the user enters their 6-digit code (e.g., `http://localhost:4200/activate-account` in development or your live domain in production).
* **`Jwt:SecretKey` & `Jwt:ExpirationMinutes`:** Use a strong, secret signing key in production and adjust token expiration time according to your security requirements.

---

## How to Use the API

### 1. Prepare the Database & Services
1. Start **PostgreSQL** (and your local test SMTP server such as **MailDev**, if applicable).
2. Apply Entity Framework Core migrations to create the roles, users, and tokens tables:
   ```bash
   dotnet ef database update
   ```
3. Run the API:
   ```bash
   dotnet run
   ```

### 2. Endpoint Flow

> Check your controller's base route (`[Route("api/[controller]")]` -> `/api/auth` if the controller is named `AuthController`).

#### A) Register a User
* **Endpoint:** `POST /api/auth/register`
* **Body:**
  ```json
  {
    "firstName": "Cristian",
    "lastName": "Avendano",
    "dateOfBirth": "2006-01-10",
    "email": "user@example.com",
    "password": "SecurePassword123!"
  }
  ```
* **Responses:**
  * `201 Created`: User created and activation email sent.
  * `400 Bad Request`: Invalid input data, email already registered, or missing default role.

#### B) Activate Account
* **Endpoint:** `POST /api/auth/activate-account`
* **Body:**
  ```json
  {
    "token": "123456"
  }
  ```
* **Responses:**
  * `200 OK`: Account activated successfully.
  * `400 Bad Request`: Invalid, already used, or expired code.

#### C) Login
* **Endpoint:** `POST /api/auth/login`
* **Body:**
  ```json
  {
    "email": "user@example.com",
    "password": "SecurePassword123!"
  }
  ```
* **Responses:**
  * `200 OK`: Returns the JWT and user details (`token`, `email`, `fullName`, `role`).
  * `400 Bad Request`: Account not yet activated or locked.
  * `401 Unauthorized`: Incorrect email or password.

---

## Development Notes

* Passwords are never stored in plain text; they are verified using **Argon2**.
* For protected endpoints, send the JWT in the request header as `Authorization: Bearer <your_token>`.
