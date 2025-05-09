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
    public interface ILessonGroupsLogic
    {
        List<LessonGroupsViewModel>? ReadList(LessonGroupsSearchModel? model);
        LessonGroupsViewModel? ReadElement(LessonGroupsSearchModel model);
        //bool AddGroupToLesson(int lessonId, int groupId); // Специфический метод
        //bool RemoveGroupFromLesson(int lessonId, int groupId);
        bool Create(LessonGroupsBindingModel model);
        bool Update(LessonGroupsBindingModel model);
        bool Delete(LessonGroupsBindingModel model);
    }
}
