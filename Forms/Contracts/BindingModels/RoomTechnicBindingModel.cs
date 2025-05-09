using DataModels.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BindingModels
{
    public class RoomTechnicBindingModel: IRoomTechnicModel
    {
        public int Id { get; set; }
        public int TechnicId { get; set; }
        public int RoomId { get; set; }
        public int Quantity { get; set; }
    }
}
