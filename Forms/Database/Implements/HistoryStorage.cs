using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database.Implements
{
    public class HistoryStorage : IHistoryStorage
    {
        private readonly ILogger<HistoryStorage> _logger;

        public HistoryStorage(ILogger<HistoryStorage> logger)
        {
            _logger = logger;
        }

        public async Task<List<HistoryViewModel>> GetFullList()
        {
            _logger.LogInformation("Запрос на получение полной истории перемещений");
            using var context = new UniversityDatabase();
            var result = await context.Histories.Select(x => x.GetViewModel).ToListAsync();
            _logger.LogInformation($"Получено {result.Count} записей истории");
            return result;
        }

        public async Task<List<HistoryViewModel>> GetFilteredList(HistorySearchModel model)
        {
            _logger.LogInformation($"Фильтрация истории. Параметры: RoomId={model.RoomId}, " +
                $"StartDateFrom={model.StartDateFrom}, StartDateTo={model.StartDateTo}, " +
                $"EndDateFrom={model.EndDateFrom}, EndDateTo={model.EndDateTo}");

            using var context = new UniversityDatabase();
            var query = context.Histories.AsQueryable();

            if (model.RoomId.HasValue)
            {
                query = query.Where(x => x.RoomId == model.RoomId.Value);
                _logger.LogDebug($"Применен фильтр по RoomId: {model.RoomId}");
            }

            if (model.StartDateFrom.HasValue)
            {
                query = query.Where(x => x.StartDate >= model.StartDateFrom.Value);
                _logger.LogDebug($"Применен фильтр StartDate >= {model.StartDateFrom}");
            }
            if (model.StartDateTo.HasValue)
            {
                query = query.Where(x => x.StartDate <= model.StartDateTo.Value);
                _logger.LogDebug($"Применен фильтр StartDate <= {model.StartDateTo}");
            }

            if (model.EndDateFrom.HasValue)
            {
                query = query.Where(x => x.EndDate >= model.EndDateFrom.Value || x.EndDate == null);
                _logger.LogDebug($"Применен фильтр EndDate >= {model.EndDateFrom} или null");
            }
            if (model.EndDateTo.HasValue)
            {
                query = query.Where(x => x.EndDate <= model.EndDateTo.Value || x.EndDate == null);
                _logger.LogDebug($"Применен фильтр EndDate <= {model.EndDateTo} или null");
            }

            var result = await query.Select(x => x.GetViewModel).ToListAsync();
            _logger.LogInformation($"Найдено {result.Count} записей по фильтру");
            return result;
        }

        public async Task<HistoryViewModel?> GetElement(HistorySearchModel model)
        {
            _logger.LogInformation($"Поиск записи истории. Параметры: Id={model.Id}, RoomId={model.RoomId}, " +
                $"StartDateFrom={model.StartDateFrom}, StartDateTo={model.StartDateTo}");

            using var context = new UniversityDatabase();

            if (model.Id.HasValue)
            {
                var result = await context.Histories.FirstOrDefaultAsync(x => x.Id == model.Id.Value);
                if (result == null)
                {
                    _logger.LogWarning($"Запись истории с Id={model.Id} не найдена");
                }
                return result?.GetViewModel;
            }

            var query = context.Histories.AsQueryable();
            if (model.RoomId.HasValue)
            {
                query = query.Where(x => x.RoomId == model.RoomId.Value);
                _logger.LogDebug($"Применен фильтр по RoomId: {model.RoomId}");
            }
            if (model.StartDateFrom.HasValue)
            {
                query = query.Where(x => x.StartDate >= model.StartDateFrom.Value);
                _logger.LogDebug($"Применен фильтр StartDate >= {model.StartDateFrom}");
            }
            if (model.StartDateTo.HasValue)
            {
                query = query.Where(x => x.StartDate <= model.StartDateTo.Value);
                _logger.LogDebug($"Применен фильтр StartDate <= {model.StartDateTo}");
            }

            var history = await query.FirstOrDefaultAsync();
            if (history == null)
            {
                _logger.LogWarning("Запись истории не найдена по указанным параметрам");
            }
            return history?.GetViewModel;
        }

        public async Task<HistoryViewModel?> Insert(HistoryBindingModel model)
        {
            _logger.LogInformation($"Создание новой записи истории. RoomId: {model.RoomId}, " +
                $"StartDate: {model.StartDate}, EndDate: {model.EndDate}");

            var newHis = History.Create(model);
            if (newHis == null)
            {
                _logger.LogError("Ошибка при создании записи истории");
                return null;
            }

            using var context = new UniversityDatabase();
            await context.Histories.AddAsync(newHis);
            await context.SaveChangesAsync();
            _logger.LogInformation($"Запись истории создана. Id: {newHis.Id}, RoomId: {newHis.RoomId}");
            return newHis.GetViewModel;
        }

        public async Task<HistoryViewModel?> Update(HistoryBindingModel model)
        {
            _logger.LogInformation($"Обновление записи истории. Id: {model.Id}");

            using var context = new UniversityDatabase();
            var history = await context.Histories.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (history == null)
            {
                _logger.LogWarning($"Запись истории с Id={model.Id} не найдена");
                return null;
            }

            history.Update(model);
            await context.SaveChangesAsync();
            _logger.LogInformation($"Запись истории обновлена. Id: {history.Id}, RoomId: {history.RoomId}");
            return history.GetViewModel;
        }

        public async Task<HistoryViewModel?> Delete(HistoryBindingModel model)
        {
            _logger.LogInformation($"Удаление записи истории. Id: {model.Id}");

            using var context = new UniversityDatabase();
            var history = await context.Histories.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (history != null)
            {
                context.Histories.Remove(history);
                await context.SaveChangesAsync();
                _logger.LogInformation($"Запись истории удалена. Id: {history.Id}, RoomId: {history.RoomId}");
                return history.GetViewModel;
            }

            _logger.LogWarning($"Запись истории с Id={model.Id} не найдена");
            return null;
        }
    }
}