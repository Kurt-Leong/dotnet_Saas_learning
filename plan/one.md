# Day 1: Project Foundations 🚀

### 🎯 Learning Objectives
1. **ASP.NET Core Project Structure**: Understand the purpose of `Program.cs`, `appsettings.json`, and the `.csproj` file.
2. **Dependency Management**: Learn how to add NuGet packages via CLI (`dotnet add package`).
3. **API Lifecycle**: See how a basic `GET` request flows from the server to the client using the default `weatherforecast` example.
4. **Environment Verification**: Confirm that the .NET SDK and runtime are correctly configured on your machine.

### 🧠 Key Knowledge
- **Program.cs**: The entry point of your application. This is where services (like DB context, Auth, etc.) are registered and the HTTP request pipeline is configured.
- **Middleware**: The "pipes" your request goes through (e.g., `UseHttpsRedirection`, `MapOpenApi`). Order matters here!
- **NuGet**: The package manager for .NET. We installed **Entity Framework Core**, which is an ORM (Object-Relational Mapper) that lets us talk to a database using C# instead of raw SQL.
- **CLI over GUI**: Using commands like `dotnet build` and `dotnet run` provides a deeper understanding of the build process and is essential for CI/CD pipelines later.

### ✅ Today's Wins
- Project created and folder structure (`Models`, `Services`, `Data`) initialized.
- EF Core packages installed and ready for tomorrow's database work.
- Verified that the API is "alive" and responding to requests.
