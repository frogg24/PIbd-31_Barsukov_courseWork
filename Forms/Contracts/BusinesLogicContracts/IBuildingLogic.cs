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
        List<BuildingViewModel>? ReadList(BuildingSearchModel? model);
        BuildingViewModel? ReadElement(BuildingSearchModel model);
        bool Create(BuildingBindingModel model);
        bool Update(BuildingBindingModel model);
        bool Delete(BuildingBindingModel model);
    }
}
