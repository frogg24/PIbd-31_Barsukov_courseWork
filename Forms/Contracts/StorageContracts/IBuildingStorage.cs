using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.StorageContracts
{
    public interface IBuildingStorage
    {
        Task<List<BuildingViewModel>> GetFullList();
        Task<List<BuildingViewModel>> GetFilteredList(BuildingSearchModel model);
        Task<BuildingViewModel?> GetElement(BuildingSearchModel model);
        Task<BuildingViewModel?> Insert(BuildingBindingModel model);
        Task<BuildingViewModel?> Update(BuildingBindingModel model);
        Task<BuildingViewModel?> Delete(BuildingBindingModel model);
    }
}
