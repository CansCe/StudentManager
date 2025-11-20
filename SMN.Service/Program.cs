using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using NHibernate;
using NHibernate.Driver;
using NHibernate.Dialect;
using SMN.Common.AutoMapper;
using System;
using SMN.NHibernate.Mappings;
using SMN.Service.Services;

using SMN.NHibernate.UnitOfWork;
using ProtoBuf.Grpc.Server;
using SMN.Common.IServices;
using Microsoft.Extensions.DependencyInjection;
using Grpc.AspNetCore.Web;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ISessionFactory>(provider =>
{
    // Get connection string from configuration
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    
    // If not found, try to build it from appsettings
    if (string.IsNullOrEmpty(connectionString))
    {
        // Build MySQL connection string explicitly
        var server = builder.Configuration["ConnectionStrings:Server"] ?? "127.0.0.1";
        var database = builder.Configuration["ConnectionStrings:Database"] ?? "student_management";
        var userId = builder.Configuration["ConnectionStrings:User Id"] ?? "root";
        var password = builder.Configuration["ConnectionStrings:Password"] ?? "Fercillia12#";
        var port = builder.Configuration["ConnectionStrings:Port"] ?? "3306";
        
        connectionString = $"Server={server};Database={database};User Id={userId};Password={password};Port={port};";
    }
    
    // Clean the connection string - remove any surrounding quotes or whitespace
    if (!string.IsNullOrEmpty(connectionString))
    {
        connectionString = connectionString.Trim();
        // Remove surrounding quotes if present
        if ((connectionString.StartsWith("\"") && connectionString.EndsWith("\"")) ||
            (connectionString.StartsWith("'") && connectionString.EndsWith("'")))
        {
            connectionString = connectionString.Substring(1, connectionString.Length - 2);
        }
    }
    
    // Ensure it's a MySQL connection string (not SQL Server)
    if (connectionString != null && (connectionString.Contains("trusted_connection", StringComparison.OrdinalIgnoreCase) || 
        connectionString.Contains("(localdb)", StringComparison.OrdinalIgnoreCase)))
    {
        // Override with MySQL connection string
        connectionString = "Server=127.0.0.1;Database=student_management;User Id=root;Password=Fercillia12#;Port=3306;";
        System.Console.WriteLine("WARNING: SQL Server connection string detected. Using MySQL connection string instead.");
    }
    
    if (string.IsNullOrEmpty(connectionString))
    {
        throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
    }
    
    // Log the connection string being used (without password)
    var connectionStringForLog = connectionString.Replace("Password=", "Password=***");
    System.Console.WriteLine($"Using Connection String: {connectionStringForLog}");

    try
    {
        // Ensure MySql.Data assembly is loaded
        var mysqlAssembly = typeof(MySql.Data.MySqlClient.MySqlConnection).Assembly;
        System.Console.WriteLine($"MySql.Data assembly loaded: {mysqlAssembly.FullName}");
        
        // Convert connection string format if needed
        // MySQLConfiguration.Standard expects: Server=...;Database=...;User Id=...;Password=...;Port=...
        // This format should work, but let's ensure it's correct
        
        return Fluently.Configure()
            .Database(MySQLConfiguration.Standard
                .ConnectionString(connectionString)
                .Driver<MySqlDataDriver>()
                .Dialect<MySQL8Dialect>()
                .ShowSql()
            )
            .Mappings(m =>
            {
                m.FluentMappings.AddFromAssemblyOf<StudentMap>();
            })
            .ExposeConfiguration(cfg =>
            {
                cfg.SetProperty(NHibernate.Cfg.Environment.CommandTimeout, "30");
                // Explicitly set the driver class
                cfg.SetProperty(NHibernate.Cfg.Environment.ConnectionDriver, typeof(MySqlDataDriver).AssemblyQualifiedName);
                cfg.SetProperty(NHibernate.Cfg.Environment.Dialect, typeof(MySQL8Dialect).AssemblyQualifiedName);
            })
            .BuildSessionFactory();
    }
    catch (FluentConfigurationException ex)
    {
        var errorDetails = new System.Text.StringBuilder();
        errorDetails.AppendLine($"FluentNHibernate Configuration Error:");
        errorDetails.AppendLine($"Message: {ex.Message}");
        
        if (ex.InnerException != null)
        {
            errorDetails.AppendLine($"Inner Exception: {ex.InnerException.GetType().Name} - {ex.InnerException.Message}");
        }
        
        if (ex.PotentialReasons != null && ex.PotentialReasons.Count > 0)
        {
            errorDetails.AppendLine("Potential Reasons:");
            foreach (var reason in ex.PotentialReasons)
            {
                errorDetails.AppendLine($"  - {reason}");
            }
        }
        
        var connectionStringPreview = connectionString != null && connectionString.Length > 50 
            ? connectionString.Substring(0, 50) + "..." 
            : connectionString ?? "null";
        errorDetails.AppendLine($"Connection String: {connectionStringPreview}");
        
        throw new InvalidOperationException(errorDetails.ToString(), ex);
    }
    catch (Exception ex)
    {
        var connectionStringPreview = connectionString != null && connectionString.Length > 50 
            ? connectionString.Substring(0, 50) + "..." 
            : connectionString ?? "null";
        throw new InvalidOperationException($"Failed to create NHibernate SessionFactory. Connection String: {connectionStringPreview}. Error: {ex.Message}", ex);
    }
});

// Inject ISession
builder.Services.AddScoped(factory =>
{
    var sessionFactory = factory.GetRequiredService<ISessionFactory>();
    return sessionFactory.OpenSession();
});

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddAutoMapper(typeof(AutoMapperProfile).Assembly);


builder.Services.AddScoped<ITeacherGrpcService, TeacherGrpcService>();
builder.Services.AddScoped<IClassGrpcService, ClassGrpcService>();
builder.Services.AddScoped<IStudentGrpcService, StudentGrpcService>();

// Add services to the container.

builder.Services.AddGrpc();
builder.Services.AddCodeFirstGrpc();
builder.Services.AddGrpcReflection();
 
var app = builder.Build();

app.UseGrpcWeb(new GrpcWebOptions { DefaultEnabled = true });

app.MapGrpcService<StudentGrpcService>().EnableGrpcWeb();
app.MapGrpcService<TeacherGrpcService>().EnableGrpcWeb();
app.MapGrpcService<ClassGrpcService>().EnableGrpcWeb();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();

