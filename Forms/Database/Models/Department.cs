using Contracts.BindingModels;
using Contracts.ViewModels;
using DataModels.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database.Models
{
    public class Department: IDepartmentModel
    {
        public int Id { get; private set; }

        [Required]
        public string Name { get; private set; } = string.Empty;

        [ForeignKey("DepartmentId")]
        public virtual List<Group> Groups { get; set; } = new();

        public static Department? Create(DepartmentBindingModel model)
        {
            if (model == null) return null;

            return new Department()
            {
                Id = model.Id,
                Name = model.Name,
            };
        }

        public void Update(DepartmentBindingModel model)
        {
            if (model == null) return;

            //TODO мне кажется опять таки убрать изменение истории аудитории
            Name = model.Name;
        }

        public DepartmentViewModel GetViewModel => new()
        {
            Id = Id,
            Name = Name,
        };
    }
}
