var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

var employees = new List<Employee>();

app.MapGet("/health", () => "OK");

app.MapGet("/employees", () => employees);

app.MapGet("/employees/{id}", (int id) =>
{
    var emp = employees.FirstOrDefault(x => x.Id == id);
    return emp is not null ? Results.Ok(emp) : Results.NotFound();
});

app.MapPost("/employees", (Employee emp) =>
{
    employees.Add(emp);
    return Results.Ok(emp);
});

app.MapDelete("/employees/{id}", (int id) =>
{
    var emp = employees.FirstOrDefault(x => x.Id == id);
    if (emp is null) return Results.NotFound();

    employees.Remove(emp);
    return Results.Ok();
});

app.Run();

record Employee(int Id, string Name, string Department);