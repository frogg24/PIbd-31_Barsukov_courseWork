using DataModels.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BindingModels
{
    public class LessonBindingModel: ILessonModel
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public DayOfWeek Day { get; set; }
        public int Time { get; set; }
        public int SubjectId { get; set; }
    }
}
