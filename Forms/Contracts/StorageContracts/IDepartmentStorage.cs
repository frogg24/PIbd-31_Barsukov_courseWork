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
    public interface IDepartmentStorage
    {
        Task<List<DepartmentViewModel>> GetFullList();
        Task<List<DepartmentViewModel>> GetFilteredList(DepartmentSearchModel model);
        Task<DepartmentViewModel?> GetElement(DepartmentSearchModel model);
        Task<DepartmentViewModel?> Insert(DepartmentBindingModel model);
        Task<DepartmentViewModel?> Update(DepartmentBindingModel model);
        Task<DepartmentViewModel?> Delete(DepartmentBindingModel model);
    }
}
