using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.SearchModels
{
    public class LessonSearchModel
    {
        public int? Id { get; set; }
        public int? RoomId { get; set; }
        public DayOfWeek? Day { get; set; }
        public int? Time { get; set; } //номер пары
        public int? SubjectId { get; set; }
    }
}
