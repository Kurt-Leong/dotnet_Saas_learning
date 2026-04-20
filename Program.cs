using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<SalonBookingDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
List<Customer> customers = new()
{
    new Customer
    {
        Id = 1,
        CustomerName = "John Doe",
        Email = "john.doe@example.com",
        PhoneNumber = "123-456-7890",
        Address = "123 Main St, Anytown, USA"       
    },
    new Customer
    {
        Id = 2,
        CustomerName = "Jane Smith",
        Email = "jane.smith@example.com",
        PhoneNumber = "987-654-3210",
        Address = "456 Elm St, Othertown, USA"
    },
    new Customer
    {
        Id = 3,
        CustomerName = "Alice Johnson",
        Email = "alice.johnson@example.com",
        PhoneNumber = "555-123-4567",
        Address = "789 Oak St, Sometown, USA"
    },
};
   
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");


app.MapGet("/customers", () =>
{
    return customers;
}).WithName("GetCustomers");

app.MapPost("/customers", (CreateCustomerDto dto) =>
{
    // add validation CustomerName, Email, PhoneNumber, Address are not empty
        if (string.IsNullOrWhiteSpace(dto.CustomerName) ||
            string.IsNullOrWhiteSpace(dto.Email) ||
            string.IsNullOrWhiteSpace(dto.PhoneNumber) ||
            string.IsNullOrWhiteSpace(dto.Address))
        {
            return Results.BadRequest("CustomerName, Email, PhoneNumber, and Address are required.");
        }
     // assign Id to customer with Max Id + 1, if list is empty, assign Id to 1
    //  if (customers.Count == 0)
    // {
    //     customer.Id = 1;    
    // }
    // else  
    // {
    //     customer.Id = customers.Max(c => c.Id) + 1;
    // }   
    var customer = new Customer
    {
        CustomerName = dto.CustomerName,
        Email = dto.Email,
        PhoneNumber = dto.PhoneNumber,
        Address = dto.Address
    };
    customer.Id = customers.Count == 0 ? 1 : customers.Max(c => c.Id) + 1;
    customers.Add(customer);
    return Results.Created($"/customers/{customer.Id}", customer);
}).WithName("CreateCustomer");

app.MapGet("/customers/{id}",(int id)=>
{
    var customer = customers.FirstOrDefault(c => c.Id == id);
    if (customer == null)
    {
        return Results.NotFound();
    }
    return Results.Ok(customer);
}).WithName("GetCustomerById");


app.MapGet("/debug/customer-count", async (SalonBookingDbContext db) =>
{
    var count = await db.Customers.CountAsync();
    return Results.Ok(new { customerCount = count });
}).WithName("DebugCustomerCount");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
