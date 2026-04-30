# 🏴󠁧󠁢󠁳󠁣󠁴󠁿 ScottishGlen Asset Tracker (CMP307)

This project was developed for **CMP307 – Software Engineering Practice** at Abertay University.  
The aim is to provide ScottishGlen, an energy company, with a lightweight desktop application to track and manage employee hardware and software assets, following a recent internal security incident.

---

## 📋 Overview

The ScottishGlen Asset Tracker is a Windows desktop application built to support ScottishGlen's implementation of the **CIS Critical Security Controls**. The system allows employees to manage their assigned assets and enables the IT department to monitor all assets organisation-wide, including on-demand vulnerability scanning via the **NIST National Vulnerability Database (NVD) API**.

Prior to this system, no formal asset tracking process existed at ScottishGlen. This application replaces manual processes with a structured, secure, and efficient solution.

---

## ✨ Features

### 👤 All Employees
- Register and log in securely with email and password authentication
- Add, view, edit and delete their own asset records (hardware + software)
- Auto-detect system hardware and software information using **Windows Management Instrumentation (WMI)**
- Manually enter asset data when auto-detection is unavailable
- Add optional free-text notes to each asset record
- View and manage their own employee profile

### 🔐 IT Department (Admin)
- View and manage **all** employee and asset records across the organisation
- Perform **on-demand vulnerability checks** against asset data using the NIST NVD API
- Automatically surface **high** and **critical** severity CVEs published within the last three years

---

## 🏗️ Architecture

The application follows the **Model-View-ViewModel (MVVM)** architectural pattern:

- **Model** – Manages data logic and all database interactions via Entity Framework Core
- **ViewModel** – Acts as the bridge between Model and View, handling user input and state
- **View** – AXAML-based UI built with Avalonia, capturing user actions and displaying information

The system is composed of five core MVVM components: Login, Register, Asset, Employee, and Admin.

---

## 🛠️ Technologies Used

| Category | Technology |
|---|---|
| UI Framework | Avalonia (AXAML) |
| Language | C# |
| Architecture | MVVM |
| ORM | Entity Framework Core |
| Database | MariaDB / MySQL |
| Password Security | BCrypt |
| Hardware Detection | Windows Management Instrumentation (WMI) |
| Vulnerability Scanning | NIST NVD API |
| IDE | JetBrains Rider |
| Version Control | Git |

---

## 🗄️ Database Schema

The database consists of three core tables:

- **Employee** – Stores employee identity, credentials, and department
- **Hardware** – Stores physical asset details linked to an employee (model, type, CPU, RAM, storage, IP address, etc.)
- **Software** – Stores software asset details linked to a hardware record (OS, version, manufacturer)

> Software cannot exist independently — it must always be associated with a hardware record. Together they form a single **Asset**.

All database tables are encrypted at rest using **MariaDB Transparent Data Encryption (TDE)**.

---

## 🔒 Security

- Passwords are hashed using **BCrypt**
- Database encrypted at rest via **MariaDB TDE**
- Access restricted to ScottishGlen personnel only
- GDPR compliant — personal data is collected, stored and processed in accordance with the Data Protection Act
- Application operates on ScottishGlen's secure internal network (on-site or via VPN)

---

## 🚀 Getting Started

### Prerequisites

- Windows 10 or 11
- [.NET SDK](https://dotnet.microsoft.com/download) (check `<TargetFramework>` in `.csproj`)
- [MySQL / MariaDB](https://mariadb.org/download/) installed and running
- A NIST NVD API key — obtain one free at [https://nvd.nist.gov/developers/request-an-api-key](https://nvd.nist.gov/developers/request-an-api-key)

### Setup

1. **Clone the repository**
```bash
git clone https://github.com/JaydenSR66/ScottishGlen.git
cd ScottishGlen
```

2. **Set up the database**  
   Create a new MySQL/MariaDB database and run the provided schema scripts to create the `Employee`, `Hardware`, and `Software` tables.

3. **Configure the connection string**  
   Add your database connection string and NIST API key to your local config file (e.g. `appsettings.local.json`). This file is excluded from version control — do **not** commit credentials.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=scottishglen;User=root;Password=yourpassword;"
  },
  "NistApiKey": "your-api-key-here"
}
```

4. **Run the application**  
   Open the solution in JetBrains Rider and run the project, or use the .NET CLI:
```bash
dotnet run
```

---

## 👤 Author

**Jayden Robertson**  
Abertay University – CMP307 Software Engineering Practice
