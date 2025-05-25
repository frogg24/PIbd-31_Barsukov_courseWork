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
    public interface IRoomStorage
    {
        Task<List<RoomViewModel>> GetFullList();
        Task<List<RoomViewModel>> GetFilteredList(RoomSearchModel model);
        Task<RoomViewModel?> GetElement(RoomSearchModel model);
        Task<RoomViewModel?> Insert(RoomBindingModel model);
        Task<RoomViewModel?> Update(RoomBindingModel model);
        Task<RoomViewModel?>? Delete(RoomBindingModel model);
    }
}
