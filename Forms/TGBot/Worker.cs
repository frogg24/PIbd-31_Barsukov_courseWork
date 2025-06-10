using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Contracts.ViewModels;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;

namespace TgBot
{
    public class Worker : IHostedService
    {
        private readonly ILogger<Worker> _logger;
        private readonly ITelegramBotClient _botClient;
        private readonly IHttpClientFactory _httpClientFactory; // Заменяем HttpClient на фабрику
        private CancellationTokenSource _cts;

        // Изменяем конструктор: принимаем IHttpClientFactory вместо HttpClient
        public Worker(
            ILogger<Worker> logger,
            ITelegramBotClient botClient,
            IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _botClient = botClient;
            _httpClientFactory = httpClientFactory;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            _botClient.StartReceiving(
                updateHandler: HandleUpdateAsync,
                errorHandler: HandlePollingErrorAsync,
                cancellationToken: _cts.Token);

            _logger.LogInformation("Telegram bot started");
            await Task.CompletedTask;
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Telegram bot stopping...");
            _cts?.Cancel();
            _cts?.Dispose();
            await Task.CompletedTask;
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
                    var parts = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length < 3)
                    {
                        await botClient.SendMessage(
                            chatId: chatId,
                            text: "Неверный формат команды. Используйте: /schedule [день] [номер_группы]",
                            cancellationToken: cancellationToken);
                        return;
                    }

                    int day = DayNameToNumber(parts[1]).Value;
                    var group = parts[2];

                    // Создаем именованный клиент
                    using var client = _httpClientFactory.CreateClient("api");

                    var schedule = await GetGroupSchedule(client, day, group);
                    await botClient.SendMessage(
                        chatId: chatId,
                        text: schedule,
                        cancellationToken: cancellationToken);
                }
                if (text.StartsWith("/freeRoom"))
                {
                    var parts = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length < 4)
                    {
                        await botClient.SendMessage(
                            chatId: chatId,
                            text: "Неверный формат команды. Используйте: /freeRoom [день] [номер_корпуса] [номер_аудитории]",
                            cancellationToken: cancellationToken);
                        return;
                    }

                    int day = DayNameToNumber(parts[1]).Value;
                    var build = parts[2];
                    var room = parts[3];

                    using var client = _httpClientFactory.CreateClient("api");

                    var schedule = await GetFreeRoom(client, day, room, build);
                    await botClient.SendMessage(
                        chatId: chatId,
                        text: schedule,
                        cancellationToken: cancellationToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing command");
                await botClient.SendMessage(
                    chatId: chatId,
                    text: "Ошибка обработки запроса: " + ex.Message,
                    cancellationToken: cancellationToken);
            }
        }

        private async Task<string> GetGroupSchedule(HttpClient client, int dayOfWeek, string group)
        {
            try
            {
                var groups = await client.GetFromJsonAsync<List<GroupViewModel>>($"api/Group/GetList?name={group}");

                int groupId = groups[0].Id;
                var lessonGroups = await client.GetFromJsonAsync<List<LessonGroupViewModel>>($"api/Lesson/GetListLG?groupid={groupId}");

                if (lessonGroups == null || !lessonGroups.Any())
                {
                    return "Для этой группы нет уроков";
                }

                var lessonIds = lessonGroups.Select(lg => lg.LessonId).Distinct().ToList();

                var response = await client.GetAsync($"api/Lesson/GetList?Day={dayOfWeek}");

                if (!response.IsSuccessStatusCode)
                {
                    return $"Ошибка получения расписания: {response.StatusCode}";
                }

                var content = await response.Content.ReadAsStringAsync();
                var allLessons = JsonConvert.DeserializeObject<List<LessonViewModel>>(content) ?? new();

                var groupLessons = allLessons.Where(lesson => lessonIds.Contains(lesson.Id)).ToList();

                return FormatSchedule(groupLessons);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting group schedule");
                return "Ошибка при получении расписания группы";
            }
        }
        private async Task<string> GetFreeRoom(HttpClient client, int dayOfWeek, string room, string building)
        {
            try
            {
                var buildings = await client.GetFromJsonAsync<List<BuildingViewModel>>($"api/Building/GetList?number={building}");
                int buildId = buildings[0].Id;

                var rooms = await client.GetFromJsonAsync<List<RoomViewModel>>($"api/Room/GetList?buildingId={buildId}&number={room}");
                int roomId = rooms[0].Id;

                var lessons = await client.GetFromJsonAsync<List<LessonViewModel>>($"api/Lesson/GetList?roomId={roomId}&day={dayOfWeek}");

                if (lessons.Count == 0)
                {
                    return "Аудитория полностью свободна в этот день";
                }
                if (lessons.Count == 8)
                {
                    return "Аудитория полностью занята в этот день";
                }
                else
                {
                    string result = "Аудитория занята парами:";
                    foreach (var lesson in lessons)
                    {
                        result += " " + lesson.Time.ToString();
                    }
                    return result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting group schedule");
                return "Ошибка при получении расписания группы";
            }
        }

        private string FormatSchedule(List<LessonViewModel> lessons)
        {
            if (lessons == null || !lessons.Any())
                return "Расписание пусто";

            string ruDay = "none";
            switch (lessons[0].Day)
            {
                case DayOfWeek.Monday:
                    ruDay = "Понедельник";
                    break;
                case DayOfWeek.Tuesday:
                    ruDay = "Вторник";
                    break;
                case DayOfWeek.Wednesday:
                    ruDay = "Среда";
                    break;
                case DayOfWeek.Thursday:
                    ruDay = "Четверг";
                    break;
                case DayOfWeek.Friday:
                    ruDay = "Пятница";
                    break;
                case DayOfWeek.Saturday:
                    ruDay = "Суббота";
                    break;
                case DayOfWeek.Sunday:
                    ruDay = "Воскресенье";
                    break;
                default:
                    ruDay = "none"; // Если день не определён
                    break;
            }

            return $"{ruDay}:\n" +
                   string.Join("\n", lessons.Select(l =>
                       $"Пара {l.Time}: {l.SubjectTitle} ({l.RoomNumber})"));
        }

        private Task HandlePollingErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
        {
            var errorMessage = exception switch
            {
                ApiRequestException apiException =>
                    $"Telegram API Error: [{apiException.ErrorCode}]\n{apiException.Message}",
                _ => exception.ToString()
            };

            _logger.LogError(errorMessage);
            return Task.CompletedTask;
        }

        private int? DayNameToNumber(string dayName)
        {
            var daysMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                {"понедельник", 1},
                {"вторник", 2},
                {"среда", 3},
                {"четверг", 4},
                {"пятница", 5},
                {"суббота", 6},
                {"воскресенье", 0}
            };

            return daysMap.TryGetValue(dayName, out int number) ? number : null;
        }
    }
}