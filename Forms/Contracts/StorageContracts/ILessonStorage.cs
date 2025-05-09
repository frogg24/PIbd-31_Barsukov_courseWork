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
    public interface ILessonStorage
    {
        List<LessonViewModel> GetFullList();
        List<LessonViewModel> GetFilteredList(LessonSearchModel model);
        LessonViewModel? GetElement(LessonSearchModel model);
        LessonViewModel? Insert(LessonBindingModel model);
        LessonViewModel? Update(LessonBindingModel model);
        LessonViewModel? Delete(LessonBindingModel model);
    }
}
