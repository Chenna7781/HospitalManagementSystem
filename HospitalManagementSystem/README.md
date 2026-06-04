# Hospital Appointment & Patient Management System

A backend REST API for managing hospital patients, doctors, and appointments — built with **ASP.NET Core Web API**, **ADO.NET**, and **Microsoft SQL Server**. All database operations are routed through stored procedures with zero inline SQL in application code.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Language | C# (.NET) |
| API Framework | ASP.NET Core Web API |
| Data Access | ADO.NET |
| Database | Microsoft SQL Server |
| API Docs | Swagger / OpenAPI |
| Testing | Postman |

---

## Project Structure

```
HospitalManagementSystem/
├── Controllers/       # HTTP routing, status codes, request/response (3 controllers)
├── Services/          # Business rules, domain validation, orchestration logic
├── Repositories/      # ADO.NET data access — all calls via stored procedures
├── Models/            # Domain entities: Patient, Doctor, Appointment, BaseEntity
├── DTOs/              # AddAppointmentDto, AddDoctorDto, CreatePatientDto, UpdateDoctorDto, UpdatePatientDto
├── Mappers/           # Bidirectional Model ↔ DTO conversion methods
├── Validations/       # Input sanitation and constraint checks before DB calls
├── Middlewares/       # Global request logging + unhandled exception handling
└── Helpers/           # DataTableExtension.cs — DataTable to typed list serialization
```

---

## Database Schema

Three tables with foreign key constraints, identity PKs, and unique constraints.

### Patients *(identity starts at 100)*

| Column | Type | Constraint |
|---|---|---|
| PatientCode | int | PK identity(100,1) |
| FullName | varchar(100) | |
| DOB | date | |
| Gender | varchar(100) | |
| Phone | char(10) | UNIQUE NOT NULL |
| Email | varchar(100) | UNIQUE |
| IsActive | bit | DEFAULT 1 |

### Doctors *(identity starts at 1000)*

| Column | Type | Constraint |
|---|---|---|
| DoctorCode | int | PK identity(1000,1) |
| FullName | varchar(100) | |
| Specialization | varchar(100) | NOT NULL |
| Phone | char(10) | UNIQUE NOT NULL |
| ConsultationFee | decimal(30,4) | NOT NULL |
| IsAvailable | varchar(40) | NOT NULL |

### Appointments *(identity starts at 10000)*

| Column | Type | Constraint |
|---|---|---|
| AppointmentId | int | PK identity(10000,1) |
| PatientCode | int | FK → Patients |
| DoctorCode | int | FK → Doctors |
| AppointmentDate | datetime | |
| Status | varchar(100) | |
| CancelledAt | datetime | nullable |

---

## API Endpoints

17 endpoints across 3 controllers.

### Appointments

| Method | Route | Description |
|---|---|---|
| POST | `/api/Appointments` | Book appointment |
| GET | `/api/Appointments` | Get all appointments |
| PUT | `/api/Appointments/cancel/{appointmentId}` | Cancel booking |
| GET | `/api/Appointments/doctor/{doctorCode}` | Appointments by doctor |
| GET | `/api/Appointments/ConsolidatedView` | Consolidated view |
| GET | `/api/Appointments/MoreThan2Appointments` | Doctors with > 2 appointments |
| GET | `/api/Appointments/totalrevenue` | Revenue by specialization |
| GET | `/api/Appointments/upcoming` | Appointments in next 7 days |
| GET | `/api/Appointments/duplicates` | Duplicate bookings |

### Doctors

| Method | Route | Description |
|---|---|---|
| POST | `/api/Doctors` | Add doctor |
| GET | `/api/Doctors` | Get all doctors |
| PUT | `/api/Doctors/{doctorCode}` | Update availability |
| GET | `/api/Doctors/specialization/{spec}` | Filter by specialization |

### Patient

| Method | Route | Description |
|---|---|---|
| GET | `/api/Patient` | Get all patients |
| POST | `/api/Patient` | Add patient |
| PUT | `/api/Patient` | Update patient |
| DELETE | `/api/Patient/{id}` | Soft-delete patient (IsActive = 0) |

---

## DTO Schemas

All request payloads are validated before reaching the repository layer.

