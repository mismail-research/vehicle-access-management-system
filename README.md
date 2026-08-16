# Vehicle Access Management System

A legacy desktop-based vehicle access and record management system developed using C# Windows Forms and the .NET Framework.

## Overview

The Vehicle Access Management System is a Windows desktop application designed to support vehicle access control and record management workflows.

The system provides functionality for managing vehicle and driver/passenger records, vehicle entry and exit information, permits, verification, searches, and operational reporting.

This repository preserves the project as a portfolio and historical software-development reference.

## Key Features

- Vehicle record management
- Driver and passenger record management
- Vehicle entry and exit management
- Permit/Rahdari management
- Record verification
- Vehicle search
- Driver/passenger search
- Smart search functionality
- CNIC-based reporting
- Vehicle-based reporting
- Date-based reporting
- Color-based reporting
- Convoy reporting
- Entry and exit reporting
- Summary and verification reports
- Expired permit/Rahdari reporting
- Village-related reporting
- Windows Forms desktop interface
- SQL Server database integration
- RDLC-based report generation

## System Architecture

The application follows a traditional desktop application architecture consisting of a Windows Forms presentation layer, application/business logic, data-access components, and a Microsoft SQL Server database.

```text
+-----------------------------------------+
|          Windows Forms Interface        |
|                                         |
| Forms / Controls / User Interactions    |
+---------------------+-------------------+
                      |
                      v
+-----------------------------------------+
|       Application / Business Logic      |
|                                         |
| Vehicle Management                      |
| Entry / Exit Management                 |
| Permit / Rahdari Management             |
| Search / Verification                   |
| Reporting Workflows                     |
+---------------------+-------------------+
                      |
                      v
+-----------------------------------------+
|             Data Access Layer           |
|                                         |
|       ADO.NET / Data Adapters           |
|              / DataSets                 |
+---------------------+-------------------+
                      |
                      v
+-----------------------------------------+
|           Microsoft SQL Server          |
|                                         |
|             Application Data            |
+-----------------------------------------+

                 Reporting
                     |
                     v
        Microsoft ReportViewer / RDLC
```

## Functional Modules

### Vehicle Management

Provides functionality for maintaining and managing vehicle-related records and searching vehicle information.

### Entry and Exit Management

Supports recording and managing vehicle entry and exit activities.

### Permit / Rahdari Management

Provides workflows for managing permit/Rahdari records, including creation, searching, verification, updating, and reporting.

### Search and Verification

Provides search and verification functionality for vehicle, permit, identification, and related records.

### Reporting

The application includes multiple RDLC reports covering areas such as:

- Vehicle records
- Vehicle records by date
- Entry records
- Exit records
- Permit/Rahdari records
- Expired permits
- CNIC-related information
- Vehicle colors
- Convoys
- Villages
- Verification
- Summary information

## Technology Stack

| Category | Technology |
|---|---|
| Programming Language | C# |
| User Interface | Windows Forms |
| Framework | .NET Framework 4.5 |
| Database | Microsoft SQL Server |
| Data Access | ADO.NET |
| Reporting | Microsoft ReportViewer / RDLC |
| Development Environment | Microsoft Visual Studio |
| Project Type | Windows Desktop Application |

## Project Structure

```text
Vehicle-Access-Management-System/
│
├── SWA/
│   ├── *.cs
│   ├── *.Designer.cs
│   ├── *.resx
│   ├── *.rdlc
│   ├── *.xsd
│   ├── *.xsc
│   ├── *.xss
│   │
│   ├── Properties/
│   │   ├── AssemblyInfo.cs
│   │   ├── Resources.Designer.cs
│   │   └── Resources.resx
│   │
│   ├── Resources/
│   │   └── Application resources
│   │
│   └── SWA.csproj
│
├── .gitignore
├── README.md
└── dir
## Main Components

- `SWA/` — Main Windows Forms application source code
- `SWA/Properties/` — Application properties and resource metadata
- `SWA/Resources/` — Application graphical resources
- `*.rdlc` — Report definitions and reporting templates
- `*.xsd` — Typed DataSet schemas
- `*.Designer.cs` — Visual Studio-generated designer and data-access code
- `SWA.csproj` — Visual Studio project configuration

## Installation and Setup

### Prerequisites

The application targets an older .NET Framework environment. Building the project on a modern system may require compatible legacy development components.

Recommended prerequisites:

- Windows operating system
- Microsoft Visual Studio with .NET Framework 4.5 development support
- .NET Framework 4.5
- Microsoft SQL Server
- Required Microsoft ReportViewer components
- SQL Server connectivity for local development

### Clone the Repository

```bash
git clone https://github.com/mismail-research/vehicle-access-management-system.git
Navigate to the project directory:

```bash
cd vehicle-access-management-system
After opening the project:

1. Allow Visual Studio to load the project.
2. Restore or install any required dependencies.
3. Review the project configuration.
4. Configure a local development database.
5. Configure the database connection for the local environment.
6. Build the project.
7. Run the application.

## Database Configuration

The application was designed to use Microsoft SQL Server.

The original production database and production credentials are **not included** in this repository.

For local development, a compatible SQL Server database and appropriate local connection settings may be required.

The following should be configured locally:

- SQL Server instance
- Database name
- Database user
- Database password
- Connection string

> **Important:** Do not commit production credentials or confidential database information to the repository.

If the application requires a database connection string, use local development credentials or another secure configuration mechanism.

## Security and Privacy

Security and privacy considerations were applied when preparing this repository for public portfolio publication.

The repository intentionally excludes or sanitizes sensitive information such as:

- Production database passwords
- Database authentication credentials
- API keys
- Authentication tokens
- Production configuration files
- Database backup files
- Real client records
- Confidential deployment information

Sensitive connection information should always be configured locally and should never contain production credentials in a public repository.

## Data Privacy

No production database or database backup is included with this repository.

Real-world operational records should not be uploaded to a public repository.

If sample data is required for future development or demonstration, synthetic or non-confidential sample data should be used.

## Development Practices Demonstrated

This project demonstrates experience with:

- Object-oriented programming using C#
- Windows desktop application development
- Event-driven programming
- CRUD-based record management
- SQL Server database integration
- ADO.NET data access
- Typed DataSets
- Data-bound Windows Forms
- Search and filtering workflows
- Record verification
- Report generation
- RDLC reporting
- Visual Studio project development
- Legacy .NET Framework application maintenance

## Portfolio Context

This repository represents a legacy software project preserved as part of a software development portfolio.

The project demonstrates practical experience in developing database-driven desktop applications and implementing real-world record-management workflows.

The project is particularly representative of work involving:

- Desktop application development
- Database-driven systems
- Administrative record management
- Vehicle access workflows
- Search and verification
- Data reporting
- Microsoft .NET technologies

The repository is maintained primarily as a **portfolio and historical software-development reference**.

## Project Status

**Legacy / Archived**

The project is not actively maintained as a production system.

It is preserved to document the structure, technologies, development practices, and functionality of a legacy desktop application.

Because the project targets an older .NET Framework environment, additional configuration or legacy dependencies may be required to build and run it on modern development systems.

## Important Notice

This repository is provided for portfolio and historical reference.

No warranty is provided regarding compatibility, completeness, security, or suitability for production use.

Users should not use, deploy, or redistribute proprietary, confidential, client-owned, or third-party material without appropriate authorization.

## License

No open-source license is currently provided for this repository.

The source code is published for portfolio and historical software-development reference only.

All rights are reserved unless otherwise stated. No permission is granted to copy, modify, distribute, or use the source code for other purposes without appropriate authorization.
