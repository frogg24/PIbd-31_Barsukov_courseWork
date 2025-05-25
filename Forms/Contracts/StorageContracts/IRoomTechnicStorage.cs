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
        Task<List<RoomTechnicViewModel>> GetFullList();
        Task<List<RoomTechnicViewModel>> GetFilteredList(RoomTechnicSearchModel model);
        Task<RoomTechnicViewModel?> GetElement(RoomTechnicSearchModel model);
        Task<RoomTechnicViewModel?> Insert(RoomTechnicBindingModel model);
        Task<RoomTechnicViewModel?> Update(RoomTechnicBindingModel model);
        Task<RoomTechnicViewModel?> Delete(RoomTechnicBindingModel model);
    }
}
