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
    public interface ILessonGroupLogic
    {
        List<LessonGroupViewModel>? ReadList(LessonGroupSearchModel? model);
        LessonGroupViewModel? ReadElement(LessonGroupSearchModel model);
        //bool AddGroupToLesson(int lessonId, int groupId); // Специфический метод
        //bool RemoveGroupFromLesson(int lessonId, int groupId);
        bool Create(LessonGroupBindingModel model);
        bool Update(LessonGroupBindingModel model);
        bool Delete(LessonGroupBindingModel model);
    }
}
