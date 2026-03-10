using FastEndpoints;
using FastEndpoints.Swagger;

var builder = WebApplication.CreateBuilder(args);

// Add FastEndpoints
builder.Services.AddFastEndpoints(x => x.IncludeAbstractValidators = true);

// Add Swagger
builder.Services.SwaggerDocument(o =>
{
    o.DocumentSettings = s =>
    {
        s.Title = "Product Search API";
        s.Version = "v1";
        s.Description = "Interview Challenge - Product Search API";
    };
});

// Add CORS for development (allows frontend to call API)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

var app = builder.Build();

// Enable CORS
app.UseCors("AllowAll");

// Use FastEndpoints
app.UseFastEndpoints();

// Enable Swagger in development
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerGen();
}

app.Run();
