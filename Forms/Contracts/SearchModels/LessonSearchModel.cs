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
        public string? Day { get; set; }
        public TimeSpan? TimeFrom { get; set; }
        public TimeSpan? TimeTo { get; set; }
        public int? SubjectId { get; set; }
    }
}
