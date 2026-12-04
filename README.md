# EmployeeDetails

A C# Windows Forms desktop application combining user **Login/Registration** with an **Employee CRUD** management system, backed by a single SQL Server database.

Built for the AIUB CS Department lab: *Merging Employee CRUD with Login & Registration*.

## Features

- **Login / Registration** — users must register and log in before accessing employee data (`frmLogin`, `frmRegister`).
- **Dashboard** — shown after a successful login, with a search bar to look up employees by ID or name (`frmDashboard`).
- **Employee CRUD** — add, update, delete and search employee records, accessible from the Dashboard (`Form1`).
- Single SQL Server database (`EmployeeManagementDB`) shared by both modules via `System.Data.SqlClient`.
- All SQL queries are parameterized (`SqlCommand.Parameters.AddWithValue`) to prevent SQL injection.

## Navigation flow

```
Application Launch
  -> frmLogin
       -> frmRegister (if not registered) -> back to frmLogin
       -> frmDashboard (on successful login)
            -> Form1 (Manage Employees - full CRUD)
            -> Logout -> back to frmLogin
```

## Tech stack

- C# / .NET Framework 4.8, Windows Forms
- SQL Server (Express or any local instance)
- `System.Data.SqlClient`

## Project structure

```
EmployeeDetails.sln
EmployeeDetails/
  frmLogin.cs / .Designer.cs / .resx      Login form
  frmRegister.cs / .Designer.cs / .resx   Registration form
  frmDashboard.cs / .Designer.cs / .resx  Dashboard with employee search
  Form1.cs / .Designer.cs / .resx         Employee CRUD form
  Employee.cs                             Data access for Emp_details
  Program.cs                              App entry point (starts at frmLogin)
  App.config                              Connection string
  CreateDatabase.sql                      Creates EmployeeManagementDB and its tables
```

## Database setup

1. Open SSMS (or `sqlcmd`) against your SQL Server instance.
2. Run [`EmployeeDetails/CreateDatabase.sql`](EmployeeDetails/CreateDatabase.sql). It creates:
   - `EmployeeManagementDB`
   - `tbl_users (UserID, Username, Password)` — login/registration credentials
   - `Emp_details (EmpId, EmpName, EmpAge, EmpContact, EmpGender)` — employee records

## Configure the connection string

Edit `EmployeeDetails/App.config` and point `connString` at your SQL Server instance:

```xml
<connectionStrings>
  <add name="connString"
       connectionString="Data Source=.;Initial Catalog=EmployeeManagementDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

Replace `Data Source=.` with your instance name (e.g. `.\SQLEXPRESS`) if different.

## Running

1. Open `EmployeeDetails.sln` in Visual Studio.
2. Make sure the database from the step above exists and the connection string matches.
3. Press **F5**. The app starts at the Login form.
4. Register an account, log in, search/manage employees from the Dashboard.
