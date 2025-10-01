using ElectricalStoreAPI.Data;
using ElectricalStoreAPI.Repostiers;
using ElectricalStoreAPI.Repostiers.Base;
using ElectricalStoreAPI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Scalar.AspNetCore;
using AutoMapper;
using ElectricalStoreAPI.Services.Base;

var builder = WebApplication.CreateBuilder( args );

// Add services to the container.

builder.Services.AddControllers();


// Register Db Context
builder.Services.AddDbContext<AppDbContext>( options =>
    options.UseSqlServer( builder.Configuration.GetConnectionString( "DefaultConnection" ) ) );


// Register Repositories and Services
builder.Services.AddScoped( typeof( IMainRepoistory<> ), typeof( MainRepoistory<> ) );
builder.Services.AddScoped<IUnitOfWork,UnitOfWork>();


builder.Services.AddScoped<IProductService , ProductService>();

// AutoMapper
builder.Services.AddAutoMapper( cfg => cfg.AddProfile<MappingProfile>() );


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Add Scalar
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
