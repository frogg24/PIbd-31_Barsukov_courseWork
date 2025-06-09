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
    public class Technic: ITechnicModel
    {
        public int Id { get; private set; }

        [Required]
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; } = null;

        [ForeignKey("TechnicId")]
        public virtual List<RoomTechnic> RoomTechnics { get; set; } = new();

        public static Technic? Create(TechnicBindingModel model)
        {
            if (model == null) return null;

            return new Technic()
            {
                Id = model.Id,
                Name = model.Name,
                Description = model.Description,
            };
        }

        public void Update(TechnicBindingModel model)
        {
            if (model == null) return;

            Name = model.Name;
            Description = model.Description;
        }

        public TechnicViewModel GetViewModel => new()
        {
            Id = Id,
            Name = Name,
            Description = Description,
        };
    }
}
