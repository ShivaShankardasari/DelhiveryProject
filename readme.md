# Delhivery Shipment Intelligence Platform (DSIP)

## Project Overview

The **Delhivery Shipment Intelligence Platform (DSIP)** is a Shipment Management System developed as part of the Delhivery Technical Assessment.

The project demonstrates the implementation of:

- C# Console Application
- SQL Server
- ADO.NET Repository Pattern
- ASP.NET Core Web API
- HTML, CSS, JavaScript, jQuery (AJAX)
- Python Analytics
- GitHub Copilot & Generative AI

The application allows users to book shipments, track shipments, update shipment status, cancel shipments, view shipment statistics, and generate an End-of-Day Analytics Report.

---

# Technologies Used

- C#
- .NET 8
- ASP.NET Core Web API
- ADO.NET
- SQL Server
- HTML5
- CSS3
- JavaScript
- jQuery
- AJAX
- Python 3
- Requests Library
- CSV

---

# Project Structure

```
DSIP

│
├── Database
│     ├── CreateDatabase.sql
│     ├── CreateTables.sql
│     ├── StoredProcedures.sql
│
├── Delhivery.Models
│
├── Delhivery.Data
│
├── DelhiveryConsole
│
├── Delhivery.API
│
├── UI
│     ├── index.html
│     ├── style.css
│     └── app.js
│
├── Python
│     ├── report.py
│     └── delhivery_report_YYYYMMDD.csv
│
├── GenAI
│     ├── COPILOT_LOG.md
│     ├── PROMPT_LOG.md
│     └── REFLECTION.md
│
└── README.md
```

---

# Features

## Module 1 – Console Application

- Book Shipment
- View All Shipments
- Search Shipment by AWB
- Update Shipment Status
- Cancel Shipment
- Shipment Validation

---

## Module 2 – SQL Server

- Database Schema
- Shipments Table
- Stored Procedures
- Parameterized Queries
- Shipment Statistics Query

---

## Module 3 – ADO.NET Repository

- Repository Pattern
- Parameterized SQL Commands
- CRUD Operations
- Exception Handling
- Shipment Validation
- Statistics Retrieval

---

## Module 4 – ASP.NET Core Web API

Available Endpoints

| Method | Endpoint |
|---------|----------|
| GET | /api/Shipment |
| GET | /api/Shipment/{awb} |
| POST | /api/Shipment |
| PUT | /api/Shipment/{awb} |
| DELETE | /api/Shipment/{id} |
| GET | /api/Shipment/stats |

Features

- RESTful APIs
- Proper HTTP Status Codes
- JSON Responses
- Repository Integration
- Validation
- Exception Handling

---

## Module 5 – Tracking Dashboard (UI)

Features

- Dashboard
- Book Shipment
- Shipment Tracking
- Update Shipment Status
- Delete Shipment
- Shipment Filter
- Shipment Statistics Cards
- Loading Indicator
- Success/Error Notifications
- Responsive Design
- AJAX-based API Integration

---

## Module 6 – Python Analytics

The **report.py** script performs:

- Calls GET /api/Shipment
- Calls GET /api/Shipment/stats
- Calculates Total Shipments
- Calculates Shipment Count by Status
- Calculates Average Weight
- Finds Heaviest Shipment
- Displays End-of-Day Report
- Exports CSV using:

```
python report.py --export
```

- Handles API Offline Errors

---

## Module 7 – Gen AI & Copilot

Includes:

- COPILOT_LOG.md
- PROMPT_LOG.md
- REFLECTION.md

AI tools were used responsibly for:

- Code suggestions
- Debugging
- Documentation
- UI Improvements
- Python Development

All AI-generated code was manually reviewed and tested before implementation.

---

# Database Setup

Database Name

```
DelhiveryDB
```

## Steps

### Step 1

Open SQL Server Management Studio.

### Step 2

Execute

```
CreateDatabase.sql
```

### Step 3

Execute

```
CreateTables.sql
```

### Step 4

Execute

```
StoredProcedures.sql
```

### Step 5

Verify the **Shipments** table has been created successfully.

---

# Connection String

Update **appsettings.json**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=DelhiveryDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

> Replace `YOUR_SERVER_NAME` with your SQL Server instance.

---

# Running the Console Application

1. Open the solution in Visual Studio.

2. Set

```
DelhiveryConsole
```

as the Startup Project.

3. Press

```
F5
```

or

```
Ctrl + F5
```

---

# Running the Web API

1. Set

```
Delhivery.API
```

as Startup Project.

2. Run the project.

3. Swagger opens automatically.

Example

```
https://localhost:7150/swagger
```

**API Base URL**

```
https://localhost:7150/api/Shipment
```

---

# Running the UI

1. Open the **UI** folder.

2. Open

```
index.html
```

using Live Server.

Example

```
http://127.0.0.1:5500/
```

3. Ensure the Web API is already running.

---

# Running the Python Report

Open Terminal.

Navigate to the Python folder.

Generate report

```
python report.py
```

Generate report with CSV export

```
python report.py --export
```

The CSV file will be generated as:

```
delhivery_report_YYYYMMDD.csv
```

---

# Business Rules

- Every Shipment must have a unique AWB Number.
- Shipment Weight must be greater than zero.
- Only valid shipment statuses are accepted:
  - Booked
  - In Transit
  - Out for Delivery
  - Delivered
  - RTO
- Duplicate AWB Numbers are not allowed.
- Shipment must exist before Update/Delete operations.

---

# Error Handling

The project handles:

- Empty AWB Number
- Invalid Shipment Status
- Invalid Weight
- Duplicate AWB
- Shipment Not Found
- Invalid Shipment ID
- Database Exceptions
- API Offline Handling (Python)
- AJAX Request Errors

---

# AI Usage

GitHub Copilot and ChatGPT were used during development for:

- Repository implementation
- API development
- AJAX integration
- Python report generation
- Documentation
- UI enhancements

All generated code was manually verified, modified where necessary, and tested before use.

---

# Known Issues

- The project currently supports a local SQL Server database only.
- Authentication and authorization are not implemented.
- Shipment history tracking is not included.
- Deployment to a cloud environment has not been implemented.

---

# Author

**Shiva Shankar Dasari**

Delhivery Shipment Intelligence Platform (DSIP)

Technical Assessment Project