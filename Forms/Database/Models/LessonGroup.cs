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
    public class LessonGroup: ILessonGroupModel
    {
        public int Id { get; private set; }

        [Required]
        public int LessonId { get; private set; }
   
        [Required]
        public int GroupId { get; private set; }
        public virtual Lesson Lesson { get; set; }

        public virtual Group Group { get; set; }
        public static LessonGroup? Create(UniversityDatabase context, LessonGroupBindingModel model)
        {
            if (model == null) return null;

            return new LessonGroup()
            {
                Id = model.Id,
                LessonId = model.LessonId,
                GroupId = model.GroupId,

                Lesson = context.Lessons.FirstOrDefault(d => d.Id == model.LessonId),
                Group = context.Groups.FirstOrDefault(d => d.Id == model.GroupId),
            };
        }

        public void Update(UniversityDatabase context, LessonGroupBindingModel model)
        {
            if (model == null) return;

            //TODO не уверен что апдейт вообще нужен для промежуточных сущностей
            LessonId = model.LessonId;
            GroupId = model.GroupId;
            Lesson = context.Lessons.FirstOrDefault(d => d.Id == model.LessonId);
            Group = context.Groups.FirstOrDefault(d => d.Id == model.GroupId);
        }

        public LessonGroupViewModel GetViewModel => new()
        {
            Id = Id,
            LessonId = LessonId,
            GroupId = GroupId
        };
    }
}
