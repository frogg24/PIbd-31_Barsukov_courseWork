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
    public interface ISubjectLogic
    {
        Task<List<SubjectViewModel>?> ReadList(SubjectSearchModel? model);
        Task<SubjectViewModel?> ReadElement(SubjectSearchModel model);
        Task<bool> Create(SubjectBindingModel model);
        Task<bool> Update(SubjectBindingModel model);
        Task<bool> Delete(SubjectBindingModel model);
    }
}
