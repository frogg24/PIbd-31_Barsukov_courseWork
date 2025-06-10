using Telegram.Bot;
using TgBot;
using Microsoft.Extensions.DependencyInjection;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddSingleton<ITelegramBotClient>(new TelegramBotClient(builder.Configuration["TOKEN"]));
builder.Services.AddHttpClient("api", client =>
{
    client.BaseAddress = new Uri("http://localhost:5110/");
}); 


var host = builder.Build();
host.Run();
