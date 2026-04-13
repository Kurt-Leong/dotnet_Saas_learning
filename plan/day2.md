# Day 2: First Real Customer API

### Learning Objectives
1. Build your first real business endpoint (`/customers`) instead of template/sample routes.
2. Understand model binding and validation basics for API input/output.
3. Add simple Create + Read operations to practice request/response flow.
4. Build confidence testing endpoints with `SalonBookingAPI.http`.

### Step-by-Step Plan
1. Clean up today\'s starting point.
   - Confirm the app builds: `dotnet build -nologo`.
   - Confirm the app runs: `dotnet run`.
   - Verify one existing endpoint works from `SalonBookingAPI.http`.

2. Prepare the Customer model for API usage.
   - Open `Models/Customer.cs`.
   - Ensure property names use PascalCase (`Id`, `Address`) for C# conventions.
   - Keep non-nullable strings initialized (or use `required` if you prefer).

3. Add in-memory data to move fast first.
   - In `Program.cs`, create a local list: `List<Customer> customers = new();`.
   - Seed 2-3 sample customers so GET has visible output.

4. Create your first real endpoint: GET `/customers`.
   - Map `app.MapGet("/customers", () => customers);`.
   - Run and test via `SalonBookingAPI.http`.
   - Expected result: JSON array of customer objects.

5. Add a second endpoint: POST `/customers`.
   - Map a POST endpoint that accepts `Customer` from request body.
   - Add simple validation checks (name/email/phone not empty).
   - Assign an Id for new items (max existing Id + 1).
   - Return `201 Created` with created payload.

6. Update your `.http` test file.
   - Add `GET /customers` request.
   - Add `POST /customers` request body example.
   - Re-run both requests and verify behavior.

7. Add one small error case.
   - Send an invalid POST body (for example empty name).
   - Confirm API returns `400 BadRequest`.

8. Reflect and document.
   - Write 3 short notes in this file:
     - What worked.
     - What was confusing.
     - What you want to learn on Day 3.

### Deliverables (End of Day 2)
- API supports `GET /customers` and `POST /customers`.
- `SalonBookingAPI.http` contains test requests for both endpoints.
- You can explain request flow from client -> endpoint -> response.

### Stretch Goal (Optional)
- Add `GET /customers/{id}` with `404 NotFound` when not found.

### HTTP vs HTTPS Cheat Sheet (Super Simple)
- HTTP: normal road, no lock. Fine for quick local testing.
- HTTPS: safe road, encrypted with a lock. Use this when you want secure traffic.
- Same API, different protocol. Your endpoints are the same idea, only the transport safety differs.

### Why You Saw the Redirect Warning
- `UseHttpsRedirection` tells the app: if request is HTTP, send it to HTTPS.
- Warning appears when app cannot determine the HTTPS port.
- Fix: run with the `https` launch profile, or ensure launch settings include an HTTPS URL.

### Commands for HTTPS Redirect Setup
1. Run app using HTTPS launch profile:
   - `dotnet run --launch-profile https`
2. If HTTPS certificate is not trusted yet (run once):
   - `dotnet dev-certs https --trust`
3. Test HTTPS endpoint directly:
   - `curl -i https://localhost:7175/weatherforecast`
4. Keep redirect middleware enabled in app:
   - `app.UseHttpsRedirection();`

### Practical Rule for This Project
1. Local learning speed: HTTP is okay.
2. Security practice: prefer HTTPS profile.
3. If redirect warning appears, check `Properties/launchSettings.json` first.

### Day 2 Reflection
- What worked: Testing the API from `SalonBookingAPI.http`, building the project, and routing for `/customers` and `/customers/{id}` all felt good.
- What was confusing: I am still confused about constructor usage and DTO stuff.
