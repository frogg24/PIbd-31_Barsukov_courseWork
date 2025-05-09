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
    public interface IRoomTechnicStorage
    {
        List<RoomTechnicViewModel> GetFullList();
        List<RoomTechnicViewModel> GetFilteredList(RoomTechnicSearchModel model);
        RoomTechnicViewModel? GetElement(RoomTechnicSearchModel model);
        RoomTechnicViewModel? Insert(RoomTechnicBindingModel model);
        RoomTechnicViewModel? Update(RoomTechnicBindingModel model);
        RoomTechnicViewModel? Delete(RoomTechnicBindingModel model);
    }
}