**AddAppointmentDto** — `patientCode` (int), `doctorCode` (int), `appointmentDate` (datetime)

**AddDoctorDto** — `fullName`, `specialization`, `phone`, `consultationFee` (decimal), `isAvailable`

**CreatePatientDto** — `fullName`*, `dob`, `gender`*, `phone`, `email`*

**UpdateDoctorDto** — `isAvailable`*

**UpdatePatientDto** — `fullName`*, `gender`*, `phone`, `email`*

---

## Stored Procedures (18 Total)

All DB operations are routed through stored procedures — no inline SQL anywhere in application code.

**Patient** — `sp_AddPatient`, `sp_UpdatePatient`, `sp_GetAllPatients`, `sp_DeactivatePatient`

**Doctor** — `sp_AddDoctor`, `sp_GetAllDoctors`, `sp_UpdateAvailability`, `sp_GetDocBySpecialization`

**Appointment** — `sp_BookAppointment`, `sp_CancelBooking`, `sp_GetAllAppointments`, `sp_GetAppointmentsSpecificDoc`

**Reporting** — `sp_ConsolidatedView`, `sp_ConsultationRevenue`, `sp_DocMoreAppointments`, `sp_GetUpcomingAppointments`, `sp_GetSameDoctorSameDayAppointments`, `sp_GetDuplicateBookings`

---

## Reporting & Analytics

6 dedicated reporting endpoints backed by complex SQL stored procedures.

| # | Endpoint | Stored Procedure | Description |
|---|---|---|---|
| 1 | GET `/api/Appointments/ConsolidatedView` | `sp_ConsolidatedView` | Full join — patient, doctor, specialization, date, status, fee |
| 2 | GET `/api/Appointments/totalrevenue` | `sp_ConsultationRevenue` | Total revenue per specialization (SUM + GROUP BY) |
| 3 | GET `/api/Appointments/MoreThan2Appointments` | `sp_DocMoreAppointments` | Doctors with > 2 appointments (COUNT + GROUP BY + HAVING) |
| 4 | GET `/api/Appointments/upcoming` | `sp_GetUpcomingAppointments` | Appointments in next 7 days (DATEADD + BETWEEN) |
| 5 | GET `/api/Appointments/doctor/{code}` | `sp_GetSameDoctorSameDayAppointments` | Patients who booked the same doctor on the same day |
| 6 | GET `/api/Appointments/duplicates` | `sp_GetDuplicateBookings` | Duplicate patient–doctor booking detection |

---

## Cross-Cutting Concerns

### Request Logging Middleware
Intercepts every HTTP request globally, logs method, path, and response time with zero changes to individual controllers.

### Exception Handling Middleware
Catches all unhandled exceptions centrally, returns a structured JSON error response, and prevents stack trace leakage to the client.

### Dependency Injection
Services are registered and resolved via the built-in DI container:
- `IPatientService` → `PatientService`
- `IDoctorService` → `DoctorService`
- `IAppointmentService` → `AppointmentService`
- Connection string injected from `appsettings.json`

### Transaction Management
`sp_BookAppointment` is wrapped in `BEGIN TRAN` — rolls back automatically if the doctor is not available, ensuring data consistency on booking failure.

### Helpers
`DataTableExtension.cs` provides a reusable extension method to deserialize ADO.NET `DataTable` results into typed model lists, used across all repository classes.

---

## Getting Started

### Prerequisites
- .NET SDK (6.0 or later)
- Microsoft SQL Server
- Postman (for testing)

### Setup

1. Clone the repository.
2. Update the connection string in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER;Database=HospitalDB;Trusted_Connection=True;"
   }
   ```
3. Run the SQL scripts to create the database, tables, and all 18 stored procedures.
4. Run the project:
   ```bash
   dotnet run
   ```
5. Open Swagger UI at `https://localhost:{port}/swagger` to explore and test all endpoints.

---

## Project Summary

- **17** REST endpoints across 3 controllers
- **18** stored procedures — zero inline SQL
- **5** DTO schemas with validated inputs
- Referential integrity enforced via FK constraints
- Global middleware for request logging and exception handling
- **6** reporting endpoints with complex SQL analytics
- `DataTableExtension.cs` for clean typed serialization
