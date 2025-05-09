using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.Models
{
    public interface ILessonModel : IId
    {
        int RoomId { get; }
        DayOfWeek Day { get; } //доделать перечисление
        int Time { get; } //номер пары
        int SubjectId { get; }
    }
}
