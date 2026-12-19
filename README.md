# SMILE – Dental Care

A Windows desktop application for a dental clinic, built with C# and Windows Forms on .NET 10. Patients can request appointments and run a symptom-based self-check. Dentists manage appointment requests and patient records from a dashboard. Data is stored locally in SQLite.

## Features

- **Login** with role-based access (Admin, Dentist, Receptionist, Patient). The login locks for 30 seconds after 5 failed attempts. Passwords are hashed with PBKDF2-SHA256 and a random salt.
- **Patient sign-up**: "New patient? Create an account" on the login screen creates a Patient account.
- **Home screen** (Patients) with HOME / TEAM / CONTACT pages and two actions:
  - **Take appointment**: submit an appointment request (name, address, phone, optional email, date, time, reason).
  - **Diagnosis**: answer symptom questions and get a percentage per condition (cavity, gingivitis, abscess, sensitivity), with a shortcut to request an appointment.
- **Staff dashboard** (Dentist, Admin and Receptionist):
  - Weekly schedule and upcoming visits.
  - Appointment requests: approve (with a confirmed date and time), reject, and add staff notes.
  - Patient records: add, edit, delete and search patients.
  - Search box that filters patients and requests.

## Requirements

- Windows 10/11
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (the project targets `net10.0-windows`)
- Visual Studio 2022/2026 with the ".NET desktop development" workload (optional)

## Run

**Visual Studio:** open `smile-dental-care.slnx` and press F5.

**Command line:**

```bash
dotnet run --project SMLE.csproj
```

## Demo accounts

Created automatically on first launch:

| Username    | Password       | Role         | Opens         |
|-------------|----------------|--------------|---------------|
| `admin`     | `admin123`     | Admin        | Staff dashboard |
| `reception` | `reception123` | Receptionist | Staff dashboard |
| `patient`   | `patient123`   | Patient      | Home screen     |
| `dentist`   | `dentist123`   | Dentist      | Staff dashboard |

These are demo credentials only. Change or remove them before any real use.

## Data

The SQLite database is created at `%LocalAppData%\SMILE\smile.db` on first launch. Delete that file to reset all data. Tables: `Users`, `Patients`, `Diagnoses`, `AppointmentRequests`. (Older databases may still contain unused `Dentists` and `Appointments` tables.) Existing databases are migrated automatically on startup.

## Tests

```bash
dotnet test smile-dental-care.slnx
```

The xUnit tests in `tests/SMILE.Tests` cover password hashing, accounts and sign-up, patients, appointment requests and the diagnosis scoring. They use a temporary database, never your real one.

## Project structure

| File | Purpose |
|------|---------|
| `Program.cs` | Entry point: initialises the database, shows login, opens the screen for the user's role |
| `DATABASE.cs` | SQLite schema, migrations and data access (`SmileDb`), password hashing (`Securite`), current session |
| `loginpage.cs` | Login form |
| `RegisterForm.cs` | Patient account sign-up |
| `Diagnostic.cs` | Diagnosis scoring logic (no UI, unit-tested) |
| `Assets/background.jpg` | Home screen background, embedded in the assembly |
| `Form1.cs` | Home screen with HOME / TEAM / CONTACT pages |
| `appointment.cs` | Appointment request form |
| `diagnosis class.cs` | Symptom-based diagnosis form |
| `DentistDashboardForm.cs` | Dentist dashboard |
| `PatientRecordsForm.cs` | Request management, patient directory and editors |
| `RoundedButton.cs`, `FondImage.cs` | UI helpers and embedded background image |

## Notes

- Code identifiers and comments are in French; the UI text is in English.
- The team and contact details on the TEAM and CONTACT pages are placeholders. Edit `ConstruireEquipe` and `ConstruireContact` in `Form1.cs`.
- The diagnosis feature is a simple self-check and does not replace a professional examination.
- Diagnosis results are not saved to the database.
- Demo accounts are created automatically and shown on the login screen. Remove them before real use.
