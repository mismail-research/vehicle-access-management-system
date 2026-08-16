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
