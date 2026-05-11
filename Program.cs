using System.ComponentModel.DataAnnotations;
using AddValidationRepro;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents();

// First call. ValidationsGenerator emits ValidatableInfoResolver.g.cs for this site.
builder.Services.AddValidation();

// Second call triggers the bug. The generator's incremental pipeline produces one
// Emit invocation per AddValidation call site (addValidation is
// IncrementalValuesProvider, then .Combine(validatableTypes) which is the only
// .Collect()ed input). Each Emit calls
// context.AddSource("ValidatableInfoResolver.g.cs", ...). The second attempt throws
// ArgumentException (hintName must be unique), and CSC : warning CS8785 fires.
builder.Services.AddValidation();

var app = builder.Build();

app.MapGet("/", () => new RazorComponentResult<Form>());

app.MapPost("/widgets", ([FromForm] Widget widget) => Results.Ok(widget))
    .DisableAntiforgery();

app.Run();

public sealed record Widget([property: Required, MaxLength(100)] string Name);
