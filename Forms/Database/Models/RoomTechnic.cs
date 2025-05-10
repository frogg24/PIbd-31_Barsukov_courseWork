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

        [ForeignKey("TechnicId")]
        public virtual Technic Technic { get; set; }

        [ForeignKey("RoomId")]
        public virtual Room Room { get; set; }

        public static RoomTechnic? Create(RoomTechnicBindingModel model)
        {
            if (model == null) return null;

            return new RoomTechnic()
            {
                Id = model.Id,
                TechnicId = model.TechnicId,
                RoomId = model.RoomId,
                Quantity = model.Quantity
            };
        }

        public void Update(RoomTechnicBindingModel model)
        {
            if (model == null) return;

            //TODO не уверен что апдейт вообще нужен для промежуточных сущностей
            TechnicId = model.TechnicId;
            RoomId = model.RoomId;
            Quantity = model.Quantity;
        }

        public RoomTechnicViewModel GetViewModel => new()
        {
            Id = Id,
            TechnicId = TechnicId,
            RoomId = RoomId,
            Quantity = Quantity
        };
    }
}
