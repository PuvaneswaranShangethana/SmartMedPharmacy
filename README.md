# SmartMedPharmacy

### Pharmacy Management System

SmartMedPharmacy is an academic database-driven desktop application designed to digitalise common pharmacy management and customer purchasing operations.

![C#](https://img.shields.io/badge/C%23-512BD4?logo=dotnet&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D4?logo=windows&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927)
![ADO.NET](https://img.shields.io/badge/ADO.NET-512BD4)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-5C2D91?logo=visualstudio&logoColor=white)

## Project Overview

Developed as part of my software engineering academic studies, SmartMedPharmacy combines C# and Windows Forms with Microsoft SQL Server and ADO.NET to deliver a database-backed application with separate Admin and Customer workflows.

The project demonstrates object-oriented programming, relational database integration, desktop user interface development and business logic implementation.

## Key Features

### Administrator

- User authentication and administrative access
- Medicine management
- Database-driven CRUD operations
- Order management and administrative workflows

### Customer

- User registration and authentication
- Medicine browsing, search and filtering
- Medicine information and product details
- Shopping cart and order placement
- Order tracking
- Prescription upload
- Customer profile management

## Technology Stack

| Layer | Technologies |
| --- | --- |
| Programming | C# |
| Desktop UI | Windows Forms (WinForms) |
| Development Platform | .NET |
| Relational Database | Microsoft SQL Server |
| Database Connectivity | ADO.NET, SQL |
| Programming Principles | Object-Oriented Programming (OOP) |
| Development Tools | Visual Studio, Git, GitHub |

## System Architecture

```mermaid
flowchart LR
    A["Admin / Customer"] --> B["Windows Forms UI"]
    B --> C["C# Application Logic"]
    C --> D["ADO.NET"]
    D --> E["SQL Server"]
```

## Repository Structure

```text
SmartMedPharmacy/
├── SmartMedPharmacy/       # Windows Forms application project
├── SmartMedPharmacy.sln    # Visual Studio solution
└── README.md               # Project documentation
```

## Getting Started

### Prerequisites

- Windows operating system
- Visual Studio with the .NET desktop development workload
- The .NET version required by the application project
- Microsoft SQL Server
- Git

### Clone the repository

```bash
git clone https://github.com/PuvaneswaranShangethana/SmartMedPharmacy.git
cd SmartMedPharmacy
```

### Local Setup

1. Open the `SmartMedPharmacy.sln` solution in Visual Studio.
2. Review the project's target framework and restore any required dependencies.
3. Create or restore the SQL Server database using the project's required schema.
4. Configure the connection string with your local database settings.
5. Build the solution and start the Windows Forms application.
6. Test the Admin and Customer workflows using suitable demonstration accounts and test data.

Never commit real database passwords, API keys, personal patient information or other confidential data. Use synthetic records for demonstrations.

## My Contributions

- Desktop application development with C# and Windows Forms
- Database design and relational data integration
- ADO.NET database connectivity and SQL operations
- User registration, authentication and role-specific workflows
- Medicine management and customer purchasing functionality
- Object-oriented application logic
- Application debugging and local implementation

## Project Status

Completed academic software engineering project developed as a desktop application. It is not represented as a clinically validated or production-deployed pharmacy service.

## Developer

**Shangethana Puvaneswaran**

[GitHub](https://github.com/PuvaneswaranShangethana) | [LinkedIn](https://www.linkedin.com/in/shangethana)

---

## Copyright and Usage Permission

Copyright © 2026 Shangethana Puvaneswaran.  
All rights reserved in my original contributions.

This repository is publicly available for portfolio, demonstration and professional review purposes. No general open-source licence is granted for my original contributions.

Except where permitted by applicable law or GitHub's Terms of Service, prior written permission from the relevant copyright holder is required to:

- Reproduce or redistribute the source code.
- Modify, republish or reuse the software.
- Reuse the code in other academic or commercial projects.
- Create and distribute derivative works.
- Commercialise the software.

### Permission Requests

For permission to reuse my original contributions, please contact me through [LinkedIn](https://www.linkedin.com/in/shangethana).

This notice applies to my original contributions and does not override the rights of other contributors, the university where applicable, or third-party components governed by their respective licences.
