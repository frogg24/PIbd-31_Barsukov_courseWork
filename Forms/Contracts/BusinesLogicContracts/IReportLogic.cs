using Contracts.BindingModels;
using Contracts.Other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BusinesLogicContracts
{
    public interface IReportLogic
    {
        Task<byte[]> CreateDoc(RoomReport model);
        Task<byte[]> CreateRoomCard(RoomCard card);
        Task<byte[]> CreateAnalisis();
    }
}
