# Gym Management System

## Overview

Gym Management System is a web-based application built with ASP.NET Core MVC for managing gym operations, including members, trainers, sessions, membership plans, memberships, bookings, and attendance.

The project was refactored from a single MVC project into a professional multi-project layered architecture to improve maintainability, scalability, separation of concerns, and code organization.

---

## Technologies Used

- ASP.NET Core MVC
- Entity Framework Core
- SQL Server / LocalDB
- ASP.NET Core Identity
- Razor Views
- Bootstrap
- AutoMapper
- Repository Pattern
- Unit of Work Pattern
- Dependency Injection
- ServiceResult Pattern
- Professional Layered Architecture

---

## Solution Structure

The project is organized into four main projects:

```text
webapp
│
├── GymManagementSystemSolution.slnx
│
├── GymManagementSystem
│   ├── Controllers
│   ├── Views
│   ├── Areas
│   ├── Models
│   ├── wwwroot
│   ├── Program.cs
│   └── appsettings.json
│
├── GymManagementSystem.Domain
│   └── Models
│       └── Enums
│
├── GymManagementSystem.Application
│   ├── Services
│   │   └── Interfaces
│   ├── ViewModels
│   ├── Mapping
│   └── Helpers
│
└── GymManagementSystem.Infrastructure
    ├── Data
    ├── Repositories
    └── Services
        └── Implementations
```

---

## Architecture

The application follows a professional layered architecture.

```text
Presentation Layer
        ↓
Application Layer
        ↓
Infrastructure Layer
        ↓
Database
```

Detailed flow:

```text
User
↓
Razor View
↓
Controller
↓
Service Interface
↓
Service Implementation
↓
Repository / UnitOfWork
↓
ApplicationDbContext
↓
SQL Server Database
```

---

## 1. Presentation Layer

Project:

```text
GymManagementSystem
```

This is the main ASP.NET Core MVC web project.

### Contains

- Controllers
- Views
- Areas
- wwwroot
- Program.cs
- appsettings.json
- ErrorViewModel

### Responsibilities

- Handle HTTP requests
- Return Razor Views
- Manage UI interactions
- Display validation messages
- Display success and error messages
- Use ASP.NET Core Identity UI
- Call application services through interfaces

Controllers do not access `ApplicationDbContext` or repositories directly.

---

## 2. Domain Layer

Project:

```text
GymManagementSystem.Domain
```

This project contains the core business entities and enums.

### Contains

- Models
- Enums

### Main Entities

- ApplicationUser
- GymUser
- Member
- Trainer
- Plan
- Session
- Category
- Booking
- Membership
- HealthRecord

### Responsibilities

- Represent the core business objects
- Define entity properties
- Define relationships between entities
- Store enums used by the domain models

The Domain layer does not depend on any other project.

---

## 3. Application Layer

Project:

```text
GymManagementSystem.Application
```

This project contains the application contracts, ViewModels, mapping configuration, and shared helpers.

### Contains

- Service interfaces
- ViewModels
- AutoMapper profile
- Helper classes
- ServiceResult pattern

### Main Service Interfaces

- IMemberService
- ITrainerService
- IPlanService
- ISessionService
- IBookingService
- IMembershipService
- ICategoryService

### Main ViewModels

- MemberViewModel
- TrainerViewModel
- PlanViewModel
- SessionViewModel
- BookingViewModel
- MembershipViewModel
- CategoryViewModel
- HealthRecordViewModel

### Responsibilities

- Define service contracts
- Separate UI data from database entities
- Configure mappings between entities and ViewModels
- Provide structured service responses using ServiceResult

---

## 4. Infrastructure Layer

Project:

```text
GymManagementSystem.Infrastructure
```

This project contains data access logic, repositories, UnitOfWork, migrations, and service implementations.

### Contains

- ApplicationDbContext
- Repositories
- UnitOfWork
- Service implementations
- EF Core migrations

### Main Components

- ApplicationDbContext
- GenericRepository
- UnitOfWork
- MemberService
- TrainerService
- PlanService
- SessionService
- BookingService
- MembershipService
- CategoryService

### Responsibilities

- Communicate with SQL Server database
- Implement repositories
- Implement UnitOfWork
- Implement application service interfaces
- Apply business rules
- Execute Entity Framework Core queries
- Save and retrieve data

---

## Project Dependencies

The project references are organized as follows:

