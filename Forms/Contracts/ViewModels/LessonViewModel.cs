using DataModels.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
    public class LessonViewModel: ILessonModel
    {
        public int Id { get; set; }

        [DisplayName("ID аудитории")]
        public int RoomId { get; set; }

        [DisplayName("День недели")]
        public DayOfWeek Day { get; set; }

        [DisplayName("Время")]
        public int Time { get; set; }

        [DisplayName("ID предмета")]
        public int SubjectId { get; set; }

        [DisplayName("Название предмета")]
        public string SubjectTitle { get; set; }

        [DisplayName("Номер комнаты")]
        public string RoomNumber { get; set; }
    }
}
