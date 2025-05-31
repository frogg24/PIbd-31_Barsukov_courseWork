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
    public class Group: IGroupModel
    {
        public int Id { get; private set; }

        [Required]
        public string Name { get; private set; } = string.Empty;
        [Required]
        public int DepartmentId { get; private set; }

        [ForeignKey("GroupId")]
        public virtual List<LessonGroup> LessonGroups { get; set; } = new();

        public virtual Department Department { get; set; }

        public static Group? Create(UniversityDatabase context, GroupBindingModel model)
        {
            if (model == null) return null;

            return new Group()
            {
                Id = model.Id,
                Name = model.Name,
                DepartmentId = model.DepartmentId, 
                Department = context.Departments.FirstOrDefault(d => d.Id == model.DepartmentId)
            };
        }

        public void Update(UniversityDatabase context, GroupBindingModel model)
        {
            if (model == null) return;

            Name = model.Name;
            DepartmentId = model.DepartmentId;
            Department = context.Departments.FirstOrDefault(d => d.Id == model.DepartmentId);
        }

        public GroupViewModel GetViewModel => new()
        {
            Id = Id,
            Name = Name,
            DepartmentId = DepartmentId,
            DepartmentName = Department.Name
        };
    }
}
