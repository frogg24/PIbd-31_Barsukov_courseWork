using Contracts.BindingModels;
using Contracts.ViewModels;
using Contracts.SearchModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.StorageContracts
{
    public interface ILessonGroupsStorage
    {
        List<LessonGroupsViewModel> GetFullList();
        List<LessonGroupsViewModel> GetFilteredList(LessonGroupsSearchModel model);
        LessonGroupsViewModel? GetElement(LessonGroupsSearchModel model);
        LessonGroupsViewModel? Insert(LessonGroupsBindingModel model);
        LessonGroupsViewModel? Update(LessonGroupsBindingModel model);
        LessonGroupsViewModel? Delete(LessonGroupsBindingModel model);
    }
}
