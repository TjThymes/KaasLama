using KaasLamaBackend.Data;
using KaasLamaBackend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Connection string for the database, Stored in secrets
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
#region Database & Identity Configuration

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<UserInfo, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

#endregion

// ------------------------------------------------//

#region Services and Repositories Configuration
#endregion


// -----------------------------------------------//

#region App Pipeline Configuration
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseAuthentication();

app.MapControllers();
// check connectionstring and Run App
//Console.WriteLine(builder.Configuration.GetConnectionString("DefaultConnection"));
app.Run();
// Testing changes for Workflow
#endregion