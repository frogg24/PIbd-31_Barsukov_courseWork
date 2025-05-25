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
    public interface IBuildingLogic
    {
        Task<List<BuildingViewModel>?> ReadList(BuildingSearchModel? model);
        Task<BuildingViewModel?> ReadElement(BuildingSearchModel model);
        Task<bool> Create(BuildingBindingModel model);
        Task<bool> Update(BuildingBindingModel model);
        Task<bool> Delete(BuildingBindingModel model);
    }
}
