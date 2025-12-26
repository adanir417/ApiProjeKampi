using ApiProjeKampi.WebApi.Context;
using ApiProjeKampi.WebApi.Entities;
using ApiProjeKampi.WebApi.ValidationRules;
using FluentValidation;
using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(
    options =>
      options.ShouldInclude = operation => operation.HttpMethod != null
    );

// Add services to the container.
builder.Services.AddScoped<IValidator<Product>, ProductValidator>();
builder.Services.AddControllers();
builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());

// Register
builder.Services.AddDbContext<ApiContext>(
    options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("SqlServer")
        )
    );

// With sensetive data logging.
//builder.Services.AddDbContext<ApiContext>(opt => {
//    opt.EnableSensitiveDataLogging();
//});




var app = builder.Build();

/*
// https://localhost:7085/openapi/v1.json
// https://localhost:7085/weatherforecast/
// https://localhost:7085/swagger/index.html
*/

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    //app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json","v1"));
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

//app.UseWhen(
//    //context => !context.Request.Path.StartsWithSegments("/openapi") &&
//    //           !context.Request.Path.StartsWithSegments("/scalar") &&
//    //           !context.Request.Path.StartsWithSegments("/scalar/v1") &&
//    //           !context.Request.Path.StartsWithSegments("/swagger"),

//    context => !context.Request.Path.StartsWithSegments("/openapi") &&
//               !context.Request.Path.StartsWithSegments("/openapi/") &&
//               !context.Request.Path.StartsWithSegments("/openapi/v1.json") &&
//               !context.Request.Path.StartsWithSegments("/scalar") &&
//               !context.Request.Path.StartsWithSegments("/scalar/") &&
//               !context.Request.Path.StartsWithSegments("/scalar/v1"),

//    appBuilder =>
//    {
//        appBuilder.UseExceptionHandler("/error");
//    }
//);


app.Run();
