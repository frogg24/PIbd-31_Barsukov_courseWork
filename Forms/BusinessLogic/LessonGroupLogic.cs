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
    public class LessonGroupLogic : ILessonGroupLogic
    {
        private readonly ILogger<LessonGroupLogic> _logger;
        private readonly ILessonGroupStorage _lessonGroupStorage;

        public LessonGroupLogic(ILogger<LessonGroupLogic> logger, ILessonGroupStorage lessonGroupStorage)
        {
            _logger = logger;
            _lessonGroupStorage = lessonGroupStorage;
        }

        public async Task<List<LessonGroupViewModel>?> ReadList(LessonGroupSearchModel? model)
        {
            _logger.LogInformation("Запрос списка связей урок-группа. Фильтр: ID урока={LessonId}, ID группы={GroupId}", model?.LessonId, model?.GroupId);

            var list = model == null
                ? await _lessonGroupStorage.GetFullList()
                : await _lessonGroupStorage.GetFilteredList(model);

            if (list == null)
            {
                _logger.LogWarning("Список связей урок-группа не найден для фильтра: ID урока={LessonId}", model?.LessonId);
                return null;
            }

            _logger.LogInformation("Получено {Count} связей урок-группа", list.Count);
            return list;
        }

        public async Task<LessonGroupViewModel?> ReadElement(LessonGroupSearchModel model)
        {
            if (model == null)
            {
                _logger.LogError("Ошибка: попытка поиска связи урок-группа с null параметрами");
                throw new ArgumentNullException(nameof(model));
            }

            _logger.LogInformation("Поиск связи урок-группа. Критерии: ID={Id}, ID урока={LessonId}, ID группы={GroupId}", model.Id, model.LessonId, model.GroupId);

            var element = await _lessonGroupStorage.GetElement(model);

            if (element == null)
            {
                _logger.LogWarning("Связь урок-группа не найдена. Критерии: ID={Id}", model.Id);
                return null;
            }

            _logger.LogInformation("Найдена связь урок-группа: ID={Id}, Урок={LessonId}, Группа={GroupId}", element.Id, element.LessonId, element.GroupId);
            return element;
        }

        public async Task<bool> Create(LessonGroupBindingModel model)
        {
            _logger.LogInformation("Создание новой связи урок-группа. Урок={LessonId}, Группа={GroupId}", model?.LessonId, model?.GroupId);

            CheckModel(model);
            var result = await _lessonGroupStorage.Insert(model);

            if (result == null)
            {
                _logger.LogError("Ошибка создания связи урок-группа. Урок={LessonId}, Группа={GroupId}", model.LessonId, model.GroupId);
                return false;
            }

            _logger.LogInformation("Успешно создана связь урок-группа: ID={Id}", result.Id);
            return true;
        }

        public async Task<bool> Update(LessonGroupBindingModel model)
        {
            _logger.LogInformation("Обновление связи урок-группа. ID={Id}", model?.Id);

            CheckModel(model);
            var result = await _lessonGroupStorage.Update(model);

            if (result == null)
            {
                _logger.LogError("Ошибка обновления связи урок-группа ID={Id}", model.Id);
                return false;
            }

            _logger.LogInformation("Успешно обновлена связь урок-группа: ID={Id}", result.Id);
            return true;
        }

        public async Task<bool> Delete(LessonGroupBindingModel model)
        {
            _logger.LogInformation("Удаление связи урок-группа. ID={Id}", model?.Id);

            CheckModel(model);
            var result = await _lessonGroupStorage.Delete(model);

            if (result == null)
            {
                _logger.LogError("Ошибка удаления связи урок-группа ID={Id}", model.Id);
                return false;
            }

            _logger.LogInformation("Успешно удалена связь урок-группа: ID={Id}", model.Id);
            return true;
        }

        private void CheckModel(LessonGroupBindingModel model)
        {
            if (model == null)
            {
                _logger.LogError("Ошибка: модель связи урок-группа равна null");
                throw new ArgumentNullException(nameof(model));
            }

            // Дополнительные проверки можно добавить здесь
            _logger.LogDebug("Проверка модели связи урок-группа: ID урока={LessonId}, ID группы={GroupId}", model.LessonId, model.GroupId);
        }
    }
}