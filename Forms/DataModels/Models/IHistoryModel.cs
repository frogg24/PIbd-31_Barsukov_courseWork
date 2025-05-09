using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.Models
{
    public interface IHistoryModel : IId
    {
        DateTime StartDate { get; }
        DateTime? EndDate { get; }
        string Comment { get; }
        int RoomId { get; }
    }
}
