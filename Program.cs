using System.Reflection.Metadata.Ecma335;
using TaskApp.Dtos;
using TaskApp.Services;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "FAÇA A GESTÃO DE SEUS PROCESSOS, SEJA MAIS EFICIENTE E PRODUTIVO.");



app.MapPost("/Task", (CreateTaskDto Cr) =>
{
    if (Cr == null)
        return Results.BadRequest();
    var Response = TaskService.AddTask(Cr);

    return Results.Created($"/Task/{Response.Id}", Response);
});

app.MapGet("/Tasks", (string? title) =>
{
    if (string.IsNullOrWhiteSpace(title))
    {
        var AllTaks = TaskService.GetAllTasks();

        if (!AllTaks.Any())
            return Results.NotFound();

        return Results.Ok(AllTaks);
     }
    var FilteredTasks = TaskService.TitleFilter(title);

    if (!FilteredTasks.Any())
        return Results.NotFound();

    return Results.Ok(FilteredTasks);        

});

app.MapGet("/Task/{id}", (Guid id) =>
{
    var response = TaskService.GetTask(id);

    if (response == null)
        return Results.NotFound();

    return Results.Ok(response);

});

app.MapPut("/Task/{id}", (Guid id, UpdateTaskDto update) =>
{
    if (update == null)
        return Results.BadRequest();

    var response = TaskService.UpdateTask(update, id);
    
    if (response == null)
        return Results.NotFound();

    return Results.Ok(response);

});

app.MapDelete("/Task/{id}", (Guid id) =>
{
    var response = TaskService.RemoveTask(id);

    if (response == false)
        return Results.NotFound();

    return Results.Ok();

});

app.Run();
