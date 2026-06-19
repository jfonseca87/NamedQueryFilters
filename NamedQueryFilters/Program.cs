using Microsoft.EntityFrameworkCore;
// Swagger/OpenAPI types are provided by Swashbuckle packages; keep registrations simple to avoid missing references

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var services = builder.Services;
var configuration = builder.Configuration;

services.AddDbContext<TestContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

services.AddEndpointsApiExplorer();
services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "NamedQueryFilters v1"));

// Get only non-deleted employees
app.MapGet("/employees", async (TestContext context) =>
{
    var employees = await context.Employees.ToListAsync();
    int total = employees.Count;
    return Results.Ok(new Response<IEnumerable<Employee>>(total, employees));
});

// Get all employees, including deleted ones
app.MapGet("/employees/all", async (TestContext context) =>
{
    var employees = await context.Employees.IgnoreQueryFilters(["NonDeleteUsers"] )
                                                       .ToListAsync();
    int total = employees.Count;
    return Results.Ok(new Response<IEnumerable<Employee>>(total, employees));
});

// Get only deleted employees
app.MapGet("/employees/deleted", async (TestContext context) =>
{
    var employees = await context.Employees.IgnoreQueryFilters(["NonDeleteUsers"])
                                                       .Where(e => e.IsDeleted)
                                                       .ToListAsync();
    int total = employees.Count;
    return Results.Ok(new Response<IEnumerable<Employee>>(total, employees));
});


app.Run();

public class TestContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Employee> Employees { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>().HasQueryFilter("NonDeleteUsers",p => !p.IsDeleted);
    }
}

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
}

public record Response<T>(int Total, T Data);