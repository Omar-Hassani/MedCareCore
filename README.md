<div align="center">

<img src="docs/screenshots/landing.png" alt="MedCare Core" width="100%" />

# 🩺 MedCare Core

### Clinic & Medical Records Management System

A modern, bilingual (English / العربية) web application for running a medical clinic:
patients, doctors, appointments, consultations, digital prescriptions and lab attachments, all in one secure workspace.

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-5C2D91?logo=dotnet&logoColor=white)](https://learn.microsoft.com/aspnet/core/mvc/)
[![C#](https://img.shields.io/badge/C%23-13-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![EF Core](https://img.shields.io/badge/EF%20Core-9.0-6DB33F)](https://learn.microsoft.com/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?logo=bootstrap&logoColor=white)](https://getbootstrap.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-0f766e.svg)](LICENSE.txt)

[Features](#-features) · [Screenshots](#-screenshots) · [Tech Stack](#-tech-stack) · [Getting Started](#-getting-started) · [Roles](#-roles--permissions) · [Localization](#-localization-english--arabic)

</div>

---

## 📖 Overview

**MedCare Core** digitizes the daily workflow of a clinic. Receptionists register patients and book appointments, doctors write consultations and printable prescriptions, and administrators manage staff and the medical team, each with exactly the access their role requires.

> 🇸🇦 **بالعربية:** نظام متكامل لإدارة العيادات الطبية: ملفات المرضى، الأطباء، المواعيد، المعاينات، الوصفات الطبية الرقمية ومرفقات التحاليل والأشعة. يدعم اللغتين العربية والإنجليزية مع واجهة كاملة من اليمين لليسار.

<div align="center">
  <img src="docs/screenshots/dashboard.png" alt="Dashboard" width="100%" />
  <sub><b>Dashboard</b>: today's schedule, upcoming bookings, status breakdown, notifications and quick actions</sub>
</div>

---

## ✨ Features

| | Feature | Description |
|---|---|---|
| 📊 | **Smart dashboard** | Live KPIs, today's schedule, upcoming appointments, status breakdown and patient notifications. |
| 👥 | **Patient registry** | Complete patient files: demographics, contact details, medical history, allergies and age. |
| 🩺 | **Doctors directory** | Specializations, consultation fees and availability (active / on leave). |
| 📅 | **Appointment scheduling** | Book and reschedule with **automatic conflict detection**: a doctor can't be double-booked. |
| 📝 | **Consultation sheets** | Diagnosis, prescription and follow-up notes. Saving a consultation marks the appointment *Completed* automatically. |
| 🖨️ | **Printable prescriptions** | A4-ready digital prescription, printable or saved as PDF in one click. |
| 📎 | **Lab & X-ray attachments** | Secure upload of PDF / JPG / PNG files with drag & drop, stored under unique names. |
| 🔔 | **Patient notifications** | An email notification is logged for the patient when their consultation is completed. |
| 🔐 | **Role-based access** | ASP.NET Core Identity with **Admin**, **Doctor** and **Receptionist** roles. |
| 🌐 | **Bilingual UI** | One-click switch between **English** and **Arabic** with a full **RTL** layout. |
| 📱 | **Responsive design** | Works on desktop, tablet and mobile. |
| 🔎 | **Instant search & filters** | Live table search and status / gender filters on every list. |

---

## 🖼️ Screenshots

<table>
  <tr>
    <td width="50%"><img src="docs/screenshots/login.png" alt="Login" /><p align="center"><b>Staff login</b></p></td>
    <td width="50%"><img src="docs/screenshots/appointments.png" alt="Appointments" /><p align="center"><b>Appointments</b>: search, filter and status overview</p></td>
  </tr>
  <tr>
    <td><img src="docs/screenshots/book-appointment.png" alt="Book appointment" /><p align="center"><b>Book an appointment</b> with conflict protection</p></td>
    <td><img src="docs/screenshots/patients.png" alt="Patients" /><p align="center"><b>Patient registry</b></p></td>
  </tr>
  <tr>
    <td><img src="docs/screenshots/doctors.png" alt="Doctors" /><p align="center"><b>Doctors directory</b></p></td>
    <td><img src="docs/screenshots/medical-records.png" alt="Medical records" /><p align="center"><b>Medical records</b></p></td>
  </tr>
  <tr>
    <td><img src="docs/screenshots/record-details.png" alt="Consultation details" /><p align="center"><b>Consultation details</b></p></td>
    <td><img src="docs/screenshots/prescription.png" alt="Printable prescription" /><p align="center"><b>Printable A4 prescription</b></p></td>
  </tr>
  <tr>
    <td><img src="docs/screenshots/register-staff.png" alt="Register staff" /><p align="center"><b>Register staff</b> (admin only)</p></td>
    <td><img src="docs/screenshots/landing.png" alt="Landing page" /><p align="center"><b>Public landing page</b></p></td>
  </tr>
</table>

### 🌐 Arabic interface (RTL)

<table>
  <tr>
    <td width="50%"><img src="docs/screenshots/ar-dashboard.png" alt="Arabic dashboard" /><p align="center"><b>لوحة التحكم</b></p></td>
    <td width="50%"><img src="docs/screenshots/ar-appointments.png" alt="Arabic appointments" /><p align="center"><b>المواعيد</b></p></td>
  </tr>
  <tr>
    <td colspan="2"><img src="docs/screenshots/ar-login.png" alt="Arabic login" /><p align="center"><b>تسجيل الدخول</b></p></td>
  </tr>
</table>

### 📱 Mobile

<p align="center">
  <img src="docs/screenshots/mobile-dashboard.png" alt="Mobile dashboard" width="300" />
  &nbsp;&nbsp;&nbsp;
  <img src="docs/screenshots/mobile-menu-ar.png" alt="Mobile menu in Arabic" width="300" />
</p>

> All screenshots use fictional demo data.

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| **Framework** | ASP.NET Core 9 MVC (C#) |
| **Data access** | Entity Framework Core 9 (Code-First + Migrations) |
| **Database** | Microsoft SQL Server |
| **Authentication** | ASP.NET Core Identity with roles |
| **UI** | Razor Views, Bootstrap 5.3 (LTR & RTL builds), Bootstrap Icons, Inter & Cairo fonts |
| **Validation** | Data Annotations + jQuery Validation (unobtrusive), localized messages |
| **Localization** | ASP.NET Core Request Localization + a lightweight JSON string localizer |

### Architecture & patterns

- **Repository + Unit of Work**: generic and specialized repositories behind `IUnitOfWork`, keeping data access out of controllers.
- **MVC with shared partials**: one form partial per entity reused by *Create* and *Edit* views.
- **Role-based authorization**: `[Authorize(Roles = "...")]` on controllers, plus role-aware navigation.
- **Notification service**: `INotificationService` logs patient notifications (ready to plug in a real SMTP sender).
- **Automatic database setup**: pending migrations are applied and the default roles and admin account are seeded on startup.

---

## 🚀 Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (Express, Developer or LocalDB)
- Visual Studio 2022 (17.12+) or VS Code

### 1. Clone the repository

```bash
git clone https://github.com/Omar-Hassani/MedCareCore.git
cd MedCareCore
```

### 2. Configure the database connection

Copy the example settings file and set your SQL Server connection string:

```bash
cd MedCareCore
cp appsettings.example.json appsettings.json      # Windows: copy appsettings.example.json appsettings.json
```

```json
{
  "ConnectionStrings": {
    "MyConnection": "Server=YOUR_SERVER\\YOUR_INSTANCE;Database=MedCareDB;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

> `appsettings.json` is git-ignored so your credentials never end up in the repository.

### 3. Run the application

```bash
dotnet run --launch-profile http
```

Or press **F5** in Visual Studio. On first launch the app **creates the database automatically**, applies all migrations and seeds the default roles and admin account.

Open **http://localhost:5078**.

### 4. Sign in

| Role | Email | Password |
|---|---|---|
| Administrator | `admin@medcare.com` | `Admin123*` |

> ⚠️ Change the default admin password (seeded in `Data/DbInitializer.cs`) before using the system with real data.

After signing in as admin, create doctor and receptionist accounts from **Account menu → Register staff**.

---

## 🔐 Roles & Permissions

| Module | Admin | Receptionist | Doctor |
|---|:---:|:---:|:---:|
| Dashboard | ✅ | ✅ | ✅ |
| Doctors management | ✅ | ❌ | ❌ |
| Patients management | ✅ | ✅ | ❌ |
| Appointments | ✅ | ✅ | ❌ |
| Medical records & prescriptions | ✅ | ❌ | ✅ |
| Register staff accounts | ✅ | ❌ | ❌ |

---

## 🌐 Localization (English / Arabic)

The language switch in the navbar stores the choice in a cookie for one year. Arabic mode loads the Bootstrap RTL build and mirrors the entire layout.

- All translations live in a single file: [`MedCareCore/Resources/ar.json`](MedCareCore/Resources/ar.json).
- The **English text is the key**, so any missing translation simply falls back to English.
- Views use `@L["Text"]`, and controllers use `Translate("Text")`.
- Validation messages, Identity errors, dates (Gregorian, Syrian month names) and currency are localized too.

To translate a new string, add one line to `ar.json`:

```json
"Book appointment": "حجز موعد"
```

---

## 📁 Project Structure

```
MedCareCore/
├── Controllers/        # MVC controllers (Account, Doctors, Patients, Appointments, MedicalRecords, Language, Home)
├── Data/               # ApplicationDbContext + DbInitializer (migrations, roles & admin seeding)
├── Helpers/            # UI helpers (initials, status colors/icons, age)
├── IRepository/        # Repository & Unit of Work contracts
├── Repository/         # Repository & Unit of Work implementations
├── Localization/       # JSON string localizer, cultures, localized Identity errors
├── Migrations/         # EF Core migrations
├── Models/             # Entities (Doctor, Patient, Appointment, MedicalRecord, Notification) + view models
├── Resources/          # ar.json translations
├── Services/           # Notification service
├── Views/              # Razor views, shared layouts and partials
└── wwwroot/            # CSS design system, JS, uploaded medical files (git-ignored)
```

---

## 👨‍💻 Author

<div align="center">

**Omar Mahmoud Hassani · عمر محمود حساني**

Designed & developed MedCare Core

[![GitHub](https://img.shields.io/badge/GitHub-Omar--Hassani-181717?logo=github)](https://github.com/Omar-Hassani)

</div>

---

## 📄 License

This project is licensed under the **MIT License**. See [LICENSE.txt](LICENSE.txt) for details.

<div align="center">
<sub>If you find this project useful, consider giving it a ⭐ on GitHub.</sub>
</div>
