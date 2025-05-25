using Contracts.BindingModels;
using Contracts.BusinesLogicContracts;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class LessonLogic: ILessonLogic
    {
        //private readonly ILogger _logger;
        private readonly ILessonStorage _lessonStorage;
        public LessonLogic(/*ILogger<LessonLogic> logger,*/ ILessonStorage LessonStorage)
        {
            //_logger = logger;
            _lessonStorage = LessonStorage;
        }
        public async Task<List<LessonViewModel>?> ReadList(LessonSearchModel? model)
        {
            //_logger.LogInformation("ReadList. LessonName:{LessonName}. Id:{Id}", model?.LessonName, model?.Id);
            var list = model == null ? await _lessonStorage.GetFullList() : await _lessonStorage.GetFilteredList(model);
            if (list == null)
            {
                //_logger.LogWarning("ReadList return null list");
                return null;
            }
            //_logger.LogInformation("ReadList. Count:{Count}", list.Count);
            return list;
        }
        public async Task<LessonViewModel?> ReadElement(LessonSearchModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            //_logger.LogInformation("ReadElement. LessonName:{LessonName}. Id:{Id}", model.LessonName, model.Id);
            var element = await _lessonStorage.GetElement(model);
            if (element == null)
            {
                //_logger.LogWarning("ReadElement element not found");
                return null;
            }
            //_logger.LogInformation("ReadElement find. Id:{Id}", element.Id);
            return element;
        }
        public async Task<bool> Create(LessonBindingModel model)
        {
            CheckModel(model);
            var result = await _lessonStorage.Insert(model);
            if ( result == null)
            {
                //_logger.LogWarning("Insert operation failed");
                return false;
            }
            return true;
        }
        public async Task<bool> Update(LessonBindingModel model)
        {
            CheckModel(model);
            var result = await _lessonStorage.Update(model);
            if ( result == null)
            {
                //_logger.LogWarning("Update operation failed");
                return false;
            }
            return true;
        }
        public async Task<bool> Delete(LessonBindingModel model)
        {
            CheckModel(model, false);
            var result = await _lessonStorage.Delete(model);
            //_logger.LogInformation("Delete. Id:{Id}", model.Id);
            if (result == null)
            {
                //_logger.LogWarning("Delete operation failed");
                return false;
            }
            return true;
        }
        private void CheckModel(LessonBindingModel model, bool withParams = true)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!withParams)
            {
                return;
            }

            // Проверка валидности времени (например, номера пары от 1 до 8)
            if (model.Time < 1 || model.Time > 8)
            {
                throw new ArgumentException("Номер пары должен быть в диапазоне 1-8", nameof(model.Time));
            }

            // Проверка наложения занятий
            var existingLesson = _lessonStorage.GetFilteredList(new LessonSearchModel
            {
                RoomId = model.RoomId,
                Day = model.Day,
                Time = model.Time
            }).Result.FirstOrDefault(x => x.Id != model.Id); // Исключаем текущую запись при обновлении

            if (existingLesson != null)
            {
                throw new InvalidOperationException(
                    $"Аудитория {model.RoomId} уже занята в {model.Day} на паре {model.Time}"
                );
            }
        }
    }
}
