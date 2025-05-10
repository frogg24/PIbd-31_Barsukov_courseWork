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
    public interface ILessonGroupStorage
    {
        List<LessonGroupViewModel> GetFullList();
        List<LessonGroupViewModel> GetFilteredList(LessonGroupSearchModel model);
        LessonGroupViewModel? GetElement(LessonGroupSearchModel model);
        LessonGroupViewModel? Insert(LessonGroupBindingModel model);
        LessonGroupViewModel? Update(LessonGroupBindingModel model);
        LessonGroupViewModel? Delete(LessonGroupBindingModel model);
    }
}
