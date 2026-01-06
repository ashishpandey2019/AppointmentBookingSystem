
## Overview

This service enables administrators to manage doctors and appointment slots, allows doctors to view and manage their schedules, and lets users book and track appointments. The API follows REST best practices, uses EF Core with SQL Server, and includes secure authentication and centralized error handling.

Key features

 JWT authentication with role-based access control (Admin, Doctor, User)
 Clean architecture (Controllers → Services → Repositories)
 EF Core with SQL Server
 Global exception handling and structured logging
 Swagger/OpenAPI for discovery and testing
 Secure password hashing (BCrypt)

---

## Quick Start

### Prerequisites

 .NET SDK 8.x
 SQL Server 2019 or later
 Visual Studio 2022 / VS Code

### Setup

1. Configure the database and JWT settings** in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=AppointmentBookingSystem;Trusted_Connection=true;TrustServerCertificate=true;Encrypt=false;"
  },
  "Jwt": {
    "Key": "9fd3197709eb134d46751d1117502803",
    "Issuer": "AppointmentBookingSystem",
    "Audience": "AppointmentBookingSystemUsers",
    "ExpirationMinutes": 60
  }
}
```

2. Restore packages and apply migrations:

```bash
dotnet restore
dotnet ef database update
```

3. **Run the application**:

```bash
dotnet run
```

The API will be available at:

Base URL: `https://localhost:7000`
Swagger UI: `https://localhost:7000/swagger`

---

## Seeded Test Users (Development Only)

On first run, the application seeds sample users and data for local testing.

 Admin

  Email: `admin@hospital.com`
  Password: `Admin123!`
  Role: Admin

 Doctor: Dr. Smith

  Email: `dr.smith@hospital.com`
  Password: `Doctor123!`
  Role: Doctor

 Doctor: Dr. Patel

  Email: `dr.patel@hospital.com`
  Password: `Doctor123!`
  Role: Doctor

 Doctor: Dr. Williams

  Email: `dr.williams@hospital.com`
  Password: `Doctor123!`
  Role: Doctor

 User (Patient)

  Email: `patient@example.com`
  Password: `Patient123!`
  Role: User

Sample appointment slots are generated automatically for the next **7 business days** (weekends excluded).

---

## Architecture

The solution follows a layered, maintainable structure:

* Controllers – HTTP endpoints and request validation
* Services – Business logic and workflows (async/await throughout)
* Repositories – Data access using a generic repository pattern
* Entities – EF Core domain models
* DTOs – Request/response contracts
* Middleware – Global exception handling and cross-cutting concerns
* Data – EF Core `DbContext` and configurations

---

## API Endpoints

### Authentication

| Method | Endpoint             | Authorization | Description                      |
| ------ | -------------------- | ------------- | -------------------------------- |
| POST   | `/api/auth/login`    | Public        | Authenticate user and return JWT |
| POST   | `/api/auth/register` | Public        | Register a new user              |

### Doctors

> Admin users can create, update, and delete doctors.

| Method | Endpoint                         | Authorization | Role   |
| ------ | -------------------------------- | ------------- | ------ |
| GET    | `/api/doctors`                   | JWT           | Any    |
| GET    | `/api/doctors/{id}`              | JWT           | Any    |
| POST   | `/api/doctors`                   | JWT           | Admin  |
| PUT    | `/api/doctors/{id}`              | JWT           | Admin  |
| DELETE | `/api/doctors/{id}`              | JWT           | Admin  |
| GET    | `/api/doctors/{id}/schedule`     | JWT           | Doctor |
| GET    | `/api/doctors/{id}/appointments` | JWT           | Doctor |

### Appointments

| Method | Endpoint                                        | Authorization | Role          |
| ------ | ----------------------------------------------- | ------------- | ------------- |
| GET    | `/api/appointments/my-appointments`             | JWT           | User, Doctor  |
| GET    | `/api/appointments/{id}`                        | JWT           | Authenticated |
| POST   | `/api/appointments/book`                        | JWT           | User          |
| PUT    | `/api/appointments/{id}/status`                 | JWT           | Admin, Doctor |
| DELETE | `/api/appointments/{id}`                        | JWT           | Authenticated |
| POST   | `/api/appointments/slots`                       | JWT           | Admin         |
| GET    | `/api/appointments/doctor/{id}/available-slots` | Public        | Any           |
| DELETE | `/api/appointments/slots/{id}`                  | JWT           | Admin         |

---

## Roles & Permissions

Admin

  Manage doctors
  Create and delete appointment slots
  Update appointment status

Doctor

  View personal schedule
  View assigned appointments
  Update appointment status

User

  Book appointments
  View and cancel own appointments

---

## Database Schema

Users

  `id`, `email`, `passwordHash`, `fullName`, `phoneNumber`, `role`, `createdAt`, `updatedAt`, `isActive`

Doctors

   `id`, `userId`, `specialization`, `licenseNumber`, `bio`, `createdAt`, `updatedAt`, `isActive`

AppointmentSlots

   `id`, `doctorId`, `startTime`, `endTime`, `status`, `createdAt`, `updatedAt`

Appointments

  `id`, `userId`, `doctorId`, `appointmentSlotId`, `notes`, `status`, `createdAt`, `updatedAt`

---

## Example Requests

### Login

```bash
curl -X POST https://localhost:7000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@hospital.com","password":"Admin123!"}'
```

### Create Doctor (Admin)

```bash
curl -X POST https://localhost:7000/api/doctors \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "email":"dr.smith@hospital.com",
    "password":"Password123!",
    "fullName":"Dr. Smith",
    "phoneNumber":"9876543210",
    "specialization":"Cardiology",
    "licenseNumber":"MD123456",
    "bio":"Experienced cardiologist"
  }'
```

---

## Error Handling

All unhandled exceptions are processed by a global middleware and returned in a consistent format:

```json
{
  "message": "An error occurred while processing your request",
  "details": "Specific error message"
}
```

Common HTTP status codes:
`200 OK`, `201 Created`, `204 No Content`, `400 Bad Request`, `401 Unauthorized`, `404 Not Found`, `500 Internal Server Error`

---

## Logging

Structured logging is implemented using **Serilog**. Log levels can be controlled via configuration:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

---

## Development & Migrations

```bash
dotnet ef migrations add MigrationName
dotnet ef database update
dotnet ef migrations list
dotnet ef migrations remove
```

