# HR & Payroll Management System

An ASP.NET Core Web API built with C# and .NET 10 for managing core Human Resources and payroll operations. The backend covers personal and employee records, organizational data, attendance, vacations, employee terminations, monthly payroll processing, and exception reporting.

## Table of Contents

- [Overview](#overview)
- [Technology Stack](#technology-stack)
- [Architecture](#architecture)
- [Domain Areas](#domain-areas)
- [API Surface](#api-surface)
- [Data Access and Object Mapping](#data-access-and-object-mapping)
- [Database Design](#database-design)
- [Exception Reporting Through Named Pipes](#exception-reporting-through-named-pipes)
- [Configuration and Running](#configuration-and-running)
- [Current Limitations and Next Steps](#current-limitations-and-next-steps)

## Overview

The solution is organized into API, Business, Data, and Model layers. The API layer exposes HTTP endpoints, the Business Layer coordinates HR operations, and the Data Layer communicates with SQL Server through `Microsoft.Data.SqlClient`, SQL commands, and stored procedures.

The system covers employee directory queries, employment details, personal information, attendance records, vacation calculations, termination records, monthly payroll processing, and exception reporting. This repository contains the backend; the web client is a separate part of the overall system.

## Technology Stack

| Technology / Concept | Purpose |
|---|---|
| C# | Main application language |
| ASP.NET Core Web API | HTTP API and controller endpoints |
| .NET 10 | Target platform specified for the project |
| Microsoft SQL Server | Relational database |
| `Microsoft.Data.SqlClient` | SQL Server connectivity and command execution |
| Stored Procedures and SQL scripts | Database-side queries and workflow logic |
| Reflection | Runtime inspection of model properties for database parameter and result mapping |
| Custom Attributes | Explicit mapping between C# properties and database column names |
| DTOs | Define data shapes used to transfer database results and application data |
| Named Pipes | Local inter-process communication with a companion Worker Server for exception information |
| `ConcurrentDictionary` | Cache reflected property metadata |
| `ConcurrentQueue` and `SemaphoreSlim` | Queue unsent exception information and coordinate access to the pipe sender |

## Architecture

The backend follows a layered structure. The following diagram describes the intended responsibility split used by the backend.

```text
HTTP Client
    |
    v
API Layer
    |  Controllers and HTTP response handling
    v
Business Layer
    |  HR operations and business-level coordination
    v
Data Layer
    |  SQL commands, stored procedure calls,
    |  parameter binding, and result mapping
    v
SQL Server
```

### API Layer

The API layer contains ASP.NET Core controllers for employees, people, users, and monthly payroll information. Controllers receive HTTP requests, call business-layer operations, and return HTTP status codes and response data.

### Business Layer

The business layer contains HR-related operation classes. The Business Layer includes operations for applications, client-side exception reporting, countries, departments, employees, people, terminations, users, and vacations.

### Data Layer

The data layer contains SQL Server access utilities, stored-procedure identifiers, connection configuration, and the Named Pipe client used by the exception-reporting path. Shared helpers create SQL commands, attach parameters, execute commands, read result sets, and map rows into C# objects.

### Model Layer

The model layer contains database-facing model classes, DTOs, filters, enums, and the `DbColumnAttribute` used by the reflection-based mapping utilities.

## Domain Areas

The following table summarizes the main functional areas of the backend.

| Area | What is represented in the implementation |
|---|---|
| People | Personal information such as names, national number, date of birth, contact details, gender, address, and country. A read endpoint retrieves personal information by national number. |
| Employees | Employee records linked to people, with department, job title, manager, salary, hire date, and employment status. The API includes employee directory and employment-details actions. |
| Employee directory | SQL query logic supports filtering by a selected field and value, job title, and status. The directory result includes employee and direct-manager information. |
| Users | User records are linked to employee records in the database schema. A user-creation controller action exists as a placeholder and is not implemented in the controller. |
| Attendance | Attendance records store an employee, date, check-in and optional check-out times, and a work-hours reference. The schema enforces one attendance record per employee per date. |
| Vacations and applications | Vacation records are connected to applications and vacation types. Application and action-log models include status and action information. SQL functions use a calendar table and weekly-holiday settings when calculating vacation days. |
| Terminations | Termination records include a reason, date, description, employee, and the user who created the record. The payroll SQL also considers termination dates. |
| Monthly payroll | Payroll records include base salary, deductions, net salary, creation and payment dates, status, report reference, employee, and the user who completed the record. SQL scripts contain several iterations of monthly payroll processing. |
| Exception information | The database schema includes an `ErrorLog` table with message, stack trace, method, class, namespace, occurrence date, and an optional user reference. |

### Employee Status Values

The employee model and SQL scripts define these status values:

| Value | Meaning |
|---:|---|
| 1 | Active |
| 2 | Suspended |
| 3 | Terminated |

### Application and Payroll Status Values

The application and monthly-payroll models and schema use the following status values:

| Value | Meaning |
|---:|---|
| 1 | New |
| 2 | Canceled |
| 3 | Completed |

### Payroll Processing Notes (SQL Draft)

The monthly payroll SQL process follows these main stages. The script includes a guard that stops execution unless the current date is the last day of the month:

1. Create a payroll report for the current date and retain its generated report ID.
2. Prepare temporary payroll rows for active employees and for employees whose termination occurred during the current month under the statuses covered by the script.
3. Expand vacation periods into calendar dates and identify current-month dates without an attendance record, while excluding dates covered by the vacation-date set.
4. Remove candidate absence dates that fall outside the employee's employment period, using hire and termination dates.
5. Calculate a salary-per-workday deduction using the employee's salary and the active `WorkSchedules` configuration.
6. Insert the staged payroll rows into `MonthlyPayrolls` with the initial `New` status.

The monthly payroll processing flow does not yet use an explicit database transaction. Transaction handling is planned so that the related payroll operations can execute atomically.

### Vacation Date Calculation

The vacation SQL functions and payroll queries use `CalendarTable` to work with individual dates inside a vacation period. The `GetActualDaysForVacation` function counts dates that match weekly days configured as non-holidays in `WeeklyHoliday` (`IsActive = 0` in the query). The `GetActualDaysForVacation` calculation does not currently include official-holiday exclusion. Payroll SQL also expands vacation periods and selects dates overlapping the current month when preparing candidate absence dates.

## API Surface

The following routes are declared by the API controllers:

| HTTP Method | Declared route | Current behavior in the implementation |
|---|---|---|
| GET | `/api/Employee/GetEmployeeDirectory` | Calls the employee-directory business operation using query-string filters. |
| GET | `/api/Employee/GetEmployeeDetails/{EmployeeID:int}` | Checks whether the employee exists, then returns employment details. Returns `204 No Content` when the employee is not found. |
| GET | `/api/People/GetPersonalInfo{NationalNo}` | Checks the national number and returns personal information when a matching record exists. |
| GET | `/api/PayrollInfo/GetMonthlyPayroll{PageNumber}/{RowPerPage}` | Calls the monthly-payroll business operation with pagination parameters. The controller declares defaults of page `1` and `10` rows per page. |
| POST | `/api/People/AddNewPerson` | Placeholder. The action currently returns `400 Bad Request` with `Not Init`. |
| POST | `/api/Users/AddNewUser` | Placeholder. The action currently returns `400 Bad Request` with `Not Init`. |

### Employee Directory Filters

The employee-directory filter model includes:

- `ColumnName` and `Value` for searching by a selected field.
- `JobTitle` for filtering by job title.
- `Status` for filtering by employee status.

The `EmployeeDirectory` stored procedure contains search branches for full name, national number, phone number, email, and department. It also returns department, job title, hire date, status, and direct-manager information.

### Related SQL Operations

The SQL scripts also define or reference operations such as `GetTeam`, `EmploymentDetails`, and `PersonalInformation`. For example, `GetTeam` returns direct reports with their job title, department, hire date, and status. A corresponding team endpoint is not exposed by the API controllers.

## Data Access and Object Mapping

A notable implementation detail is the use of reflection together with a custom attribute named `DbColumnAttribute`.

### `DbColumnAttribute`

`DbColumnAttribute` associates a C# property with a database column name. For example:

```csharp
[DbColumn("NationalNo")]
public string? NationalNo { get; set; }
```

The data-access utilities inspect these attributes at runtime to:

1. Read the database column name associated with a property.
2. Add non-null object properties as SQL command parameters.
3. Build a comma-separated list of selected columns from populated properties.
4. Map values returned by SQL queries into typed C# objects.

### Reflection Metadata Cache

The data layer stores reflected `PropertyInfo[]` arrays in a `ConcurrentDictionary`. The intention is to reuse property metadata rather than repeatedly inspect the same model type during subsequent mapping and parameter-binding operations.

### Query Execution

The shared SQL utilities include helpers for:

- Creating `SqlCommand` instances with a specified command type.
- Adding model properties as SQL parameters.
- Adding pagination parameters.
- Executing scalar, non-query, and reader-based commands.
- Reading result sets into dictionaries and converting rows into typed model objects.

Database access uses `Microsoft.Data.SqlClient` with SQL commands and stored procedures.

## Database Design

The database schema describes the following main groups of tables:

| Group | Tables in the database schema |
|---|---|
| Identity and organization | `People`, `Users`, `Employees`, `Countries`, `Departments`, `JobTitles` |
| Attendance and work configuration | `Attendances`, `WorkHours`, `WorkSchedules`, `WeeklyHoliday`, `OfficailHoliday` |
| Applications and vacations | `Applications`, `ApplicationTypes`, `ApplicationLogActions`, `TriggerTypes`, `Vacations`, `VacationTypes` |
| Employment lifecycle | `Terminations` |
| Payroll | `PayrollReports`, `MonthlyPayrolls` |
| Diagnostics | `ErrorLog` |

Some key relationships visible in the schema include:

- An employee references a person, department, job title, and optionally a manager who is another employee.
- A user record references an employee.
- An attendance record references an employee and optionally a work-hours record.
- A vacation references an application and a vacation type. The application references the employee and the user who created it.
- A monthly payroll record references an employee and a payroll report, and can reference the user who completed it.
- A termination record references an employee and the user who created it.

### SQL Development Scripts

The SQL scripts cover:

- Table definitions and sample data (`Create Tables.sql`).
- Employee, personal-information, employment-details, and team queries (`Create SP v2 (DTOs 1-2).sql`).
- Earlier and later payroll-query iterations (`Payroll Q.sql` and `Payroll Q V2.sql`).
- A payroll-processing draft (`Final Payroll Process.sql`).
- Vacation date-calculation functions and related experiments (`Vacations Rols.sql`).

The SQL scripts include development iterations for payroll and vacation logic. The payroll and vacation queries depend on `CalendarTable`, which must be available in the database.

## Exception Reporting Through Named Pipes

The backend includes a Named Pipe-based path for forwarding exception information to a companion Worker Server.

The exception sender follows this sequence:

1. An exception is converted into an `MErrorInformation` model.
2. The API-side helper dispatches the reporting operation asynchronously through the business-layer client helper.
3. The data-layer client connects to a locally named pipe using `NamedPipeClientStream`.
4. The exception model is serialized to JSON and written to the pipe.
5. If the connection or write fails, the sender places the item in an in-memory `ConcurrentQueue`.
6. After a later successful send, the sender attempts to flush queued items in order.

A `SemaphoreSlim` is used to coordinate access to the pipe sender. The connection attempt in the implementation uses a two-second timeout.

**Reliability boundary:** this is a best-effort diagnostic transport, not a guaranteed high-throughput messaging system. The retry queue is held in process memory; it is not a durable disk-backed queue and can be lost if the sending process exits before queued entries are delivered.

## Configuration and Running

The backend targets .NET 10 and uses SQL Server for persistent data. The Data Layer obtains its SQL Server connection through `clsSetting.GetSqlConnection()`. Configure the connection details for the target environment before running the API.

The exception-reporting component communicates with the companion Worker Server through Named Pipes. Run the Worker Server when exception forwarding is required.

## Current Limitations and Next Steps

The following are known implementation details and planned improvements:

- **Payroll transactions:** the monthly payroll processing flow does not yet use an explicit database transaction. Transaction handling is planned to make the payroll operation atomic.
- **Person and user creation endpoints:** `AddNewPerson` and `AddNewUser` are currently placeholders and return `400 Bad Request`.
- **Official holidays in vacation calculations:** `GetActualDaysForVacation` currently uses the configured weekly-holiday settings; official-holiday exclusion is not included in this calculation.
- **Authentication and authorization:** authentication and authorization should be reviewed as part of the system's security implementation before production deployment.
- **Named Pipes throughput:** the exception-reporting sender includes an in-memory queue for connection failures. This provides basic resilience, but it is not a durable message queue and has no high-throughput guarantee.
