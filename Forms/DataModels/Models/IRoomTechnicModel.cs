using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.Models
{
    public interface IRoomTechnicModel : IId
    {
        int TechnicId { get; }
        int RoomId { get; }
        int Quantity { get; }
    }
}
