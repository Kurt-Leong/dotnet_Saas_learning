# Day 4: Move Endpoints to EF Core (Use DbContext for Customers)

### Learning Objectives
1. Replace the in-memory `customers` list with EF Core-backed endpoints.
2. Add simple seeding or migrate existing sample data into the database.
3. Make customer endpoints async and use `SalonBookingDbContext` for CRUD.
4. Add basic validation, error handling, and minimal integration checks.
5. Commit changes and document what was done.

### Step-by-Step Plan
1. Create a backup of current `Program.cs` or commit current changes.
   - `git add Program.cs` then `git commit -m "WIP: program endpoints using in-memory list"`

2. Update the model / DbContext if needed.
   - Verify `Models/Customer.cs` contains required properties.
   - Verify `Data/SalonBookingDbContext.cs` exposes `DbSet<Customer> Customers`.

3. Replace in-memory `customers` with DbContext usage.
   - Remove the `List<Customer> customers = ...` sample data from `Program.cs`.
   - Update endpoints to accept `SalonBookingDbContext db` (DI) and use EF Core async methods:
     - `app.MapGet("/customers", async (SalonBookingDbContext db) => await db.Customers.ToListAsync())`
     - `app.MapPost("/customers", async (CreateCustomerDto dto, SalonBookingDbContext db) => { ... await db.SaveChangesAsync(); })`
     - `app.MapGet("/customers/{id}", async (int id, SalonBookingDbContext db) => await db.Customers.FindAsync(id) ... )`

4. Seed initial data (optional)
   - Add a small seeding helper invoked at startup when database is empty:
     - `using var scope = app.Services.CreateScope(); var db = scope.ServiceProvider.GetRequiredService<SalonBookingDbContext>(); if (!db.Customers.Any()) { db.Customers.AddRange(...); await db.SaveChangesAsync(); }`

5. Make endpoints resilient and async
   - Validate DTO fields as before; return `Results.BadRequest` for invalid input.
   - Use `CreatedAtRoute` pattern by returning `Results.Created($"/customers/{customer.Id}", customer)` after SaveChangesAsync.

6. Run and verify
   - `dotnet build` and `dotnet run`
   - Call the endpoints (use `SalonBookingAPI.http` or `curl`) to verify behavior.
   - If you seeded data, confirm `GET /customers` returns rows from DB.

7. Commit changes
   - `git add Program.cs Data/ Migrations/` (if migrations were added) and commit with a meaningful message.

8. Document Day 4
   - At the bottom of this file write 3 short notes:
     - What worked.
     - What was confusing.
     - Next steps (Day 5).

### Commands Cheat Sheet
- `dotnet ef migrations add UseCustomersDb` (if model changes)
- `dotnet ef database update`
- `dotnet build`
- `dotnet run`

### Deliverables (End of Day 4)
- `Program.cs` endpoints use `SalonBookingDbContext` (async EF Core calls).
- Seeded or migrated sample customer data in the local DB.
- App builds and endpoints return expected results.

---

### Day 4 Reflection (fill after completing)
- What worked:

- What was confusing:

- Next steps for Day 5:
