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
        Task<List<LessonGroupViewModel>?> ReadList(LessonGroupSearchModel? model);
        Task<LessonGroupViewModel?> ReadElement(LessonGroupSearchModel model);
        //bool AddGroupToLesson(int lessonId, int groupId); // Специфический метод
        //bool RemoveGroupFromLesson(int lessonId, int groupId);
        Task<bool> Create(LessonGroupBindingModel model);
        Task<bool> Update(LessonGroupBindingModel model);
        Task<bool> Delete(LessonGroupBindingModel model);
    }
}
