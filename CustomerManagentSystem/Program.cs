using Microsoft.EntityFrameworkCore;
using CustomerManagementSystem.Data;
using CustomerManagementSystem.Repository.Defination;
using CustomerManagementSystem.Repository.Implementation;
using CustomerManagementSystem.Service.Defination;
using CustomerManagementSystem.Service.Implementation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



//DbContext configuration
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Dependency Injection for Repository and Service
//builder.Services.AddScoped<CustomerManagementSystem.Repository.Defination.ICustomerRepository, CustomerManagementSystem.Repository.Implementation.CustomerRepository>();
//builder.Services.AddScoped<CustomerManagementSystem.Service.Defination.ICustomerService, CustomerManagementSystem.Service.Implementation.CustomerService>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

var app = builder.Build();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
