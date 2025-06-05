using Contracts.BindingModels;
using Contracts.BusinesLogicContracts;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class HistoryLogic : IHistoryLogic
    {
        private readonly ILogger<HistoryLogic> _logger;
        private readonly IHistoryStorage _historyStorage;

        public HistoryLogic(ILogger<HistoryLogic> logger, IHistoryStorage HistoryStorage)
        {
            _logger = logger;
            _historyStorage = HistoryStorage;
        }

        public async Task<List<HistoryViewModel>?> ReadList(HistorySearchModel? model)
        {
            var list = model == null
                ? await _historyStorage.GetFullList()
                : await _historyStorage.GetFilteredList(model);

            if (list == null)
            {
                _logger.LogWarning("Список истории вернул null для аудитории RoomId={RoomId}", model?.RoomId);
                return null;
            }

            _logger.LogInformation("Получено {Count} записей истории для аудитории RoomId={RoomId}",
                list.Count, model?.RoomId);
            return list;
        }

        public async Task<HistoryViewModel?> ReadElement(HistorySearchModel model)
        {
            if (model == null)
            {
                _logger.LogError("Ошибка: попытка поиска записи с null параметрами");
                throw new ArgumentNullException(nameof(model));
            }

            _logger.LogInformation("Поиск записи истории. Критерии: ID={Id}, Аудитория={RoomId}", model.Id, model.RoomId);

            var element = await _historyStorage.GetElement(model);

            if (element == null)
            {
                _logger.LogWarning("Запись истории не найдена. ID={Id}, Аудитория={RoomId}", model.Id, model.RoomId);
                return null;
            }

            _logger.LogInformation("Найдена запись истории: ID={Id}, Аудитория={RoomId}, Период={StartDate}-{EndDate}", element.Id, element.RoomId, element.StartDate, element.EndDate);
            return element;
        }

        public async Task<bool> Create(HistoryBindingModel model)
        {
            _logger.LogInformation("Создание новой записи истории. Аудитория={RoomId}, Дата начала={StartDate}", model?.RoomId, model?.StartDate);

            CheckModel(model);
            var result = await _historyStorage.Insert(model);

            if (result == null)
            {
                _logger.LogError("Ошибка создания записи истории для аудитории RoomId={RoomId}", model.RoomId);
                return false;
            }

            _logger.LogInformation("Успешно создана запись истории: ID={Id}, Аудитория={RoomId}, Длина комментария={CommentLength}", result.Id, result.RoomId, result.Comment?.Length ?? 0);
            return true;
        }

        public async Task<bool> Update(HistoryBindingModel model)
        {
            _logger.LogInformation("Обновление записи истории. ID={Id}, Аудитория={RoomId}", model?.Id, model?.RoomId);

            CheckModel(model);
            var result = await _historyStorage.Update(model);

            if (result == null)
            {
                _logger.LogError("Ошибка обновления записи истории ID={Id}", model.Id);
                return false;
            }

            _logger.LogInformation("Успешно обновлена запись истории: ID={Id}, Новый период={StartDate}-{EndDate}", result.Id, result.StartDate, result.EndDate);
            return true;
        }

        public async Task<bool> Delete(HistoryBindingModel model)
        {
            _logger.LogInformation("Удаление записи истории. ID={Id}, Аудитория={RoomId}", model?.Id, model?.RoomId);

            CheckModel(model, false);
            var result = await _historyStorage.Delete(model);

            if (result == null)
            {
                _logger.LogError("Ошибка удаления записи истории ID={Id}", model.Id);
                return false;
            }

            _logger.LogInformation("Успешно удалена запись истории: ID={Id}", model.Id);
            return true;
        }

        private void CheckModel(HistoryBindingModel model, bool withParams = true)
        {
            if (model == null)
            {
                _logger.LogError("Ошибка: модель истории равна null");
                throw new ArgumentNullException(nameof(model));
            }

            if (!withParams)
            {
                return;
            }

            if (model.StartDate == DateTime.MinValue)
            {
                _logger.LogError("Неверная дата начала (MinValue) для аудитории RoomId={RoomId}", model.RoomId);
                throw new ArgumentException("Дата начала не может быть пустой", nameof(model.StartDate));
            }

            if (model.EndDate.HasValue)
            {
                if (model.EndDate < model.StartDate)
                {
                    _logger.LogError("Неверный период: Дата окончания={EndDate} раньше даты начала={StartDate} для аудитории RoomId={RoomId}",  model.EndDate, model.StartDate, model.RoomId);
                    throw new ArgumentException("Дата окончания не может быть раньше даты начала", nameof(model.EndDate));
                }
            }

            if (string.IsNullOrWhiteSpace(model.Comment))
            {
                _logger.LogError("Пустой комментарий для аудитории RoomId={RoomId}", model.RoomId);
                throw new ArgumentException("Комментарий не может быть пустым", nameof(model.Comment));
            }
        }
    }
}