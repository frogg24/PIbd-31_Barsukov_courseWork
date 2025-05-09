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
        List<LessonViewModel>? ReadList(LessonSearchModel? model);
        LessonViewModel? ReadElement(LessonSearchModel model);
        //bool ValidateTimeConflict(LessonBindingModel model); // Проверка коллизий расписания
        bool Create(LessonBindingModel model);
        bool Update(LessonBindingModel model);
        bool Delete(LessonBindingModel model);
    }

}
