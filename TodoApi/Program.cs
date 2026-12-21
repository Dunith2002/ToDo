using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Oracle.EntityFrameworkCore.Infrastructure;
using TodoApi.Constants;
using TodoApi.Data;
using TodoApi.Exceptions.CustomExceptions;
using TodoApi.Middleware;
using TodoApi.Models;
using TodoApi.Repositories;
using TodoApi.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseOracle(
        builder.Configuration.GetConnectionString("OracleConnection"),
        oracle => oracle.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19)));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});


builder.Services.AddControllers()
    
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

            var response = new ErrorDetails
            {
                ResponseCode = StatusCodes.Status400BadRequest,
                Message = AppMessages.Errors.ValidationError,
                ErrorReason = "VALIDATION_ERROR",
                Details = context.HttpContext.Request.Path,
                Timestamp = DateTime.UtcNow,
                ValidationErrors = errors
            };

            return new BadRequestObjectResult(response);
        };
    });


builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_1;
});


builder.Services.AddScoped<ITodoRepository, TodoRepository>();
builder.Services.AddScoped<ITodoCommentRepository, TodoCommentRepository>();   // NEW
builder.Services.AddScoped<ITodoService, TodoService>();
builder.Services.AddScoped<ITodoCommentService, TodoCommentService>();         // NEW

var app = builder.Build();

app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "ToDo.API v1"));
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.MapFallback(context => throw new UrlNotFoundException(context.Request.Path));

app.Run();