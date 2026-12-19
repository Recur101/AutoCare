<div align="center">

<img src="https://raw.githubusercontent.com/Recur101/AutoCare/main/AutoCare/Resources/logo-login.png" alt="AutoCare – Repair. Track. Pay." width="420" />

# 🚗 AutoCare – Vehicle Service Center Management System

A role-based desktop application where customers request and track repairs, mechanics work through assigned jobs and record the parts they use, and admins manage the whole service center, from the first request to the final payment.

<br />

<a href="https://github.com/Recur101/AutoCare">
  <img src="https://img.shields.io/badge/Source-GitHub-181717?style=for-the-badge&logo=github&logoColor=white" alt="Repository" />
</a>
<img src="https://img.shields.io/badge/AIUB-CSC2210%20OOP2-1d4ed8?style=for-the-badge" alt="AIUB CSC2210" />
<img src="https://img.shields.io/badge/Group-G02-0ea5e9?style=for-the-badge" alt="Group G02" />

<br />
<br />

<img src="https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white" alt="C#" />
<img src="https://img.shields.io/badge/.NET_Framework-4.7.2-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt=".NET Framework" />
<img src="https://img.shields.io/badge/Windows_Forms-Desktop_UI-0078D4?style=flat-square&logo=windows&logoColor=white" alt="Windows Forms" />
<img src="https://img.shields.io/badge/SQL_Server-Database-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white" alt="SQL Server" />
<img src="https://img.shields.io/badge/ADO.NET-Data_Access-5C2D91?style=flat-square" alt="ADO.NET" />
<img src="https://img.shields.io/badge/BCrypt-Password_Hashing-2563eb?style=flat-square" alt="BCrypt" />
<img src="https://img.shields.io/badge/Theme-Dark-18181b?style=flat-square" alt="Dark theme" />

</div>

---

## 📑 Table of Contents

