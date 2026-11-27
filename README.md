# Project Management System

A full-stack Project Management System developed using **ASP.NET Core Web API, Angular 17, and SQL Server**. The application provides project and task management with JWT authentication and role-based access control.

## Technologies Used

### Backend
- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- AutoMapper

### Frontend
- Angular 17
- TypeScript
- HTML
- CSS
- Bootstrap

## Features

- **User Authentication:** User registration and login using JWT authentication.
- **Role-Based Authorization:** Separate access for Admin, Project Manager, and Team Member roles.
- **User Management:** Manage users and their roles.
- **Project Management:** Create and manage projects.
- **Task Management:** Create, assign, and manage tasks.
- **Task Status Updates:** Team members can update the status of their assigned tasks.
- **Dashboard:** View project summaries and team task progress.
- **Comments:** Project-related comment functionality.

## User Roles

| Role | Responsibilities |
|---|---|
| Admin | Manage users and user roles |
| Project Manager | Manage projects and assign tasks |
| Team Member | View assigned tasks and update task status |

## Project Structure

```text
Project-Management-System/
│
├── .gitignore
├── README.md
│
└── Project Management System/
    │
    ├── Project_Management_System/
    │   │
    │   ├── Domain/
    │   │   ├── Enums/
    │   │   ├── Migrations/
    │   │   ├── Models/
    │   │   └── Services/
    │   │
    │   ├── Project_Management_System/
    │   │   ├── AutoMapper/
    │   │   ├── Controllers/
    │   │   ├── Extension/
    │   │   ├── Properties/
    │   │   ├── Program.cs
    │   │   ├── appsettings.json
    │   │   └── Project_Management_System.csproj
    │   │
    │   └── Project_Management_System.sln
    │
    └── Project_Management_System_Angular/
        │
        └── Project_Management_System/
            ├── src/
            │   ├── app/
            │   │   ├── Auth/
            │   │   ├── Guards/
            │   │   ├── Layout/
            │   │   ├── Project/
            │   │   ├── Task/
            │   │   ├── User/
            │   │   └── dashboard/
            │   ├── environments/
            │   └── assets/
            │
            ├── angular.json
            ├── package.json
            └── tsconfig.json
```

## Getting Started

### Prerequisites

- .NET SDK
- SQL Server
- Node.js and npm
- Angular CLI

### 1. Clone the repository

```bash
git clone https://github.com/Ayushashok123/Project-Management-System.git
```

### 2. Run the Backend

1. Open `Project_Management_System.sln` in Visual Studio.
2. Configure the SQL Server connection string using User Secrets.
3. Configure the JWT signing key using User Secrets.
4. Apply the Entity Framework Core migrations.
5. Run the ASP.NET Core Web API.

### 3. Run the Angular Frontend

Navigate to the Angular project directory:

```bash
cd "Project Management System/Project_Management_System_Angular/Project_Management_System"
```

Install dependencies:

```bash
npm install
```

Start the development server:

```bash
ng serve
```

Open the local URL displayed in the terminal to access the application.

## Security

Sensitive configuration values, including database connection strings, JWT signing keys, and email credentials, should not be committed to the repository. Use ASP.NET Core User Secrets for local development.

## Author

**Ayush K.**
