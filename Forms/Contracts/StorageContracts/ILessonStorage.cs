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
        Task<List<LessonViewModel>> GetFullList();
        Task<List<LessonViewModel>> GetFilteredList(LessonSearchModel model);
        Task<LessonViewModel?> GetElement(LessonSearchModel model);
        Task<LessonViewModel?> Insert(LessonBindingModel model);
        Task<LessonViewModel?> Update(LessonBindingModel model);
        Task<LessonViewModel?> Delete(LessonBindingModel model);
    }
}
