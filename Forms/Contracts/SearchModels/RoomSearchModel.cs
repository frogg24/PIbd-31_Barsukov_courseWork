using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.SearchModels
{
    public class RoomSearchModel
    {
        public int? Id { get; set; }
        public int? Number { get; set; }
        public bool? Available { get; set; }
        public int? BuildingId { get; set; }
    }
}
