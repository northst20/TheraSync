# TheraSync

A clinical workflow API built with ASP.NET Core, Entity Framework Core and PostgreSQL. It manages patients, providers, appointments, billing and SOAP clinical notes. An Angular client lives in a separate repository: https://github.com/northst20/therasync-web.

> **Status: demo project, not production-ready.** The API currently has **no authentication or authorization**. Do not use it with real patient data or expose it beyond localhost.

## Features

- **Patients**: create and list. A patient is unique by first name + last name + date of birth (the API check ignores case and surrounding spaces; a unique database index blocks exact duplicates). Future birth dates are rejected.
- **Providers**: create and list.
- **Appointments**: create, list, complete and cancel. Overlapping appointments for the same provider are rejected.
- **Billing**: generate an invoice for a completed appointment. One invoice per appointment is enforced by a unique database index. Update an invoice's payment status.
- **Clinical Notes**: one SOAP note (Subjective, Objective, Assessment, Plan) per appointment, allowed only on completed appointments. Notes can be edited.

## Tech stack

- ASP.NET Core Web API (.NET 10)
- Entity Framework Core with Npgsql (PostgreSQL)
- Swagger / OpenAPI (Development Only)

### Setup

1. Create the database:
   ```sql
   CREATE DATABASE clinical_workflow_db;
   ```
2. Store the connection string in user secrets (`appsettings.json` contains only a placeholder, so no password is committed):
   ```powershell
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=clinical_workflow_db;Username=postgres;Password=YOUR_PASSWORD"
   ```
3. Apply the migrations:
   ```powershell
   dotnet ef database update
   ```
4. Run the API:
   ```powershell
   dotnet run --launch-profile https
   ```
5. Open Swagger at `https://localhost:7045/swagger`.

CORS allows the Angular dev server at `http://localhost:4200`.

## API overview

| Area | Endpoints |
| --- | --- |
| Patients | `POST /api/patients`, `GET /api/patients`, `GET /api/patients/{id}` |
| Providers | `POST /api/providers`, `GET /api/providers` |
| Appointments | `POST /api/appointments`, `GET /api/appointments`, `GET /api/appointments/{id}`, `PUT /api/appointments/{id}/complete`, `PUT /api/appointments/{id}/cancel` |
| Billing | `POST /api/billing/generate/{appointmentId}`, `GET /api/billing`, `GET /api/billing/{invoiceId}`, `GET /api/billing/by-appointment/{appointmentId}`, `PUT /api/billing/{invoiceId}/payment-status` (body: `{ "status": "Paid" }`) |
| Clinical notes | `POST /api/clinicalnotes/{appointmentId}/notes`, `GET /api/clinicalnotes`, `GET /api/clinicalnotes/{noteId}`, `GET /api/clinicalnotes/appointment/{appointmentId}`, `PUT /api/clinicalnotes/{noteId}` |

## Known limitations

- No authentication or authorization (planned).
- Invoice amount and billing code are hardcoded in `BillingService`.
- No automated tests.
