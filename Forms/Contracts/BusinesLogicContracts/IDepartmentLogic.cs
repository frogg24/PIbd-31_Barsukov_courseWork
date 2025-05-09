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
        List<DepartmentViewModel>? ReadList(DepartmentSearchModel? model);
        DepartmentViewModel? ReadElement(DepartmentSearchModel model);
        bool Create(DepartmentBindingModel model);
        bool Update(DepartmentBindingModel model);
        bool Delete(DepartmentBindingModel model);
    }
}
