# BAYSANGUR V1

A desktop Study & Life Management application built with **C#, .NET 8, Windows Forms, SQL Server, and ADO.NET**.

BAYSANGUR helps users organize their courses, lessons, tasks, notes, and study sessions in one place.

## Features

- **Course Management** – Create, edit, view, and delete courses.
- **Lesson Management** – Organize lessons under courses and track completion.
- **Bulk Lesson Import** – Add multiple lessons efficiently.
- **Course Progress Tracking** – Monitor progress through completed lessons.
- **Task Management** – Create and manage tasks, priorities, and due dates.
- **Study Sessions** – Track study time with a session timer.
- **Notes Management** – Create, edit, and delete personal notes.
- **Dashboard** – Access study and productivity information.

## Technologies

| Technology | Purpose |
|---|---|
| C# | Application programming language |
| .NET 8 | Application framework |
| Windows Forms | Desktop user interface |
| SQL Server | Relational database |
| ADO.NET | Database connectivity and data access |
| Microsoft.Data.SqlClient | SQL Server connectivity |
| Git & GitHub | Version control |

## Architecture

The project follows a simple separation of responsibilities:

- **Forms/** – Windows Forms UI and user interactions.
- **Model/** – Application data models.
- **Data/** – Database access and repository classes.
- **Program.cs** – Application entry point.

The application uses the Repository Pattern to organize database operations and ADO.NET for direct SQL Server communication.

## Getting Started

### Prerequisites

- Windows
- Visual Studio 2022
- .NET 8 SDK
- SQL Server

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/drifter-04/BAYSANGUR-V1.git
   ```

2. Open `BAYSANGUR_V1.0.sln` in Visual Studio.

3. Create a SQL Server database named:

   ```sql
   CREATE DATABASE BaysangurDB;
   ```

4. Create an `appsettings.json` file in the project root:

   ```json
   {
     "ConnectionStrings": {
       "BaysangurDB": "Server=.;Database=BaysangurDB;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
     }
   }
   ```

   Replace the credentials with your own SQL Server credentials.

5. In Visual Studio, select `appsettings.json` and set:
   - Build Action: `Content`
   - Copy to Output Directory: `Copy if newer`

6. Configure the database tables according to the application's repository queries.

7. Build and run the application.

## Database

The application uses SQL Server with ADO.NET. Database operations are organized into repository classes for courses, lessons, tasks, notes, and study sessions.

## Project Goals

This project was developed as a practical learning experience to strengthen my skills in:

- C# and object-oriented programming.
- .NET desktop application development.
- SQL Server and relational database design.
- ADO.NET and parameterized SQL queries.
- CRUD operations and repository pattern.
- Separating UI logic from data access logic.

## Author

**Hamza Al-Shishani**

- GitHub: [@drifter-04](https://github.com/drifter-04)

---

*BAYSANGUR V1 – Personal Study & Life Management Application.*