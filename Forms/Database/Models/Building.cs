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
    public class Building:IBuildingModel
    {
        public int Id { get; private set; }

        [Required]
        public int Number { get; private set; }
        [ForeignKey("BuildingId")]
        public virtual List<Room> Rooms { get; set; } = new();

        public static Building? Create(BuildingBindingModel model)
        {
            if (model == null) return null;

            return new Building()
            {
                Id = model.Id,
                Number = model.Number,
            };
        }

        public void Update(BuildingBindingModel model)
        {
            if (model == null) return;

            Number = model.Number;
        }

        public BuildingViewModel GetViewModel => new()
        {
            Id = Id,
            Number = Number,
        };
    }
}
