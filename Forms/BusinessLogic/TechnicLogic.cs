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
    public class TechnicLogic : ITechnicLogic
    {
        private readonly ILogger<TechnicLogic> _logger;
        private readonly ITechnicStorage _technicStorage;

        public TechnicLogic(ILogger<TechnicLogic> logger, ITechnicStorage technicStorage)
        {
            _logger = logger;
            _technicStorage = technicStorage;
        }

        public async Task<List<TechnicViewModel>?> ReadList(TechnicSearchModel? model)
        {
            _logger.LogInformation("Запрос списка техники. Фильтр: ID={Id}, Название={TechnicName}", model?.Id, model?.Name);

            var list = model == null
                ? await _technicStorage.GetFullList()
                : await _technicStorage.GetFilteredList(model);

            if (list == null)
            {
                _logger.LogWarning("Список техники не найден для указанного фильтра");
                return null;
            }

            _logger.LogInformation("Получено {Count} единиц техники", list.Count);
            return list;
        }

        public async Task<TechnicViewModel?> ReadElement(TechnicSearchModel model)
        {
            if (model == null)
            {
                _logger.LogError("Ошибка: попытка поиска техники с null параметрами");
                throw new ArgumentNullException(nameof(model));
            }

            _logger.LogInformation("Поиск техники. Критерии: ID={Id}, Название={TechnicName}", model.Id, model.Name);

            var element = await _technicStorage.GetElement(model);

            if (element == null)
            {
                _logger.LogWarning("Техника не найдена. Критерии: ID={Id}", model.Id);
                return null;
            }

            _logger.LogInformation("Найдена техника: ID={Id}, Название={TechnicName}", element.Id, element.Name);
            return element;
        }

        public async Task<bool> Create(TechnicBindingModel model)
        {
            _logger.LogInformation("Создание новой техники. Название={Name}", model?.Name);

            CheckModel(model);
            var result = await _technicStorage.Insert(model);

            if (result == null)
            {
                _logger.LogError("Ошибка создания техники. Название={Name}", model.Name);
                return false;
            }

            _logger.LogInformation("Успешно создана техника: ID={Id}, Название={TechnicName}", result.Id, result.Name);
            return true;
        }

        public async Task<bool> Update(TechnicBindingModel model)
        {
            _logger.LogInformation("Обновление техники. ID={Id}", model?.Id);

            CheckModel(model);
            var result = await _technicStorage.Update(model);

            if (result == null)
            {
                _logger.LogError("Ошибка обновления техники ID={Id}", model.Id);
                return false;
            }

            _logger.LogInformation("Успешно обновлена техника: ID={Id}", result.Id);
            return true;
        }

        public async Task<bool> Delete(TechnicBindingModel model)
        {
            _logger.LogInformation("Удаление техники. ID={Id}", model?.Id);

            CheckModel(model, false);
            var result = await _technicStorage.Delete(model);

            if (result == null)
            {
                _logger.LogError("Ошибка удаления техники ID={Id}", model.Id);
                return false;
            }

            _logger.LogInformation("Успешно удалена техника: ID={Id}", model.Id);
            return true;
        }

        private void CheckModel(TechnicBindingModel model, bool withParams = true)
        {
            if (model == null)
            {
                _logger.LogError("Ошибка: модель техники равна null");
                throw new ArgumentNullException(nameof(model));
            }

            if (!withParams)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(model.Name))
            {
                _logger.LogError("Пустое название техники");
                throw new ArgumentException("Название техники не может быть пустым", nameof(model.Name));
            }

            _logger.LogInformation("Проверка уникальности названия техники. Название={Name}", model.Name);

            var existingTechnic = _technicStorage.GetElement(new TechnicSearchModel
            {
                Name = model.Name,
            }).Result;

            if (existingTechnic != null && existingTechnic.Id != model.Id &&
                string.Equals(existingTechnic.Name, model.Name, StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogError("Конфликт названий: техника '{Name}' уже существует (ID={ExistingId})", model.Name, existingTechnic.Id);
                throw new InvalidOperationException($"Техника с названием '{model.Name}' уже существует"
                );
            }
        }
    }
}