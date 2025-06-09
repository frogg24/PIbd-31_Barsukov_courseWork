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
    public class RoomTechnic: IRoomTechnicModel
    {
        public int Id { get; private set; }

        [Required]
        public int TechnicId { get; private set; }

        [Required]
        public int RoomId { get; private set; }

        [Required]
        public int Quantity { get; private set; }
        public virtual Technic Technic { get; set; }

        public virtual Room Room { get; set; }

        public static RoomTechnic? Create(UniversityDatabase context, RoomTechnicBindingModel model)
        {
            if (model == null) return null;

            return new RoomTechnic()
            {
                Id = model.Id,
                TechnicId = model.TechnicId,
                RoomId = model.RoomId,
                Quantity = model.Quantity,
                Room = context.Rooms.FirstOrDefault(x => x.Id == model.RoomId),
                Technic = context.Technics.FirstOrDefault(x => x.Id == model.TechnicId),
            };
        }

        public void Update(UniversityDatabase context, RoomTechnicBindingModel model)
        {
            if (model == null) return;

            //TODO не уверен что апдейт вообще нужен для промежуточных сущностей
            TechnicId = model.TechnicId;
            RoomId = model.RoomId;
            Quantity = model.Quantity;
            Room = context.Rooms.FirstOrDefault(x => x.Id == model.RoomId);
            Technic = context.Technics.FirstOrDefault(x => x.Id == model.TechnicId);
        }

        public RoomTechnicViewModel GetViewModel => new()
        {
            Id = Id,
            TechnicId = TechnicId,
            RoomId = RoomId,
            Quantity = Quantity,
            RoomNumber = Room.Number,
            TechnicName = Technic.Name,
            Descriprion = Technic.Description
        };
    }
}
