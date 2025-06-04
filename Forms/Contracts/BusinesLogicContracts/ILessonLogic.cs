using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BusinesLogicContracts
{
    public interface ILessonLogic
    {
        Task<List<LessonViewModel>?> ReadList(LessonSearchModel? model);
        Task<LessonViewModel?> ReadElement(LessonSearchModel model);
        //bool ValidateTimeConflict(LessonBindingModel model); // Проверка коллизий расписания
        Task<LessonViewModel?> Create(LessonBindingModel model);
        Task<bool> Update(LessonBindingModel model);
        Task<bool> Delete(LessonBindingModel model);
    }

}
