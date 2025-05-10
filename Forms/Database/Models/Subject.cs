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
    public class Subject: ISubjectModel
    {
        public int Id { get; private set; }

        [Required]
        public string Title { get; private set; } = string.Empty;

        [ForeignKey("SubjectId")]
        public virtual List<Lesson> Lessons { get; set; } = new();

        public static Subject? Create(SubjectBindingModel model)
        {
            if (model == null) return null; 

            return new Subject()
            {
                Id = model.Id,
                Title = model.Title,
            };
        }

        public void Update(SubjectBindingModel model)
        {
            if (model == null) return;

            Title = model.Title;
        }

        public SubjectViewModel GetViewModel => new()
        {
            Id = Id,
            Title = Title,
        };
    }
}
