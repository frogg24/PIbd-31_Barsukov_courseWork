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
    public interface IRoomLogic
    {
        Task<List<RoomViewModel>?> ReadList(RoomSearchModel? model);
        Task<RoomViewModel?> ReadElement(RoomSearchModel model);
        Task<bool> CheckAvailability(int roomId); // Специфическая логика
        Task<RoomViewModel> Create(RoomBindingModel model);
        Task<bool> Update(RoomBindingModel model);
        Task<bool> Delete(RoomBindingModel model);
    }
}
