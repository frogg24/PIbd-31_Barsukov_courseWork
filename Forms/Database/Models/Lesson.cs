using Contracts.BindingModels;
using Contracts.ViewModels;
using DataModels.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database.Models
{
    public class Lesson: ILessonModel
    {
        public int Id { get; private set; }

        [Required]
        public int RoomId { get; private set; }
        [Required]
        public DayOfWeek Day { get; private set; }
        [Required]
        public int Time { get; private set; }

        [Required]
        public int SubjectId { get; private set; }

        [ForeignKey("LessonId")]
        public virtual List<LessonGroup> LessonGroups { get; set; } = new();

        public static Lesson? Create(LessonBindingModel model)
        {
            if (model == null) return null;

            return new Lesson()
            {
                Id = model.Id,
                RoomId = model.RoomId,
                Day = model.Day,
                Time = model.Time,
                SubjectId = model.SubjectId,
            };
        }

        public void Update(LessonBindingModel model)
        {
            if (model == null) return;

            RoomId = model.RoomId;
            Day = model.Day;
            Time = model.Time;
            SubjectId = model.SubjectId;
        }

        public LessonViewModel GetViewModel => new()
        {
            Id = Id,
            RoomId = RoomId,
            Day = Day,
            Time = Time,
            SubjectId = SubjectId,
        };
    }
}
