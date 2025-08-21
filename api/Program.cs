using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// In-memory storage
var users = new ConcurrentDictionary<Guid, User>();

// CRUD Endpoints
app.MapGet("/api/users", () => users.Values);

app.MapPost("/api/users", (CreateUserRequest req) => {
    var user = new User(Guid.NewGuid(), req.Email, req.Name);
    users[user.Id] = user;
    return Results.Created($"/api/users/{user.Id}", user);
});

app.MapPut("/api/users/{id}", (Guid id, CreateUserRequest req) => {
    if (!users.ContainsKey(id)) return Results.NotFound();
    var updated = new User(id, req.Email, req.Name);
    users[id] = updated;
    return Results.Ok(updated);
});

app.MapDelete("/api/users/{id}", (Guid id) => {
    return users.TryRemove(id, out _) ? Results.NoContent() : Results.NotFound();
});

app.Run();

public record User(Guid Id, string Email, string Name);
public record CreateUserRequest(string Email, string Name);
