using Grpc.Net.Client;
using Grpc.Net.Client.Web;
using ProtoBuf.Grpc.Client;
using SMN.Common.IServices;

namespace SMN
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            string grpcUrl = builder.Configuration.GetSection("GrpcServer")["Url"] ?? throw new InvalidOperationException("Cannot find gRPC URL!");
            builder.Services.AddAntDesign();

            // Add services to the container.
            builder.Services.AddRazorPages();
            builder.Services.AddServerSideBlazor();

            builder.Services.AddSingleton(serviceProvider =>
            {
                var httpHandler = new GrpcWebHandler(GrpcWebMode.GrpcWeb, new HttpClientHandler());
                return GrpcChannel.ForAddress(grpcUrl, new GrpcChannelOptions { HttpHandler = httpHandler });
            });

            builder.Services.AddSingleton<IStudentGrpcService>(serviceProvider =>
            {
                var channel = serviceProvider.GetRequiredService<GrpcChannel>();
                return channel.CreateGrpcService<IStudentGrpcService>();
            });

            builder.Services.AddSingleton<IClassGrpcService>(serviceProvider =>
            {
                var channel = serviceProvider.GetRequiredService<GrpcChannel>();
                return channel.CreateGrpcService<IClassGrpcService>();
            });

            builder.Services.AddSingleton<ITeacherGrpcService>(serviceProvider =>
            {
                var channel = serviceProvider.GetRequiredService<GrpcChannel>();
                return channel.CreateGrpcService<ITeacherGrpcService>();
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseRouting();

            // Map Blazor Hub - this is critical for button clicks to work
            app.MapBlazorHub();
            app.MapFallbackToPage("/_Host");

            // Log the URLs for debugging
            if (app.Environment.IsDevelopment())
            {
                var logger = app.Services.GetRequiredService<ILogger<Program>>();
                var urls = string.Join(", ", app.Urls);
                logger.LogInformation("Application running on: {Urls}", urls);
                logger.LogInformation("Blazor Hub should be available at: {BaseUrl}/b_blazor",
                    app.Urls.FirstOrDefault() ?? "https://localhost:7219");
            }

            app.Run();
        }
    }
}
