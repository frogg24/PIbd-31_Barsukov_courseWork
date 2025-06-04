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

        public virtual Subject Subject { get; set; }
        public virtual Room Room { get; set; }

        public static Lesson? Create(UniversityDatabase context, LessonBindingModel model)
        {
            if (model == null) return null;

            return new Lesson()
            {
                Id = model.Id,
                RoomId = model.RoomId,
                Day = model.Day,
                Time = model.Time,
                SubjectId = model.SubjectId,
                
                Subject = context.Subjects.FirstOrDefault(d => d.Id == model.SubjectId),
                Room = context.Rooms.FirstOrDefault(d => d.Id == model.RoomId),
            };
        }

        public void Update(UniversityDatabase context, LessonBindingModel model)
        {
            if (model == null) return;

            RoomId = model.RoomId;
            Day = model.Day;
            Time = model.Time;
            SubjectId = model.SubjectId;

            Subject = context.Subjects.FirstOrDefault(d => d.Id == model.SubjectId);
            Room = context.Rooms.FirstOrDefault(d => d.Id == model.RoomId);
        }

        public LessonViewModel GetViewModel => new()
        {
            Id = Id,
            RoomId = RoomId,
            Day = Day,
            Time = Time,
            SubjectId = SubjectId,

            SubjectTitle = Subject.Title,
            RoomNumber  = Room.Building.Number.ToString() + "-" + Room.Number.ToString(),
        };
    }
}
