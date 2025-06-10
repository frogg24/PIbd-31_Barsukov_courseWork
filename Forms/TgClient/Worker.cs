using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Contracts.BindingModels;
using Contracts.ViewModels;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace TgClient
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly ITelegramBotClient _botClient;
        private readonly HttpClient _httpClient;

        public Worker(ILogger<Worker> logger, ITelegramBotClient botClient, HttpClient httpClient)
        {
            _logger = logger;
            _botClient = botClient;
            _httpClient = httpClient;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _botClient.StartReceiving(
                updateHandler: HandleUpdateAsync,
                errorHandler: HandlePollingErrorAsync,
                cancellationToken: stoppingToken);

            _logger.LogInformation("Telegram bot started");
        }

        private async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
        {
            if (update.Message is not { } message || message.Text is not { } text)
                return;

            var chatId = message.Chat.Id;

            try
            {
                if (text.StartsWith("/schedule"))
                {
                    var day = text.Split(' ')[1];
                    var roomId = Convert.ToInt32(text.Split(' ')[2]);
                    var schedule = await GetSchedule(day, roomId);
                    await botClient.SendMessage(chatId, schedule, cancellationToken: cancellationToken);
                }
                //else if (text.StartsWith("/freeRoom"))
                //{
                //    var parts = text.Split(' ');
                //    var room = parts[1];
                //    var day = parts[2];
                //    var freePairs = await GetFreePairs(room, day);
                //    await botClient.SendMessage(chatId, freePairs, cancellationToken: cancellationToken);
                //}
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing command");
                await botClient.SendMessage(chatId, "Ошибка обработки запроса", cancellationToken: cancellationToken);
            }
        }

        private async Task<string> GetSchedule(string dayOfWeek, int roomId)
        {
            var response = await _httpClient.GetAsync($"api/Lesson/GetList?Day={Uri.EscapeDataString(dayOfWeek)}&roomId={roomId}");

            if (!response.IsSuccessStatusCode)
            {
                return "Ошибка получения расписания";
            }

            var content = await response.Content.ReadAsStringAsync();
            var lessons = JsonConvert.DeserializeObject<List<LessonViewModel>>(content);

            return FormatSchedule(lessons);
        }

        //private async Task<string> GetFreePairs(string room, string dayOfWeek)
        //{
        //    // Получаем все занятия в аудитории в указанный день
        //    var response = await _httpClient.GetAsync(
        //        $"api/Lesson/GetList?room={Uri.EscapeDataString(room)}&dayOfWeek={Uri.EscapeDataString(dayOfWeek)}");

        //    if (!response.IsSuccessStatusCode)
        //        return "Ошибка проверки аудитории";

        //    var content = await response.Content.ReadAsStringAsync();
        //    var occupiedPairs = JsonConvert.DeserializeObject<List<LessonModel>>(content)
        //        .Select(l => l.PairNumber)
        //        .ToList();

        //    // Все возможные пары (предположим что их 8)
        //    var allPairs = Enumerable.Range(1, 8).ToList();
        //    var freePairs = allPairs.Except(occupiedPairs);

        //    return freePairs.Any()
        //        ? $"Свободные пары в {room} в {dayOfWeek}: {string.Join(", ", freePairs)}"
        //        : $"Все пары в {room} заняты в {dayOfWeek}";
        //}

        private string FormatSchedule(List<LessonViewModel> lessons)
        {
            if (lessons == null || !lessons.Any())
                return "Расписание пусто";

            return $"Расписание на {lessons[0].Day}:\n" +
                   string.Join("\n", lessons.Select(l =>
                       $"Пара {l.Time}: {l.SubjectTitle} ({l.RoomNumber})"));
        }

        private Task HandlePollingErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
        {
            var errorMessage = exception switch
            {
                ApiRequestException apiException => $"Telegram API Error:\n[{apiException.ErrorCode}]\n{apiException.Message}",
                _ => exception.ToString()
            };

            _logger.LogError(errorMessage);
            return Task.CompletedTask;
        }
    }
}