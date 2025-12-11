# Fiera Management API

Sistema di gestione per padiglioni, settori e stand fieristici con autenticazione JWT, background jobs e face detection.

## Funzionalità

-  Autenticazione JWT (Login/Registrazione/Recupero Password)
-  Gestione ruoli Admin e Supervisor con ASP.NET Core Identity
-  CRUD completo per Padiglioni, Settori, Categorie Merceologiche e Stand
-  Background jobs per operazioni di delete (Hangfire)
-  Face Detection con OpenCV/Emgu.CV
-  Documentazione API con Swagger
-  Paginazione e filtri 

---

##  Tecnologie Utilizzate

- **Framework**: .NET 8.0
- **ORM**: Entity Framework Core 8.0
- **Database**: PostgreSQL 16
- **Background Jobs**: Hangfire
- **Face Detection**: Emgu.CV (OpenCV wrapper)
- **Documentazione**: Swagger/OpenAPI
- **Logging**: Serilog

---

## Prerequisiti

Prima di iniziare, assicurati di avere installato:

1. **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)

2. **PostgreSQL 16** - [Download](https://www.postgresql.org/download/)

---

##  Installazione

### 1. Clone del Repository
```bash
git clone <repository-url>
cd FieraSolution
```

### 2. Configurazione Database PostgreSQL
```sql
-- Connettiti a PostgreSQL come superuser
psql -U postgres

-- Crea database
CREATE DATABASE fieradb;

-- Crea utente
CREATE USER fiera_user WITH PASSWORD 'FieraPass123!';

-- Assegna permessi
GRANT ALL PRIVILEGES ON DATABASE "fieradb" TO fiera_user;
ALTER DATABASE "fieradb" OWNER TO fiera_user;

```
### 3. Configurazione Connection String

Modifica il file `src/Fiera.API/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=fieradb;Username=fiera_user;Password=FieraPass123!"
  },
  "JwtSettings": {
    "SecretKey": "GENERA_UNA_CHIAVE_SICURA_QUI",
    "Issuer": "FieraAPI",
    "Audience": "FieraClient",
    "ExpirationMinutes": 60
  }
}
```

> **IMPORTANTE**: Genera una chiave JWT sicura con:
> ```bash
> # PowerShell
> -join ((48..57) + (65..90) + (97..122) | Get-Random -Count 64 | % {[char]$_})
> ```

### 4. Ripristino Pacchetti NuGet
```bash
cd src/Fiera.API
dotnet restore
```

### 5. Applicazione Migrations
```bash
# Dalla cartella src/Fiera.API
dotnet ef database update --project ../Fiera.Infrastructure

```

## Avvio Applicazione

### Modalità Development
```bash
cd src/Fiera.API
dotnet run
```

L'applicazione sarà disponibile su:
- **Swagger UI**: https://localhost:7007/swagger
- **Hangfire Dashboard**: https://localhost:7007/hangfire
---

##  Testing

### 1. Test con Swagger UI

1. Naviga su https://localhost:7007/swagger
2. Testa gli endpoint:

#### a) Registrazione Admin
```http
POST /api/Auth/register
{
  "email": "admin@fiera.com",
  "password": "Admin123!",
  "firstName": "Mario",
  "lastName": "Rossi",
  "role": "Admin"
}
```

#### b) Login
```http
POST /api/Auth/login
{
  "email": "admin@fiera.com",
  "password": "Admin123!"
}
```

**Copia il token dalla risposta**

#### c) Autorizzazione in Swagger
1. Clicca il pulsante **"Authorize"**  in alto a destra
2. Incolla token
3. Clicca **"Authorize"**

#### d) Test CRUD 

#### e) Test Face Detection

## Monitoraggio Background Jobs

Accedi alla dashboard Hangfire:
- **URL**: https://localhost:7007/hangfire

Dalla dashboard puoi:
- Vedere job in esecuzione
- Visualizzare job completati/falliti
- Fare retry manuale di job falliti
- Vedere statistiche in tempo reale

---

## Troubleshooting
### Errore: "Face detection cascade file not found"

**Soluzione**:
```bash
# Verifica che il file esista
ls wwwroot/Data/haarcascade_frontalface_default.xml

# Se mancante, scaricalo da:
# https://github.com/opencv/opencv/tree/master/data/haarcascades
```

## Ruoli e Permessi

| Ruolo | Permissions |
|-------|-------------|
| **Admin** | CRUD completo su tutte le entità |
| **Supervisor** | CRUD completo (escluso Delete) |

---

##  Note di Sviluppo

### Soft Delete

Tutte le entità implementano soft delete:
- `IsDeleted`: flag booleano
- `DeletedAt`: timestamp eliminazione
- `DeletedBy`: user ID che ha eliminato

### Background Jobs

Le operazioni di delete sono asincrone:
1. Client riceve `202 Accepted` con Job ID
2. Job viene eseguito in background
3. Client può monitorare lo stato via Hangfire dashboard

### Face Detection

OpenCV rileva volti usando Haar Cascade:
- File: `haarcascade_frontalface_default.xml`
- Formati supportati: JPG, PNG, BMP
- Max size: 10MB
---
