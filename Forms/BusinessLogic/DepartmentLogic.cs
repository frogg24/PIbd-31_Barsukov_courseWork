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
    public class DepartmentLogic : IDepartmentLogic
    {
        private readonly ILogger<DepartmentLogic> _logger;
        private readonly IDepartmentStorage _departmentStorage;

        public DepartmentLogic(ILogger<DepartmentLogic> logger, IDepartmentStorage departmentStorage)
        {
            _logger = logger;
            _departmentStorage = departmentStorage;
            _logger.LogInformation("Инициализирован DepartmentLogic");
        }

        public async Task<List<DepartmentViewModel>?> ReadList(DepartmentSearchModel? model)
        {
            _logger.LogDebug($"Получение списка кафедр. Фильтр: {model?.ToString()}");

            try
            {
                var list = model == null
                    ? await _departmentStorage.GetFullList()
                    : await _departmentStorage.GetFilteredList(model);

                if (list == null)
                {
                    _logger.LogWarning("Список кафедр не найден");
                    return null;
                }

                _logger.LogDebug($"Получено {list.Count} кафедр");
                return list;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка кафедр");
                throw;
            }
        }

        public async Task<DepartmentViewModel?> ReadElement(DepartmentSearchModel model)
        {
            if (model == null)
            {
                _logger.LogError("Попытка чтения кафедры с null моделью");
                throw new ArgumentNullException(nameof(model));
            }

            _logger.LogDebug($"Поиск кафедры по критериям {model.ToString()}");

            try
            {
                var element = await _departmentStorage.GetElement(model);

                if (element == null)
                {
                    _logger.LogWarning($"Кафедра не найдена по критериям {model.ToString()}");
                    return null;
                }

                _logger.LogDebug($"Найдена кафедра ID: {model.Id}, Название: {model.Name}");
                return element;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при поиске кафедры");
                throw;
            }
        }

        public async Task<bool> Create(DepartmentBindingModel model)
        {
            _logger.LogDebug($"Создание новой кафедры. Название: {model?.Name}");

            try
            {
                CheckModel(model);
                var result = await _departmentStorage.Insert(model);

                if (result == null)
                {
                    _logger.LogError($"Не удалось создать кафедру. Название: {model.Name}");
                    return false;
                }

                _logger.LogInformation($"Создана новая кафедра. ID: {result.Id}, Название: {result.Name}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании кафедры");
                throw;
            }
        }

        public async Task<bool> Update(DepartmentBindingModel model)
        {
            _logger.LogDebug($"Обновление кафедры. ID: {model?.Id}, Название: {model?.Name}");

            try
            {
                CheckModel(model);
                var result = await _departmentStorage.Update(model);

                if (result == null)
                {
                    _logger.LogError($"Не удалось обновить кафедру. ID: {model.Id}");
                    return false;
                }

                _logger.LogInformation($"Обновлена кафедра. ID: {model.Id}, Название: {model.Name}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обновлении кафедры");
                throw;
            }
        }

        public async Task<bool> Delete(DepartmentBindingModel model)
        {
            _logger.LogDebug($"Удаление кафедры. ID: {model?.Id}");

            try
            {
                CheckModel(model, false);
                var result = await _departmentStorage.Delete(model);

                if (result == null)
                {
                    _logger.LogError($"Не удалось удалить кафедру. ID: {model.Id}");
                    return false;
                }

                _logger.LogInformation($"Удалена кафедра. ID: {model.Id}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении кафедры");
                throw;
            }
        }

        private void CheckModel(DepartmentBindingModel model, bool withParams = true)
        {
            if (model == null)
            {
                _logger.LogError("Передана null модель кафедры");
                throw new ArgumentNullException(nameof(model));
            }

            if (!withParams)
            {
                return;
            }

            if (string.IsNullOrEmpty(model.Name))
            {
                _logger.LogError("Пустое название кафедры");
                throw new ArgumentException("Название кафедры не может быть пустым", nameof(model.Name));
            }

            _logger.LogDebug($"Проверка уникальности названия кафедры: {model.Name}");

            var element = _departmentStorage.GetElement(new DepartmentSearchModel
            {
                Name = model.Name
            }).Result;

            if (element != null && element.Id != model.Id)
            {
                _logger.LogError($"Попытка создания дубликата кафедры. Название: {model.Name}");
                throw new InvalidOperationException("Кафедра с таким названием уже есть");
            }
        }
    }
}