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
    public class LessonLogic : ILessonLogic
    {
        private readonly ILogger<LessonLogic> _logger;
        private readonly ILessonStorage _lessonStorage;

        public LessonLogic(ILogger<LessonLogic> logger, ILessonStorage lessonStorage)
        {
            _logger = logger;
            _lessonStorage = lessonStorage;
        }

        public async Task<List<LessonViewModel>?> ReadList(LessonSearchModel? model)
        {
            var list = model == null
                ? await _lessonStorage.GetFullList()
                : await _lessonStorage.GetFilteredList(model);

            if (list == null)
            {
                _logger.LogWarning("Список занятий не найден для указанного фильтра");
                return null;
            }

            _logger.LogInformation("Получено {Count} занятий", list.Count);
            return list;
        }

        public async Task<LessonViewModel?> ReadElement(LessonSearchModel model)
        {
            if (model == null)
            {
                _logger.LogError("Ошибка: попытка поиска занятия с null параметрами");
                throw new ArgumentNullException(nameof(model));
            }

            _logger.LogInformation("Поиск занятия. Критерии: ID={Id}", model.Id);

            var element = await _lessonStorage.GetElement(model);

            if (element == null)
            {
                _logger.LogWarning("Занятие не найдено. Критерии: ID={Id}", model.Id);
                return null;
            }

            _logger.LogInformation("Найдено занятие: ID={Id}, Аудитория={RoomId}", element.Id, element.RoomId);
            return element;
        }

        public async Task<LessonViewModel?> Create(LessonBindingModel model)
        {
            _logger.LogInformation("Создание нового занятия. Аудитория={RoomId}, День={Day}, Пара={Time}", model?.RoomId, model?.Day, model?.Time);

            CheckModel(model);
            var result = await _lessonStorage.Insert(model);

            if (result == null)
            {
                _logger.LogError("Ошибка создания занятия");
                return null;
            }

            _logger.LogInformation("Успешно создано занятие: ID={Id}", result.Id);
            return result;
        }

        public async Task<bool> Update(LessonBindingModel model)
        {
            _logger.LogInformation("Обновление занятия. ID={Id}", model?.Id);

            CheckModel(model);
            var result = await _lessonStorage.Update(model);

            if (result == null)
            {
                _logger.LogError("Ошибка обновления занятия ID={Id}", model.Id);
                return false;
            }

            _logger.LogInformation("Успешно обновлено занятие: ID={Id}", result.Id);
            return true;
        }

        public async Task<bool> Delete(LessonBindingModel model)
        {
            _logger.LogInformation("Удаление занятия. ID={Id}", model?.Id);

            CheckModel(model, false);
            var result = await _lessonStorage.Delete(model);

            if (result == null)
            {
                _logger.LogError("Ошибка удаления занятия ID={Id}", model.Id);
                return false;
            }

            _logger.LogInformation("Успешно удалено занятие: ID={Id}", model.Id);
            return true;
        }

        private void CheckModel(LessonBindingModel model, bool withParams = true)
        {
            if (model == null)
            {
                _logger.LogError("Ошибка: модель занятия равна null");
                throw new ArgumentNullException(nameof(model));
            }

            if (!withParams)
            {
                return;
            }

            // Проверка номера пары
            if (model.Time < 1 || model.Time > 8)
            {
                _logger.LogError("Некорректный номер пары: {Time}. Допустимый диапазон 1-8", model.Time);
                throw new ArgumentException("Номер пары должен быть в диапазоне 1-8", nameof(model.Time));
            }

            _logger.LogInformation("Проверка занятости аудитории. Аудитория={RoomId}, День={Day}, Пара={Time}",
                model.RoomId, model.Day, model.Time);

            // Проверка наложения занятий
            //var existingLesson = _lessonStorage.GetFilteredList(new LessonSearchModel
            //{
            //    RoomId = model.RoomId,
            //    Day = model.Day,
            //    Time = model.Time
            //}).Result.FirstOrDefault(x => x.Id != model.Id);

            //if (existingLesson != null)
            //{
            //    _logger.LogError("Конфликт занятий: аудитория {RoomId} уже занята в {Day} на паре {Time} занятием ID={ExistingId}", model.RoomId, model.Day, model.Time, existingLesson.Id);
            //    throw new InvalidOperationException($"Аудитория {model.RoomId} уже занята в {model.Day} на паре {model.Time}"
            //    );
            //}
        }
    }
}