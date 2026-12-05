# 🏋️ Gym Management System

A **Gym Management System** built with **ASP.NET Core MVC and C#**, designed to provide a structured web application for managing gym operations.

The project follows the **MVC (Model-View-Controller)** architectural pattern and separates application responsibilities into different layers to keep the code organized, maintainable, and scalable.

## 📌 Overview

The Gym Management System is a web-based application developed using the **ASP.NET Core MVC framework**.

The project demonstrates practical backend and web development concepts, including:

- ASP.NET Core MVC
- C#
- Object-Oriented Programming
- Separation of concerns
- Database integration
- CRUD operations
- Layered application structure
- Razor Views

## 🏗️ Architecture

The application follows the **MVC architectural pattern**:

```text
                ┌─────────────────────┐
                │       Browser       │
                │       User          │
                └──────────┬──────────┘
                           │
                           ▼
                ┌─────────────────────┐
                │     Controller      │
                │                     │
                │ Handles requests    │
                │ and application flow│
                └──────────┬──────────┘
                           │
                 ┌─────────┴─────────┐
                 ▼                   ▼
        ┌─────────────────┐  ┌─────────────────┐
        │      Model      │  │      View       │
        │                 │  │                 │
        │ Data & Logic    │  │ Razor UI        │
        └────────┬────────┘  └─────────────────┘
                 │
                 ▼
        ┌─────────────────┐
        │    Database     │
        └─────────────────┘
```

### Model

The **Model** represents the application's data and domain objects.

### View

The **View** is responsible for presenting information to users through **Razor Views** and HTML/CSS.

### Controller

The **Controller** receives HTTP requests, processes them, communicates with the required application components, and returns the appropriate View or response.

## 📂 Project Structure

```text
GymManagementSystemSolution/
│
├── GymManagementPL/
│   ├── Controllers/
│   ├── Views/
│   ├── Models/
│   └── ...
│
├── GymManagementBLL/
│   └── Business Logic
│
├── GymManagementDAL/
│   └── Data Access
│
└── GymManagementSystemSolution.sln
```

The solution is organized into separate components to maintain a clear separation between the presentation, business, and data-access responsibilities.

## 🛠️ Technologies

- **C#**
- **ASP.NET Core MVC**
- **.NET**
- **Razor Views**
- **HTML**
- **CSS**
- **JavaScript**
- **SQL Database**
- **Git & GitHub**

## ✨ Key Concepts Demonstrated

This project demonstrates practical experience with:

- ASP.NET Core MVC application development
- MVC architecture
- C# and Object-Oriented Programming
- HTTP request/response handling
- Controllers and routing
- Razor Views
- Model binding
- CRUD operations
- Separation of concerns
- Business logic organization
- Data access
- Database-driven web applications

## 🚀 Getting Started

### Prerequisites

Make sure you have the following installed:

- Visual Studio
- The .NET SDK version required by the project
- SQL Server or the database required by the application

### Installation

1. Clone the repository:

```bash
git clone https://github.com/AHDABOSAMA/GymManagementSystemSolution.git
```

2. Open the solution:

```text
GymManagementSystemSolution.sln
```

3. Configure the database connection for your local environment.

4. Restore the required NuGet packages.

5. Build the solution.

6. Run the application from Visual Studio.

7. Open the provided local URL in your browser.

## 🗄️ Database

The application uses a database to store and manage application data.

Before running the project, make sure the database is configured correctly and that the connection string matches your local environment.

> **Security:** Never commit passwords, private credentials, or other secrets to the repository.

## 📸 Screenshots

Add screenshots of the application here to demonstrate the user interface and main functionality.

```text
docs/
└── images/
    ├── dashboard.png
    ├── members.png
    └── ...
```

Then display them in the README:

```markdown
![Dashboard](docs/images/dashboard.png)

![Members](docs/images/members.png)
```

## 🎯 What I Learned

