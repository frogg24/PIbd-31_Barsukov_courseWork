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
    public class RoomLogic : IRoomLogic
    {
        private readonly ILogger<RoomLogic> _logger;
        private readonly IRoomStorage _roomStorage;

        public RoomLogic(ILogger<RoomLogic> logger, IRoomStorage roomStorage)
        {
            _logger = logger;
            _roomStorage = roomStorage;
        }

        public async Task<bool> CheckAvailability(int roomId)
        {
            _logger.LogInformation("Проверка доступности аудитории. ID={RoomId}", roomId);

            var room = await _roomStorage.GetElement(new RoomSearchModel { Id = roomId });

            if (room == null)
            {
                _logger.LogError("Аудитория не найдена. ID={RoomId}", roomId);
                throw new ArgumentException($"Аудитория с ID {roomId} не найдена");
            }

            _logger.LogInformation("Статус доступности аудитории: ID={RoomId}, Доступна={Available}", room.Id, room.Available);
            return room.Available;
        }

        public async Task<List<RoomViewModel>?> ReadList(RoomSearchModel? model)
        {
            _logger.LogInformation("Запрос списка аудиторий. Фильтр: ID={Id}, Номер={Number}, Здание={BuildingId}", model?.Id, model?.Number, model?.BuildingId);

            var list = model == null
                ? await _roomStorage.GetFullList()
                : await _roomStorage.GetFilteredList(model);

            if (list == null)
            {
                _logger.LogWarning("Список аудиторий не найден для указанного фильтра");
                return null;
            }

            _logger.LogInformation("Получено {Count} аудиторий", list.Count);
            return list;
        }

        public async Task<RoomViewModel?> ReadElement(RoomSearchModel model)
        {
            if (model == null)
            {
                _logger.LogError("Ошибка: попытка поиска аудитории с null параметрами");
                throw new ArgumentNullException(nameof(model));
            }

            _logger.LogInformation("Поиск аудитории. Критерии: ID={Id}, Номер={Number}", model.Id, model.Number);

            var element = await _roomStorage.GetElement(model);

            if (element == null)
            {
                _logger.LogWarning("Аудитория не найдена. Критерии: ID={Id}", model.Id);
                return null;
            }

            _logger.LogInformation("Найдена аудитория: ID={Id}, Номер={Number}, Здание={BuildingId}", element.Id, element.Number, element.BuildingId);
            return element;
        }

        public async Task<RoomViewModel> Create(RoomBindingModel model)
        {
            _logger.LogInformation("Создание новой аудитории. Номер={Number}, Здание={BuildingId}", model?.Number, model?.BuildingId);

            CheckModel(model);
            var result = await _roomStorage.Insert(model);

            if (result == null)
            {
                _logger.LogError("Ошибка создания аудитории. Номер={Number}", model.Number);
                return null;
            }

            _logger.LogInformation("Успешно создана аудитория: ID={Id}, Номер={Number}", result.Id, result.Number);
            return result;
        }

        public async Task<bool> Update(RoomBindingModel model)
        {
            _logger.LogInformation("Обновление аудитории. ID={Id}", model?.Id);

            CheckModel(model);
            var result = await _roomStorage.Update(model);

            if (result == null)
            {
                _logger.LogError("Ошибка обновления аудитории ID={Id}", model.Id);
                return false;
            }

            _logger.LogInformation("Успешно обновлена аудитория: ID={Id}", result.Id);
            return true;
        }

        public async Task<bool> Delete(RoomBindingModel model)
        {
            _logger.LogInformation("Удаление аудитории. ID={Id}", model?.Id);

            CheckModel(model, false);
            var result = await _roomStorage.Delete(model);

            if (result == null)
            {
                _logger.LogError("Ошибка удаления аудитории ID={Id}", model.Id);
                return false;
            }

            _logger.LogInformation("Успешно удалена аудитория: ID={Id}", model.Id);
            return true;
        }

        private void CheckModel(RoomBindingModel model, bool withParams = true)
        {
            if (model == null)
            {
                _logger.LogError("Ошибка: модель аудитории равна null");
                throw new ArgumentNullException(nameof(model));
            }

            if (!withParams)
            {
                return;
            }

            if (model.Number <= 0)
            {
                _logger.LogError("Некорректный номер аудитории: {Number}. Должен быть больше 0", model.Number);
                throw new ArgumentException("Номер аудитории должен быть больше 0", nameof(model.Number));
            }

            _logger.LogInformation("Проверка уникальности аудитории. Номер={Number}, Здание={BuildingId}", model.Number, model.BuildingId);

            var existingRoom = _roomStorage.GetElement(new RoomSearchModel
            {
                Number = model.Number,
                BuildingId = model.BuildingId
            }).Result;

            if (existingRoom != null && existingRoom.Id != model.Id)
            {
                _logger.LogError("Конфликт номеров: аудитория {Number} уже существует в здании {BuildingId} (ID={ExistingId})", model.Number, model.BuildingId, existingRoom.Id);
                throw new InvalidOperationException($"Аудитория с номером {model.Number} уже существует в здании {model.BuildingId}"
                );
            }
        }
    }
}