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
    public class Room: IRoomModel
    {
        public int Id { get; private set; }

        [Required]
        public int Number { get; private set; }
        [Required]
        public bool Available { get; private set; }
        [Required]
        public int BuildingId { get; private set; }

        [ForeignKey("RoomId")]
        public virtual List<RoomTechnic> RoomTechnics { get; set; } = new();
        [ForeignKey("RoomId")]
        public virtual List<History> Histories { get; set; } = new();
        [ForeignKey("RoomId")]
        public virtual List<Lesson> Lessons { get; set; } = new();

        public virtual Building Building { get; set; }

        public static Room? Create(UniversityDatabase context ,RoomBindingModel model)
        {
            if (model == null) return null;

            return new Room()
            {
                Id = model.Id,
                Number = model.Number,
                Available = model.Available,
                BuildingId = model.BuildingId,

                Building = context.Buildings.FirstOrDefault(b => b.Id == model.BuildingId)
            };
        }

        public void Update(UniversityDatabase context, RoomBindingModel model)
        {
            if (model == null) return;

            Number = model.Number;
            Available = model.Available;
            BuildingId = model.BuildingId; //TODO Это нормально обновлять корпус у аудитории??
            Building = context.Buildings.FirstOrDefault(b => b.Id == model.BuildingId);
        }

        public RoomViewModel GetViewModel => new()
        {
            Id = Id,
            Number = Number,
            Available = Available,
            BuildingId = BuildingId,
            BuildingNumber = Building.Number,
        };
    }
}
