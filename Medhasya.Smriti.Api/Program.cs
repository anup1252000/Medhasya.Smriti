using Medhasya.Smriti.Api;
using Medhasya.Smriti.Api.Formatters;
using Medhasya.Smriti.Api.Swagger;
using Medhasya.Smriti.Application.Users.Queries;
using Medhasya.Smriti.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web;
using System.Reflection;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Medhasya.Smriti.Api.IntegrationTest")]

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

// Register infrastructure/data/repositories
builder.Services.AddPersistenceServices(builder.Configuration);

builder.Services.AddControllers(options =>
{
    // Insert SafeMessagePackOutputFormatter instead of default
    options.OutputFormatters.Insert(0, new SafeMessagePackOutputFormatter());
    options.InputFormatters.Insert(0, new MessagePack.AspNetCoreMvcFormatter.MessagePackInputFormatter());
    options.Filters.Add(new ForceProblemDetailsJsonContentTypeFilter());
})
.ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(e => e.Value?.Errors.Count > 0)
            .SelectMany(x => x.Value!.Errors)
            .Select(x => x.ErrorMessage)
            .ToList();

        return new BadRequestObjectResult(new { error = string.Join(", ", errors) });
    };
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add Swagger/OpenAPI support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
    options.OperationFilter<MessagePackContentTypeOperationFilter>();
});

// Register MediatR handlers from Application assembly
builder.Services.AddMediatR(typeof(GetUserByIdQuery).Assembly);

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
