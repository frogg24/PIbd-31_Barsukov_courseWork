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

        public static Room? Create(RoomBindingModel model)
        {
            if (model == null) return null;

            return new Room()
            {
                Id = model.Id,
                Number = model.Number,
                Available = model.Available,
                BuildingId = model.BuildingId,
            };
        }

        public void Update(RoomBindingModel model)
        {
            if (model == null) return;

            Number = model.Number;
            Available = model.Available;
            BuildingId = model.BuildingId; //TODO Это нормально обновлять корпус у аудитории??
        }

        public RoomViewModel GetViewModel => new()
        {
            Id = Id,
            Number = Number,
            Available = Available,
            BuildingId = BuildingId,
        };
    }
}
