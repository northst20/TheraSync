# TheraSync

A clinical workflow API built with ASP.NET Core, Entity FRamework Core and PostgreSQL. It manages patients, providers, appointments, billing and SOAP clinical notes. An Angular client lives in a separate repository: https://github.com/northst20/therasync-web.

> **Status: demo project, not production-ready.** The API currently has **no authentication or authorization**. Do not use it with real patient data or expost it beyond localhost.

## Features

- **Patients**: create and list. A patient is unique by first name + last name + date of birth (case-insensitive, enforced in code and by a unique databse index). Future birth dates are rejected.
- **Providers**: create and list.
- **Appointments"": create, list, complete and cancel. One invoice per appointment is enforced b a unique database index. Update an invoice'spayment status. 