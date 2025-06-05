using Contracts.BindingModels;
using Contracts.BusinesLogicContracts;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class RoomTechnicLogic : IRoomTechnicLogic
    {
        private readonly ILogger<RoomTechnicLogic> _logger;
        private readonly IRoomTechnicStorage _roomTechnicStorage;

        public RoomTechnicLogic(ILogger<RoomTechnicLogic> logger, IRoomTechnicStorage roomTechnicStorage)
        {
            _logger = logger;
            _roomTechnicStorage = roomTechnicStorage;
        }

        public async Task<List<RoomTechnicViewModel>?> ReadList(RoomTechnicSearchModel? model)
        {
            _logger.LogInformation("Запрос списка связей аудитория-техника. Фильтр: ID={Id}, ID аудитории={RoomId}, ID техники={TechnicId}", model?.Id, model?.RoomId, model?.TechnicId);

            var list = model == null
                ? await _roomTechnicStorage.GetFullList()
                : await _roomTechnicStorage.GetFilteredList(model);

            if (list == null)
            {
                _logger.LogWarning("Список связей аудитория-техника не найден для указанного фильтра");
                return null;
            }

            _logger.LogInformation("Получено {Count} связей аудитория-техника", list.Count);
            return list;
        }

        public async Task<RoomTechnicViewModel?> ReadElement(RoomTechnicSearchModel model)
        {
            if (model == null)
            {
                _logger.LogError("Ошибка: попытка поиска связи аудитория-техника с null параметрами");
                throw new ArgumentNullException(nameof(model));
            }

            _logger.LogInformation("Поиск связи аудитория-техника. Критерии: ID={Id}, ID аудитории={RoomId}, ID техники={TechnicId}", model.Id, model.RoomId, model.TechnicId);

            var element = await _roomTechnicStorage.GetElement(model);

            if (element == null)
            {
                _logger.LogWarning("Связь аудитория-техника не найдена. Критерии: ID={Id}", model.Id);
                return null;
            }

            _logger.LogInformation("Найдена связь аудитория-техника: ID={Id}, Аудитория={RoomId}, Техника={TechnicId}", element.Id, element.RoomId, element.TechnicId);
            return element;
        }

        public async Task<bool> Create(RoomTechnicBindingModel model)
        {
            _logger.LogInformation("Создание новой связи аудитория-техника. Аудитория={RoomId}, Техника={TechnicId}", model?.RoomId, model?.TechnicId);

            CheckModel(model);
            var result = await _roomTechnicStorage.Insert(model);

            if (result == null)
            {
                _logger.LogError("Ошибка создания связи аудитория-техника. Аудитория={RoomId}, Техника={TechnicId}", model.RoomId, model.TechnicId);
                return false;
            }

            _logger.LogInformation("Успешно создана связь аудитория-техника: ID={Id}", result.Id);
            return true;
        }

        public async Task<bool> Update(RoomTechnicBindingModel model)
        {
            _logger.LogInformation("Обновление связи аудитория-техника. ID={Id}", model?.Id);

            CheckModel(model);
            var result = await _roomTechnicStorage.Update(model);

            if (result == null)
            {
                _logger.LogError("Ошибка обновления связи аудитория-техника ID={Id}", model.Id);
                return false;
            }

            _logger.LogInformation("Успешно обновлена связь аудитория-техника: ID={Id}", result.Id);
            return true;
        }

        public async Task<bool> Delete(RoomTechnicBindingModel model)
        {
            _logger.LogInformation("Удаление связи аудитория-техника. ID={Id}", model?.Id);

            CheckModel(model);
            var result = await _roomTechnicStorage.Delete(model);

            if (result == null)
            {
                _logger.LogError("Ошибка удаления связи аудитория-техника ID={Id}", model.Id);
                return false;
            }

            _logger.LogInformation("Успешно удалена связь аудитория-техника: ID={Id}", model.Id);
            return true;
        }

        private void CheckModel(RoomTechnicBindingModel model)
        {
            if (model == null)
            {
                _logger.LogError("Ошибка: модель связи аудитория-техника равна null");
                throw new ArgumentNullException(nameof(model));
            }

            _logger.LogDebug("Проверка модели связи аудитория-техника: ID аудитории={RoomId}, ID техники={TechnicId}", model.RoomId, model.TechnicId);
        }
    }
}