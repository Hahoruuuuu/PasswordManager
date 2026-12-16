var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var service = new Seif();

app.MapGet("/api/passwords", () => Results.Ok(service.GetAllMasked()));

app.MapGet("/api/passwords/{id}", (int id, string masterPassword) =>
{
    if (!service.CheckMaster(masterPassword)) return Results.StatusCode(403);
    var entry = service.GetDecrypted(id);
    return entry is null ? Results.NotFound() : Results.Ok(entry);
});

app.MapPost("/api/passwords", (NovZapis req) =>
{
    if (string.IsNullOrWhiteSpace(req.Site) || string.IsNullOrWhiteSpace(req.Password))
        return Results.BadRequest("Сайт и пароль не могут быть пустыми");
    var id = service.Add(req);
    return Results.Created($"/api/passwords/{id}", new { Id = id, req.Site, req.Login });
});

app.MapDelete("/api/passwords/{id}", (int id, string masterPassword) =>
{
    if (!service.CheckMaster(masterPassword)) return Results.StatusCode(403);
    return service.Delete(id) ? Results.NoContent() : Results.NotFound();
});

app.Run();