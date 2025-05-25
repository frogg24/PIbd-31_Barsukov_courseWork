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
    public interface IDepartmentLogic
    {
        Task<List<DepartmentViewModel>?> ReadList(DepartmentSearchModel? model);
        Task<DepartmentViewModel?> ReadElement(DepartmentSearchModel model);
        Task<bool> Create(DepartmentBindingModel model);
        Task<bool> Update(DepartmentBindingModel model);
        Task<bool> Delete(DepartmentBindingModel model);
    }
}