```text
GymManagementSystem
    → GymManagementSystem.Application
    → GymManagementSystem.Infrastructure

GymManagementSystem.Infrastructure
    → GymManagementSystem.Application
    → GymManagementSystem.Domain

GymManagementSystem.Application
    → GymManagementSystem.Domain

GymManagementSystem.Domain
    → No project dependencies
```

This ensures that the Domain layer remains independent and reusable.

---

## Main Features

## Authentication

- User registration
- User login
- User logout
- ASP.NET Core Identity integration

---

## Member Management

- Add new members
- Edit members
- Delete members
- View member details
- Manage health records
- Validate member email
- Validate Egyptian phone number
- Prevent deleting members with active bookings

---

## Trainer Management

- Add new trainers
- Edit trainers
- Delete trainers
- View trainer details
- Assign trainer specialty
- Prevent deleting trainers with future sessions

---

## Plan Management

- Add membership plans
- Edit plans
- Activate plans
- Deactivate plans
- Prevent updating plans with active memberships
- Prevent deactivating plans with active memberships

---

## Session Management

- Add sessions
- Edit sessions
- Delete sessions
- View session details
- Assign trainer
- Assign category
- Validate session capacity
- Validate session start and end dates

---

## Membership Management

- Assign a plan to a member
- Automatically calculate membership end date
- Prevent duplicate active memberships
- Cancel active memberships
- Prevent assigning inactive plans

---

## Booking Management

- Book sessions for members
- Prevent duplicate bookings
- Prevent booking past sessions
- Require active membership before booking
- Prevent booking when session capacity is full
- Cancel future bookings
- Mark attendance for ongoing sessions

---

## Business Rules

The system applies the following business rules:

```text
Member email must be unique.
Member phone number must be unique.
Trainer email must be unique.
Trainer phone number must be unique.
Egyptian phone number format must be valid.
Member health record is required during registration.
Member join date is calculated automatically.
Trainer hire date is calculated automatically.
Session capacity must be between 1 and 25.
Session end date must be after session start date.
Selected trainer must exist.
Selected category must exist.
Only future sessions can be booked.
Member must have an active membership before booking.
Member cannot book the same session twice.
Session capacity must not be exceeded.
Only future bookings can be cancelled.
Attendance can only be marked for ongoing sessions.
Only active plans can be assigned to members.
Member cannot have duplicate active memberships.
Membership end date is calculated from plan duration.
Only active memberships can be cancelled.
Plan cannot be updated if it has active memberships.
Plan cannot be deactivated if it has active memberships.
Trainer cannot be deleted if they have future sessions.
Member cannot be deleted if they have active bookings.
```

---

## ServiceResult Pattern

The project uses a `ServiceResult` pattern to return structured responses from services.

Instead of returning only `bool`, `null`, or raw entities, services return a result object containing:

```text
IsSuccess
Status
Message
Errors
Data
```

This improves communication between the service layer and the controller layer.

Example flow:

```text
Service executes operation
↓
Service returns ServiceResult
↓
Controller checks IsSuccess
↓
Controller displays success message or validation errors
```

---

## AutoMapper

The project uses AutoMapper to map between domain entities and ViewModels.

Mapping profile location:

```text
GymManagementSystem.Application\Mapping\GymMappingProfile.cs
```

Examples of mappings:

```text
Member → MemberViewModel
Trainer → TrainerViewModel
Plan → PlanViewModel
Session → SessionViewModel
Booking → BookingViewModel
Membership → MembershipViewModel
Category → CategoryViewModel
HealthRecord → HealthRecordViewModel
```

---

## Prerequisites

Before running the project, make sure the following are installed:

- .NET SDK 10.0 or compatible version
- SQL Server Express, SQL Server Developer, or LocalDB
- Visual Studio or Visual Studio Code
- Entity Framework Core CLI tool




## Final Architecture Flow

```text
User
↓
Razor View
↓
Controller
↓
Application Service Interface
↓
Infrastructure Service Implementation
↓
Repository / UnitOfWork
↓
ApplicationDbContext
↓
SQL Server Database
```

---

## Refactoring Summary

The project was refactored from a single MVC project into a professional multi-project layered architecture.

Applied improvements:

```text
Professional multi-project architecture
Separation of concerns
Domain isolation
Application layer
Infrastructure layer
Service interfaces
Service implementations
ViewModels
AutoMapper
ServiceResult pattern
Repository pattern
Unit of Work pattern
Dependency Injection
Cleaner controllers
Professional gym UI
```
