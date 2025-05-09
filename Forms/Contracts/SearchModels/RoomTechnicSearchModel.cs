using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.SearchModels
{
    public class RoomTechnicSearchModel
    {
        public int? Id { get; set; }
        public int? TechnicId { get; set; }
        public int? RoomId { get; set; }
    }
}
