var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var employees = new[]
{
    new { Id = 1, Name = "Alice Martin",   Department = "Engineering", Salary = 75000 },
    new { Id = 2, Name = "Bob Dupont",     Department = "HR",          Salary = 55000 },
    new { Id = 3, Name = "Clara Bernard",  Department = "Finance",     Salary = 62000 },
};

app.MapGet("/", () => "HR API is running ✅");
app.MapGet("/employees", () => employees);
app.MapGet("/employees/{id}", (int id) =>
    employees.FirstOrDefault(e => e.Id == id) is { } emp
        ? Results.Ok(emp)
        : Results.NotFound());

app.Run();