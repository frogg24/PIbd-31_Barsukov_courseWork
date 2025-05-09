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
        List<RoomViewModel>? ReadList(RoomSearchModel? model);
        RoomViewModel? ReadElement(RoomSearchModel model);
        bool CheckAvailability(int roomId); // Специфическая логика
        bool Create(RoomBindingModel model);
        bool Update(RoomBindingModel model);
        bool Delete(RoomBindingModel model);
    }
}
