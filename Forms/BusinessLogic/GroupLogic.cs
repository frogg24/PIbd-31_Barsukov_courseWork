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
    public class GroupLogic : IGroupLogic
    {
        private readonly ILogger<GroupLogic> _logger;
        private readonly IGroupStorage _groupStorage;

        public GroupLogic(ILogger<GroupLogic> logger, IGroupStorage groupStorage)
        {
            _logger = logger;
            _groupStorage = groupStorage;
        }

        public async Task<List<GroupViewModel>?> ReadList(GroupSearchModel? model)
        {
            _logger.LogInformation("Запрос списка групп. Фильтр: Название={GroupName}, ID={Id}, Кафедра={DepartmentId}", model?.Name, model?.Id, model?.DepartmentId);

            var list = model == null
                ? await _groupStorage.GetFullList()
                : await _groupStorage.GetFilteredList(model);

            if (list == null)
            {
                _logger.LogWarning("Список групп вернул null для фильтра: Название={GroupName}", model?.Name);
                return null;
            }

            _logger.LogInformation("Получено {Count} групп по указанному фильтру", list.Count);
            return list;
        }

        public async Task<GroupViewModel?> ReadElement(GroupSearchModel model)
        {
            if (model == null)
            {
                _logger.LogError("Ошибка: попытка поиска группы с null параметрами");
                throw new ArgumentNullException(nameof(model));
            }

            _logger.LogInformation("Поиск группы. Критерии: ID={Id}, Название={GroupName}, Кафедра={DepartmentId}", model.Id, model.Name, model.DepartmentId);

            var element = await _groupStorage.GetElement(model);

            if (element == null)
            {
                _logger.LogWarning("Группа не найдена. Критерии: ID={Id}, Название={GroupName}", model.Id, model.Name);
                return null;
            }

            _logger.LogInformation("Найдена группа: ID={Id}, Название={GroupName}", element.Id, element.Name);
            return element;
        }

        public async Task<bool> Create(GroupBindingModel model)
        {
            _logger.LogInformation("Создание новой группы. Название={Name}, Кафедра={DepartmentId}", model?.Name, model?.DepartmentId);

            CheckModel(model);
            var result = await _groupStorage.Insert(model);

            if (result == null)
            {
                _logger.LogError("Ошибка создания группы. Название={Name}", model.Name);
                return false;
            }

            _logger.LogInformation("Успешно создана группа: ID={Id}, Название={Name}", result.Id, result.Name);
            return true;
        }

        public async Task<bool> Update(GroupBindingModel model)
        {
            _logger.LogInformation("Обновление группы. ID={Id}, Новое название={Name}", model?.Id, model?.Name);

            CheckModel(model);
            var result = await _groupStorage.Update(model);

            if (result == null)
            {
                _logger.LogError("Ошибка обновления группы ID={Id}", model.Id);
                return false;
            }

            _logger.LogInformation("Успешно обновлена группа: ID={Id}, Название={Name}", result.Id, result.Name);
            return true;
        }

        public async Task<bool> Delete(GroupBindingModel model)
        {
            _logger.LogInformation("Удаление группы. ID={Id}", model?.Id);

            CheckModel(model, false);
            var result = await _groupStorage.Delete(model);

            if (result == null)
            {
                _logger.LogError("Ошибка удаления группы ID={Id}", model.Id);
                return false;
            }

            _logger.LogInformation("Успешно удалена группа: ID={Id}", model.Id);
            return true;
        }

        private void CheckModel(GroupBindingModel model, bool withParams = true)
        {
            if (model == null)
            {
                _logger.LogError("Ошибка: модель группы равна null");
                throw new ArgumentNullException(nameof(model));
            }

            if (!withParams)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(model.Name))
            {
                _logger.LogError("Пустое название группы для кафедры DepartmentId={DepartmentId}", model.DepartmentId);
                throw new ArgumentException("Название группы не может быть пустым", nameof(model.Name));
            }

            _logger.LogInformation("Проверка уникальности названия группы. Название={Name}, Кафедра={DepartmentId}", model.Name, model.DepartmentId);

            var existingGroup = _groupStorage.GetElement(new GroupSearchModel
            {
                Name = model.Name,
                DepartmentId = model.DepartmentId
            }).Result;

            if (existingGroup != null && existingGroup.Id != model.Id)
            {
                _logger.LogError("Конфликт названий: группа '{Name}' уже существует в кафедре {DepartmentId}", model.Name, model.DepartmentId);
                throw new InvalidOperationException($"Группа с названием '{model.Name}' уже существует в кафедре ID {model.DepartmentId}"
                );
            }
        }
    }
}