This project provided practical experience in developing a web application with **ASP.NET Core MVC** and applying software engineering principles such as separation of concerns and structured application architecture.

It also strengthened my experience with **C#, MVC, database-driven applications, backend development, and web application design**.

## 🔮 Future Improvements

Potential improvements include:

- Authentication and authorization
- Role-based access control
- Automated unit and integration testing
- RESTful API integration
- Improved validation and error handling
- Advanced reporting and analytics
- Improved UI/UX
- Deployment to a cloud platform

## 🗄️ Database schema

The data layer lives in `GymManegementDAL` and is mapped to SQL Server through EF Core (`GymDbContext`). Every entity derives from `BaseEntity`, which supplies `Id`, `CreatedAt` and `UpdatedAt`.

### Tables

| DbSet | Entity | Primary key | Columns |
|---|---|---|---|
| `Members` | `Member` (inherits `GYmUser`) | `Id` | `Name`, `Email` (unique), `Phone` (unique), `DateOfBirth`, `Gender`, `Address` (`BuildingNumber`, `Street`, `City`), `Photo`, `CreatedAt`, `UpdatedAt` |
| `Trainers` | `Trainer` (inherits `GYmUser`) | `Id` | the same user columns plus `Specialties` |
| `HealthRecords` | `HealthRecord` | `Id`, also a foreign key to the member | `Height`, `Weight`, `BloodType`, `Note` |
| `Plans` | `Plan` | `Id` | `Name`, `Description`, `DurationInDays`, `Price`, `IsActive` |
| `Categories` | `Category` | `Id` | `CategoryName` |
| `Sessions` | `Session` | `Id` | `Discribtion`, `Capacity`, `StartDate`, `EndDate`, `CategoryId`, `TrainerId` |
| `Memberships` | `Membership` | composite: `MemberId` + `PlanId` | `EndDate`, `Status` |
| `MemberSessions` | `MemberSession` | composite: `MemberId` + `SessionId` | `IsAttended` |

### Relationships

- **Member to health record:** one to one. `HealthRecord` is stored in the `Members` table and shares the member's `Id`, so a member and their health record are a single row.
- **Membership:** a join between `Member` and `Plan`. The key is the pair `(MemberId, PlanId)`, so a member can hold a plan once, with `EndDate` and `Status` on the membership itself.
- **Session:** belongs to one `Category` (`CategoryId`) and one `Trainer` (`TrainerId`).
- **Attendance:** `MemberSession` joins `Member` and `Session` with the key `(MemberId, SessionId)` and carries `IsAttended`, so attendance is recorded per member per session.

### Constraints

- Unique indexes on `Email` and `Phone`.
- Check constraint on email format (`_%@_%._%`).
- Check constraint on phone: must start with `01` and contain digits only.
- String columns are mapped to `varchar` with explicit maximum lengths.

### Database setup

1. Have a SQL Server instance available (LocalDB, Express or Developer).
2. Set the connection string in `GymManagementSystemSolution/appsettings.Development.json` under `ConnectionStrings:DefaultConnection`. The value used during development was:
   `Server=.;Database=GymManagementGroup03;Trusted_Connection=True;TrustServerCertificate=True;`
3. Run the web project. On startup `Program.cs` applies any pending migrations (`Database.Migrate()`) and then seeds the reference data, so the schema is created without extra steps.
4. To apply the migrations by hand instead:
   `dotnet ef database update --project GymManegementDAL --startup-project GymManagementSystemSolution`
5. The initial migration is `20261109150004_InitialCreate` in `GymManegementDAL/Data/Migrations`.

---

## 👨‍💻 Author

**Ahdab Osama**

Computer Science Graduate | AI/ML Engineer | Software Developer

- GitHub: [@AHDABOSAMA](https://github.com/AHDABOSAMA)
- LinkedIn: [Ahdab Osama](https://www.linkedin.com/in/ahdab-osama-ai)

---

⭐ Feel free to explore the project and its implementation of ASP.NET Core MVC.
