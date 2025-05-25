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
        Task<List<LessonGroupViewModel>> GetFullList();
        Task<List<LessonGroupViewModel>> GetFilteredList(LessonGroupSearchModel model);
        Task<LessonGroupViewModel?> GetElement(LessonGroupSearchModel model);
        Task<LessonGroupViewModel?> Insert(LessonGroupBindingModel model);
        Task<LessonGroupViewModel?> Update(LessonGroupBindingModel model);
        Task<LessonGroupViewModel?> Delete(LessonGroupBindingModel model);
    }
}
