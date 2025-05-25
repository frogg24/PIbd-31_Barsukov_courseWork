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
    public interface ISubjectStorage
    {
        Task<List<SubjectViewModel>> GetFullList();
        Task<List<SubjectViewModel>> GetFilteredList(SubjectSearchModel model);
        Task<SubjectViewModel?> GetElement(SubjectSearchModel model);
        Task<SubjectViewModel?> Insert(SubjectBindingModel model);
        Task<SubjectViewModel?> Update(SubjectBindingModel model);
        Task<SubjectViewModel?> Delete(SubjectBindingModel model);
    }
}
