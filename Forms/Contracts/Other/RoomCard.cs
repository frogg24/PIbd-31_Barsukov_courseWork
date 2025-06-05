using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.Other
{
    public class RoomCard
    {
        public int RoomId { get; set; }
        public int RoomNumber { get; set; }
        public int BuildingNumber { get; set; }
        public List<RoomTechnicViewModel> RoomTechnics { get; set; } = new();
        public List<HistoryViewModel> Histories { get; set; } = new();
        public string FontStyle { get; set; }
        public string FontSize { get; set; }
    }
}
