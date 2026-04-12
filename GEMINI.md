🎯 Overall Goal
Build and deploy a Salon Booking SaaS API (ASP.NET Core + Azure) with Clean Architecture, JWT Auth, and production-ready practices.

📅 Day-by-Day Roadmap

---

### 🟢 Week 1: Project Setup & Core Structure
*Goal: A running API with a connected database and the first entity.*

- **Day 1**: Environment setup, Project creation, Folder structure (`/Models`, `/Services`, etc.), Install EF Core packages. (✅ Completed)
- **Day 2**: Create `Customer` Model, `DbContext` setup, and Local SQL Server configuration.
- **Day 3**: Run first Migration and Create the Database. Test connection.
- **Day 4**: Implement `Staff` and `Booking` models with basic relationships.
- **Day 5**: Create `CustomerService` and your first Controller endpoint: `GET /customers`.
- **Day 6**: Seed the database with dummy data for testing.
- **Day 7**: Weekly Review: Ensure the API runs and the DB connection is stable.

---

### 🟢 Week 2: CRUD & Relationships
*Goal: Full business logic for Customers and Bookings.*

- **Day 8**: Complete `Customer` CRUD (POST, PUT, DELETE).
- **Day 9**: Implement `Staff` CRUD.
- **Day 10**: Implement `Booking` CRUD (Basic creation).
- **Day 11**: Complex Bookings: Link Customer and Staff to a Booking via IDs.
- **Day 12**: Introduction to DTOs (Data Transfer Objects) to hide raw database entities.
- **Day 13**: Basic Input Validation using `[Required]`, `[StringLength]`, etc.
- **Day 14**: Weekly Review: Test all CRUD operations via Swagger/HTTP file.

---

### 🟢 Week 3: Authentication (The Core Security)
*Goal: Secure the API so only registered users can access it.*

- **Day 15**: Identity Setup: Create `ApplicationUser` and configure Identity in `Program.cs`.
- **Day 16**: Implement User Registration endpoint.
- **Day 17**: JWT Theory: Learn how tokens work. Setup JWT configuration in `appsettings.json`.
- **Day 18**: Implement Login endpoint and Token Generation logic.
- **Day 19**: Protect endpoints using the `[Authorize]` attribute.
- **Day 20**: Role-based Authorization: Create "Admin" and "Staff" roles.
- **Day 21**: Weekly Review: Ensure tokens are required for sensitive data.

---

### 🟢 Week 4: Production Practices
*Goal: Moving from "it works" to "it's professional".*

- **Day 22**: Global Exception Handling: Create a Middleware to catch all errors.
- **Day 23**: Logging: Implement structured logging (built-in or Serilog) to track API hits.
- **Day 24**: Refactor: Ensure all business logic is in Services, not Controllers.
- **Day 25**: Introduction to Unit Testing: Setup an xUnit project.
- **Day 26**: Write Unit Tests for `CustomerService`.
- **Day 27**: Write Unit Tests for `BookingLogic`.
- **Day 28**: Weekly Review: Run all tests and check code cleanliness.

---

### 🟢 Week 5: Azure Deployment
*Goal: Put your API on the internet for the world to see.*

- **Day 29**: Azure Basics: Create an Azure account and Resource Group.
- **Day 30**: Provision an Azure SQL Database.
- **Day 31**: Provision an Azure App Service (Web App).
- **Day 32**: Deployment: Push code to Azure via GitHub Actions or VS Publish.
- **Day 33**: Configuration: Move secrets (DB strings) to Azure Key Vault or App Settings.
- **Day 34**: Post-Deployment testing: Verify the live URL works.
- **Day 35**: Weekly Review: Document the deployment process.

---

### 🟢 Week 6: Polish & "Senior Thinking"
*Goal: Add advanced features that impress employers.*

- **Day 36**: Feature Flags: Enable/Disable features without redeploying.
- **Day 37**: Pagination: Add `PageNumber` and `PageSize` to list endpoints.
- **Day 38**: Filtering & Searching: Allow users to search customers by name.
- **Day 39**: API Versioning: Learn how to handle `v1` and `v2`.
- **Day 40**: Performance: Use `.AsNoTracking()` and basic DB indexing.
- **Day 41**: Final Portfolio Polish: Clean up the README and GitHub repo.
- **Day 42**: **GRADUATION**: Share your live API link!

---

🚀 **How to work daily**
1. Pick ONE small goal.
2. Try yourself for 20 mins.
3. If stuck, use Gemini for guidance.
4. Finish with something working.

---

## Learning Session Protocol (Mandatory)

Use this protocol for all learning sessions in this repo.

### Trigger Commands
- `start learning of day X` (example: `start learning of day 2`)
- `next`

### Required Behavior
1. When user says `start learning of day X`:
	- Find the plan file for that day in `plan/`.
	- Preferred file name format: `dayX.md` (example: `plan/day2.md`).
	- If the plan file does not exist, create it with step-by-step tasks for that day.
	- Start the session at Step 1 and only show Step 1 guidance.

2. When user says `next`:
	- Move to the next step in the current day plan.
	- Return only the next step guidance.
	- Keep steps sequential and do not skip.

3. Guidance mode only:
	- Do not write code for the user unless explicitly requested.
	- Provide prompts, hints, checks, and expected outcomes.
	- Encourage user to implement each step manually.

4. Step response format:
	- `Day X - Step N: <title>`
	- `Goal:` one sentence
	- `Do this:` 2-5 concrete actions
	- `Success check:` how user knows the step is done
	- `If stuck:` one hint
	- `Simple example:` include one beginner-friendly mini example for that step

5. Progress tracking rules:
	- Maintain current `day` and `step` in session context.
	- If user switches day, reset step to 1 for that new day.
	- If user says `next` before starting a day, ask them to start with `start learning of day X`.


