using Telegram.Bot;
using TgClient;

var builder = Host.CreateApplicationBuilder(args);
var botToken = builder.Configuration["TELEGRAM_BOT_TOKEN"];
if (string.IsNullOrEmpty(botToken))
    throw new InvalidOperationException("Telegram BotToken не найден в конфигурации.");
builder.AddServiceDefaults();
builder.Services.AddSingleton<ITelegramBotClient>(new TelegramBotClient(botToken));
builder.Services.AddSingleton<TokenProvider>();
builder.Services.AddHttpClient("TelegramApi", client =>
{
    client.BaseAddress = new Uri("http://api");
});

// Регистрация TelegramBotService как фонового сервиса
builder.Services.AddHostedService<Worker>();

var host = builder.Build();

host.Run();