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
    public class BuildingLogic : IBuildingLogic
    {
        private readonly ILogger<BuildingLogic> _logger;
        private readonly IBuildingStorage _buildingStorage;

        public BuildingLogic(ILogger<BuildingLogic> logger, IBuildingStorage buildingStorage)
        {
            _logger = logger;
            _buildingStorage = buildingStorage;
            _logger.LogInformation("Инициализирован BuildingLogic");
        }

        public async Task<List<BuildingViewModel>?> ReadList(BuildingSearchModel? model)
        {
            _logger.LogDebug("Получение списка корпусов. Фильтр: {Filter}", model?.ToString());

            try
            {
                var list = model == null
                    ? await _buildingStorage.GetFullList()
                    : await _buildingStorage.GetFilteredList(model);

                if (list == null)
                {
                    _logger.LogWarning("Список корпусов не найден");
                    return null;
                }

                _logger.LogDebug("Получено {Count} корпусов", list.Count);
                return list;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка корпусов");
                throw;
            }
        }

        public async Task<BuildingViewModel?> ReadElement(BuildingSearchModel model)
        {
            if (model == null)
            {
                _logger.LogError("Попытка чтения корпуса с null моделью");
                throw new ArgumentNullException(nameof(model));
            }

            _logger.LogDebug("Поиск корпуса по критериям: {Criteria}", model.ToString());

            try
            {
                var element = await _buildingStorage.GetElement(model);

                if (element == null)
                {
                    _logger.LogWarning("Корпус не найден по критериям: {Criteria}", model.ToString());
                    return null;
                }

                _logger.LogDebug("Найден корпус ID: {Id}, Номер: {Number}", element.Id, element.Number);
                return element;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при поиске корпуса");
                throw;
            }
        }

        public async Task<bool> Create(BuildingBindingModel model)
        {
            _logger.LogDebug("Создание нового корпуса. Номер: {Number}", model?.Number);

            try
            {
                CheckModel(model);
                var result = await _buildingStorage.Insert(model);

                if (result == null)
                {
                    _logger.LogError("Не удалось создать корпус. Номер: {Number}", model.Number);
                    return false;
                }

                _logger.LogInformation("Создан новый корпус. ID: {Id}, Номер: {Number}", result.Id, result.Number);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании корпуса");
                throw;
            }
        }

        public async Task<bool> Update(BuildingBindingModel model)
        {
            _logger.LogDebug("Обновление корпуса. ID: {Id}, Номер: {Number}", model?.Id, model?.Number);

            try
            {
                CheckModel(model);
                var result = await _buildingStorage.Update(model);

                if (result == null)
                {
                    _logger.LogError("Не удалось обновить корпус. ID: {Id}", model.Id);
                    return false;
                }

                _logger.LogInformation("Обновлен корпус. ID: {Id}, Номер: {Number}", model.Id, model.Number);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обновлении корпуса");
                throw;
            }
        }

        public async Task<bool> Delete(BuildingBindingModel model)
        {
            _logger.LogDebug("Удаление корпуса. ID: {Id}", model?.Id);

            try
            {
                CheckModel(model, false);
                var result = await _buildingStorage.Delete(model);

                if (result == null)
                {
                    _logger.LogError("Не удалось удалить корпус. ID: {Id}", model.Id);
                    return false;
                }

                _logger.LogInformation("Удален корпус. ID: {Id}", model.Id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении корпуса");
                throw;
            }
        }

        private void CheckModel(BuildingBindingModel model, bool withParams = true)
        {
            if (model == null)
            {
                _logger.LogError("Передана null модель корпуса");
                throw new ArgumentNullException(nameof(model));
            }

            if (!withParams)
            {
                return;
            }

            if (model.Number < 1)
            {
                _logger.LogError("Некорректный номер корпуса: {Number}", model.Number);
                throw new ArgumentException("Номер корпуса должен быть больше 0", nameof(model.Number));
            }

            _logger.LogDebug("Проверка уникальности номера корпуса: {Number}", model.Number);

            var element = _buildingStorage.GetElement(new BuildingSearchModel
            {
                Number = model.Number
            }).Result;

            if (element != null && element.Id != model.Id)
            {
                _logger.LogError("Попытка создания дубликата корпуса. Номер: {Number}", model.Number);
                throw new InvalidOperationException("Корпус с таким номером уже есть");
            }
        }
    }
}