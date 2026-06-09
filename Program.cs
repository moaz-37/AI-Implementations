using AIIntegeration.Agents;
using AIIntegeration.Models;
using AIIntegeration.Services;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

namespace AIIntegeration
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.Configure<AISettings>(
                builder.Configuration.GetSection("AI"));

            var openAiClient = new OpenAIClient(
                new ApiKeyCredential(builder.Configuration.GetSection("AI")["ApiKey"]),
                new OpenAIClientOptions { Endpoint = new Uri("https://models.github.ai/inference") }
                );
            builder.Services.AddSingleton(openAiClient);
            builder.Services.AddScoped<ChatService>();
            builder.Services.AddScoped<VisionService>();
            builder.Services.AddScoped<SmartEmailAgent>();

            builder.Services.AddSingleton<IChatClient>(sp =>
              new ChatClientBuilder(
                    openAiClient.GetChatClient(builder.Configuration[key: "AI:Model"])
                    .AsIChatClient()).UseFunctionInvocation().Build());

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
