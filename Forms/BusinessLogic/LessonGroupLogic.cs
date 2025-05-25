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
    public class LessonGroupLogic: ILessonGroupLogic
    {
        //private readonly ILogger _logger;
        private readonly ILessonGroupStorage _lessonGroupStorage;
        public LessonGroupLogic(/*ILogger<LessonGroupLogic> logger,*/ ILessonGroupStorage LessonGroupStorage)
        {
            //_logger = logger;
            _lessonGroupStorage = LessonGroupStorage;
        }
        public async Task<List<LessonGroupViewModel>?> ReadList(LessonGroupSearchModel? model)
        {
            //_logger.LogInformation("ReadList. LessonGroupName:{LessonGroupName}. Id:{Id}", model?.LessonGroupName, model?.Id);
            var list = model == null ? await _lessonGroupStorage.GetFullList() : await _lessonGroupStorage.GetFilteredList(model);
            if (list == null)
            {
                //_logger.LogWarning("ReadList return null list");
                return null;
            }
            //_logger.LogInformation("ReadList. Count:{Count}", list.Count);
            return list;
        }
        public async Task<LessonGroupViewModel?> ReadElement(LessonGroupSearchModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            //_logger.LogInformation("ReadElement. LessonGroupName:{LessonGroupName}. Id:{Id}", model.LessonGroupName, model.Id);
            var element = await _lessonGroupStorage.GetElement(model);
            if (element == null)
            {
                //_logger.LogWarning("ReadElement element not found");
                return null;
            }
            //_logger.LogInformation("ReadElement find. Id:{Id}", element.Id);
            return element;
        }
        public async Task<bool> Create(LessonGroupBindingModel model)
        {
            CheckModel(model);
            var result = await _lessonGroupStorage.Insert(model);
            if (result == null)
            {
                //_logger.LogWarning("Insert operation failed");
                return false;
            }
            return true;
        }
        public async Task<bool> Update(LessonGroupBindingModel model)
        {
            CheckModel(model);
            var result = await _lessonGroupStorage.Update(model);
            if (result == null)
            {
                //_logger.LogWarning("Update operation failed");
                return false;
            }
            return true;
        }
        public async Task<bool> Delete(LessonGroupBindingModel model)
        {
            CheckModel(model);
            //_logger.LogInformation("Delete. Id:{Id}", model.Id);
            var result = await _lessonGroupStorage.Delete(model);
            if (result == null)
            {
                //_logger.LogWarning("Delete operation failed");
                return false;
            }
            return true;
        }
        private void CheckModel(LessonGroupBindingModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
        }
    }
}
