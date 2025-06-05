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
    public class SubjectLogic : ISubjectLogic
    {
        private readonly ILogger<SubjectLogic> _logger;
        private readonly ISubjectStorage _subjectStorage;

        public SubjectLogic(ILogger<SubjectLogic> logger, ISubjectStorage subjectStorage)
        {
            _logger = logger;
            _subjectStorage = subjectStorage;
        }

        public async Task<List<SubjectViewModel>?> ReadList(SubjectSearchModel? model)
        {
            _logger.LogInformation("Запрос списка дисциплин. Фильтр: ID={Id}, Название={Title}", model?.Id, model?.Title);

            var list = model == null
                ? await _subjectStorage.GetFullList()
                : await _subjectStorage.GetFilteredList(model);

            if (list == null)
            {
                _logger.LogWarning("Список дисциплин не найден для указанного фильтра");
                return null;
            }

            _logger.LogInformation("Получено {Count} дисциплин", list.Count);
            return list;
        }

        public async Task<SubjectViewModel?> ReadElement(SubjectSearchModel model)
        {
            if (model == null)
            {
                _logger.LogError("Ошибка: попытка поиска дисциплины с null параметрами");
                throw new ArgumentNullException(nameof(model));
            }

            _logger.LogInformation("Поиск дисциплины. Критерии: ID={Id}, Название={Title}", model.Id, model.Title);

            var element = await _subjectStorage.GetElement(model);

            if (element == null)
            {
                _logger.LogWarning("Дисциплина не найдена. Критерии: ID={Id}", model.Id);
                return null;
            }

            _logger.LogInformation("Найдена дисциплина: ID={Id}, Название={Title}", element.Id, element.Title);
            return element;
        }

        public async Task<bool> Create(SubjectBindingModel model)
        {
            _logger.LogInformation("Создание новой дисциплины. Название={Title}", model?.Title);

            CheckModel(model);
            var result = await _subjectStorage.Insert(model);

            if (result == null)
            {
                _logger.LogError("Ошибка создания дисциплины. Название={Title}", model.Title);
                return false;
            }

            _logger.LogInformation("Успешно создана дисциплина: ID={Id}, Название={Title}", result.Id, result.Title);
            return true;
        }

        public async Task<bool> Update(SubjectBindingModel model)
        {
            _logger.LogInformation("Обновление дисциплины. ID={Id}", model?.Id);

            CheckModel(model);
            var result = await _subjectStorage.Update(model);

            if (result == null)
            {
                _logger.LogError("Ошибка обновления дисциплины ID={Id}", model.Id);
                return false;
            }

            _logger.LogInformation("Успешно обновлена дисциплина: ID={Id}", result.Id);
            return true;
        }

        public async Task<bool> Delete(SubjectBindingModel model)
        {
            _logger.LogInformation("Удаление дисциплины. ID={Id}", model?.Id);

            CheckModel(model, false);
            var result = await _subjectStorage.Delete(model);

            if (result == null)
            {
                _logger.LogError("Ошибка удаления дисциплины ID={Id}", model.Id);
                return false;
            }

            _logger.LogInformation("Успешно удалена дисциплина: ID={Id}", model.Id);
            return true;
        }

        private void CheckModel(SubjectBindingModel model, bool withParams = true)
        {
            if (model == null)
            {
                _logger.LogError("Ошибка: модель дисциплины равна null");
                throw new ArgumentNullException(nameof(model));
            }

            if (!withParams)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(model.Title))
            {
                _logger.LogError("Пустое название дисциплины");
                throw new ArgumentException("Название дисциплины не может быть пустым", nameof(model.Title));
            }

            _logger.LogInformation("Проверка уникальности названия дисциплины. Название={Title}", model.Title);

            var existingSubject = _subjectStorage.GetElement(new SubjectSearchModel
            {
                Title = model.Title
            }).Result;

            if (existingSubject != null && existingSubject.Id != model.Id)
            {
                _logger.LogError("Конфликт названий: дисциплина '{Title}' уже существует (ID={ExistingId})", model.Title, existingSubject.Id);
                throw new InvalidOperationException($"Дисциплина с названием '{model.Title}' уже существует"
                );
            }
        }
    }
}