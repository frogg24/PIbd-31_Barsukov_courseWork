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
        List<BuildingViewModel> GetFullList();
        List<BuildingViewModel> GetFilteredList(BuildingSearchModel model);
        BuildingViewModel? GetElement(BuildingSearchModel model);
        BuildingViewModel? Insert(BuildingBindingModel model);
        BuildingViewModel? Update(BuildingBindingModel model);
        BuildingViewModel? Delete(BuildingBindingModel model);
    }
}
