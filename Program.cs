using _1STRouting.Model;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
#region MapGet Example
app.MapGet("/map1", () => "In map 1");

app.MapGet("/map2", () => "In Map 2");

app.MapGet("/", () => "Hello World");
#endregion
#region MapPost Example
app.MapPost("/submit", async context =>
{
    await context.Response.WriteAsync("Post requiest received!");
});
app.MapPost("/NewSubmit", () =>
{
    return Results.Ok("Post request received!");
});
app.MapPost("/AddStudent", (Student student) =>
{
    return Results.Ok($"Student added:{student.UserName},Id:{student.Id}");
});
#endregion
#region MapPut Exapmle
app.MapPut("/student/{id}", (int id, Student student) =>
{
    return Results.Ok($"Update student {id} -> New Name:{student.UserName},Id:{student.Id}");
});
#endregion

#region MapDelete Example
app.MapDelete("/student/{id}", (int id) =>
{
    return Results.Ok($"Student with Id        {id} deleted successfully!");
});
#endregion
app.Run();