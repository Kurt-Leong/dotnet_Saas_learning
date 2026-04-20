# Day 3: First Migration and Database Creation

### Learning Objectives
1. Understand what EF Core migrations do and why they are needed.
2. Create the first migration from your current model state.
3. Create the local database using the migration.
4. Verify application startup can connect to the database.

### Step-by-Step Plan
1. Confirm EF Core tooling is ready.
   - Run `dotnet --info` to confirm SDK is available.
   - Run `dotnet tool list -g` and check whether `dotnet-ef` is installed.
   - If missing, install it: `dotnet tool install --global dotnet-ef`.

2. Verify database connection string.
   - Open `appsettings.Development.json`.
   - Ensure `ConnectionStrings` has a valid local SQL Server connection string.
   - Confirm the database name is specific to this project (for example `SalonBookingDb`).

3. Register DbContext in the app.
   - Open `Program.cs`.
   - Add DbContext registration in services (for SQL Server provider).
   - Verify your DbContext class includes `DbSet<Customer>`.

4. Create first migration.
   - Run: `dotnet ef migrations add InitialCreate`.
   - Confirm a new `Migrations/` folder is created.
   - Review generated migration files to understand table creation steps.

5. Apply migration to create database.
   - Run: `dotnet ef database update`.
   - Confirm command completes without errors.
   - Verify database and tables were created in SQL Server.

6. Validate app still runs after DB wiring.
   - Run: `dotnet build -nologo`.
   - Run: `dotnet run`.
   - Confirm API starts cleanly and no database connection exceptions appear.

7. Optional quick verification endpoint.
   - Add a temporary endpoint that reads customer count from DbContext.
   - Call it once from `SalonBookingAPI.http`.
   - Remove it if you want to keep `Program.cs` clean.

8. Reflect and document.
   - Add 3 short notes at the end of this file:
     - What worked.
     - What was confusing.
     - What you want to improve on Day 4.

### Deliverables (End of Day 3)
- First EF migration created (`InitialCreate`).
- Local database created from migration.
- App builds and runs with DbContext configured.
- You can explain migration flow: model changes -> migration -> database update.

### Common Errors and Fast Fixes
1. Error: `No executable found matching command "dotnet-ef"`
   - Fix: install tool with `dotnet tool install --global dotnet-ef`.

2. Error: `Unable to create an object of type 'YourDbContext'`
   - Fix: verify DbContext constructor and `AddDbContext` registration match.

3. Error: SQL login or connection failure
   - Fix: verify local SQL Server is running and connection string is correct.

4. Error: migration command succeeds but app fails at runtime
   - Fix: confirm `appsettings.Development.json` is loaded and key names are correct.

### Commands Cheat Sheet
1. `dotnet tool list -g`
2. `dotnet ef migrations add InitialCreate`
3. `dotnet ef database update`
4. `dotnet build -nologo`
5. `dotnet run`

### Day 3 Reflection
- What worked: I created `SalonBookingDbContext`, registered it in `Program.cs`, generated the first migration (`InitialCreate`), and configured SQL Express connection string successfully.
- What was confusing: LocalDB vs SQL Express setup and service/instance troubleshooting took time; also runtime port conflict (`localhost:5047` already in use) interrupted `dotnet run` validation.
- What I want to improve on Day 4: Use one data source consistently (move customer endpoints from in-memory list toward DbContext usage), and become more confident with SQL service checks and endpoint verification flow.