- [About the Project](#-about-the-project)
- [Key Features](#-key-features)
- [Job Lifecycle](#-job-lifecycle)
- [Tech Stack](#️-tech-stack)
- [OOP Concepts](#-oop-concepts)
- [Validation](#-validation)
- [Database](#️-database)
- [Project Structure](#-project-structure)
- [Getting Started](#-getting-started)
- [Sample Accounts](#-sample-accounts)
- [Team](#-team)

---

## 📖 About the Project

Many small workshops still keep repair records on paper or in a spreadsheet, so customers have to phone to ask about their vehicle and spare parts run out without notice.

**AutoCare** replaces that with one system built around three roles: **admin**, **mechanic** and **customer**. Every step of a repair is recorded, so all three see the same up-to-date information. Passwords are stored as BCrypt hashes, and every status and stock change is written to an audit log.

Built as the group project for **CSC2210: Object Oriented Programming 2** at the American International University–Bangladesh (AIUB), Department of Computer Science, Fall 2026-2027, Section V.

---

## ✨ Key Features

### 🛠️ Admin

- **Dashboard:** customers, mechanics, pending requests, active jobs, revenue and low-stock parts at a glance.
- **Mechanics:** add, update and deactivate mechanics.
- **Customers:** view customers and activate or deactivate their accounts.
- **Services:** add, update and delete services in the catalog.
- **Spare Parts:** add, update and delete parts, add stock, and see low-stock warnings.
- **Repair Jobs:** assign or reassign a mechanic, or cancel a job. A mechanic on leave or with 3 active jobs cannot be assigned.
- **Reports:** revenue and other reports with **CSV export**.
- **My Account:** update own profile and password.

### 🔧 Mechanic

- **Overview:** assigned, in-progress, completed and awaiting-payment jobs.
- **My Jobs:** view assigned jobs and the customer's problem description.
- **Work flow:** start a job, add the spare parts used, mark the job as completed.
- **Work History:** finished jobs with a summary of job value and parts used.
- **Profile:** update details, availability and password.

### 🙋 Customer

- **Registration and login** with validation and a "Show password" option.
- **My Vehicles:** add, update and delete vehicles, with search and type filter.
- **Request Service:** pick a service and a vehicle, add an optional problem description, and see the estimated cost.
- **Track Repair:** step-by-step progress for every job, and cancel a request before the work starts.
- **History and Payments:** pay completed jobs by cash, card, mobile banking or bank transfer, and view payment history.
- **Profile:** update details and password.

### 🎨 Interface

- Custom dark theme across every form.
- Animated splash screen, stat cards, job cards and a status tracker.
- Search and filter on every list.
- Confirmation dialogs for destructive actions.

---

## 🔄 Job Lifecycle

```text
PENDING ──► ASSIGNED ──► IN_PROGRESS ──► COMPLETED ──► PAID
   │            │
   └────────────┴──► CANCELLED   (only before the work starts)
```

| Status | Set by | Meaning |
|---|---|---|
| `PENDING` | Customer | Request submitted, waiting for a mechanic |
| `ASSIGNED` | Admin | Mechanic assigned |
| `IN_PROGRESS` | Mechanic | Work started, parts can be added |
| `COMPLETED` | Mechanic | Work finished, waiting for payment |
| `PAID` | Customer | Payment recorded |
| `CANCELLED` | Customer or Admin | Cancelled before work started |

- The job cost is the **service price plus the parts used**.
- Part stock goes down **automatically** when a mechanic adds a part to a job.
- Every status change is written to `JobStatusLog`, and every stock change to `StockMovements`.

---

## 🛠️ Tech Stack

| Technology | Usage |
|---|---|
| 🟣 C# | Application logic |
| 🪟 Windows Forms | Desktop user interface with a custom dark theme |
| 🟦 .NET Framework 4.7.2 | Runtime and class libraries |
| 🗄️ Microsoft SQL Server | Database (SQL Server Express supported) |
| 🔌 ADO.NET | Data access with parameterized queries and transactions |
| 🔐 BCrypt.Net-Next 4.2.0 | Password hashing |

---

## 🧱 OOP Concepts

| Concept | Where it is used |
|---|---|
| **Abstraction** | Abstract `User` class with an abstract `CreateDashboard()` method |
| **Inheritance** | `Admin`, `Mechanic` and `Customer` extend `User`; `UserData`, `AdminData`, `CustomerData` and `MechanicData` extend `Database` |
| **Polymorphism** | Each role overrides `CreateDashboard()` and returns its own dashboard form |
| **Encapsulation** | Properties on the models, and connection handling kept in the protected `Database.GetConnection()` |

---

## ✅ Validation

Input is checked in `Helper/Validator.cs` and in each form before it reaches the database.

| Field | Rule |
|---|---|
| Name | At least 3 letters, no digits or symbols |
| Email | Valid format, unique per account |
| Phone | Bangladeshi format `01XXXXXXXXX` |
| Password | At least 8 characters with a letter and a digit |
| Vehicle registration | 4 to 20 characters, letters, digits, spaces and hyphens, unique |
| Brand and model | 2 to 50 characters |
| Prices, stock, reorder level | Numeric range checks |
| Payment reference | Required for non-cash payments |

---

## 🗄️ Database

The database is **`AutoCareDB`**. Admins, mechanics and customers share the `Users` table and are told apart by the `Role` column.

| Table | Purpose |
|---|---|
| `Users` | All accounts (ADMIN, MECHANIC, CUSTOMER) |
| `Vehicles` | Customer vehicles |
| `Services` | Service catalog with price and estimated time |
| `Jobs` | Repair jobs and their status |
| `Parts` | Spare parts inventory |
| `JobParts` | Parts used per job, with quantity and unit price at the time of use |
| `Payments` | One payment per paid job, with method and reference |
| `JobStatusLog` | Audit log of job status changes |
| `StockMovements` | Audit log of stock changes |

The view `vw_AutoCareJobReport` joins jobs with customer, vehicle, service and mechanic for the dashboards and reports.

---

## 📂 Project Structure

```text
AutoCare/
├── AutoCare.slnx
└── AutoCare/
    ├── Data/            # Database base class and data access classes
    ├── Database/        # autocaredb.sql (schema and sample data)
    ├── Enums/           # JobStatus, PaymentMethod, ReportType, Role, VehicleType
    ├── Forms/           # Splash, Login, Register, Admin, Mechanic and Customer forms
    ├── Helper/          # Theme, custom controls and Validator
    ├── Models/          # User, Admin, Mechanic, Customer, Vehicle
    ├── Resources/       # Logo and assets
    ├── App.config       # Connection string
    └── Program.cs       # Entry point
```

---

## 🚀 Getting Started

### Prerequisites

- Windows
- [Visual Studio 2026](https://visualstudio.microsoft.com/) with the **.NET desktop development** workload
- SQL Server or SQL Server Express
- SQL Server Management Studio 2022 (SSMS)

### Installation

**1. Clone the repository**

```bash
git clone https://github.com/Recur101/AutoCare.git
cd AutoCare
```

**2. Create the database**

Open `AutoCare/Database/autocaredb.sql` in SSMS and run it. The script creates `AutoCareDB`, all tables, the report view and the sample data.

**3. Restore packages**

Open `AutoCare.slnx` in Visual Studio (version 17.10 or later), or open `AutoCare/AutoCare.csproj` directly. NuGet restores BCrypt.Net-Next automatically.

**4. Check the connection string**

In `AutoCare/App.config`:

```xml
<add name="AutoCareDB"
     connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=AutoCareDB;Integrated Security=True;TrustServerCertificate=True"
     providerName="System.Data.SqlClient" />
```

> **Note:** change `Data Source` if your SQL Server instance has a different name, for example `.` or `localhost`.

**5. Run**

Press `F5` in Visual Studio.

---

## 🔑 Sample Accounts

All sample accounts use the password **`AutoCare123`**.

| Role | Email | Notes |
|---|---|---|
| 🛠️ Admin | `admin@autocare.com` | Full access |
| 🔧 Mechanic | `rahim@autocare.com` | Available, has active jobs |
| 🔧 Mechanic | `sadia@autocare.com` | Busy |
| 🙋 Customer | `karim@mail.com` | Has vehicles and jobs in every status |
| 🙋 Customer | `nadia@mail.com` | Has an assigned job |

New customers can create an account from the login screen.

---

## 👥 Team

**Supervisor:** Syeda Asrafa Islam

<table align="center">
  <tr>
    <td align="center" width="200">
      <a href="https://github.com/ABiR994">
        <img src="https://github.com/ABiR994.png?size=100" width="100" height="100" alt="ABiR994" /><br />
        <b>Salem Nur Abir</b>
      </a><br />
      <sub>25-62517-2</sub>
    </td>
    <td align="center" width="200">
      <a href="https://github.com/mdtayebalmahdi-ui">
        <img src="https://github.com/mdtayebalmahdi-ui.png?size=100" width="100" height="100" alt="mdtayebalmahdi-ui" /><br />
        <b>Mohammad Tayeb Al Mahdi</b>
      </a><br />
      <sub>25-62975-2</sub>
    </td>
    <td align="center" width="200">
      <a href="https://github.com/akmshamimulislam">
        <img src="https://github.com/akmshamimulislam.png?size=100" width="100" height="100" alt="akmshamimulislam" /><br />
        <b>A. K. M Shamimul Islam</b>
      </a><br />
      <sub>25-62924-2</sub>
    </td>
    <td align="center" width="200">
      <a href="https://github.com/iturjo">
        <img src="https://github.com/iturjo.png?size=100" width="100" height="100" alt="iturjo" /><br />
        <b>Syed Wasiul Imam</b>
      </a><br />
      <sub>25-61978-2</sub>
    </td>
  </tr>
</table>

<br />

<div align="center">

<a href="https://github.com/ABiR994">
  <img src="https://img.shields.io/badge/GitHub-ABiR994-181717?style=for-the-badge&logo=github" alt="ABiR994" />
</a>
<a href="https://github.com/mdtayebalmahdi-ui">
  <img src="https://img.shields.io/badge/GitHub-mdtayebalmahdi--ui-181717?style=for-the-badge&logo=github" alt="mdtayebalmahdi-ui" />
</a>
<a href="https://github.com/akmshamimulislam">
  <img src="https://img.shields.io/badge/GitHub-akmshamimulislam-181717?style=for-the-badge&logo=github" alt="akmshamimulislam" />
</a>
<a href="https://github.com/iturjo">
  <img src="https://img.shields.io/badge/GitHub-iturjo-181717?style=for-the-badge&logo=github" alt="iturjo" />
</a>

<br />
<br />

Developed for academic purposes at **AIUB** · Fall 2026-2027

</div>
