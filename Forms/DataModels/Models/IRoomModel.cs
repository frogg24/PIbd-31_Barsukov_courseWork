using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.Models
{
    public interface IRoomModel : IId
    {
        int Number { get; }
        bool Available { get; }
        int BuildingId { get; }
    }
}
