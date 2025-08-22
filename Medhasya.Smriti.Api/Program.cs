using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;
using MediatR;
using Medhasya.Smriti.Application.Users.Queries;
using Medhasya.Smriti.Infrastructure.Persistence; // <-- Add this
using System.Reflection;
using Medhasya.Smriti.Api.Swagger;
using Microsoft.AspNetCore.Mvc;
using Medhasya.Smriti.Api; // <-- Add this for filter
using Medhasya.Smriti.Api.Formatters; // <-- Add this for custom formatter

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

// Register MediatR (v11 syntax)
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
