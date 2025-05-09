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
    public class History: IHistoryModel
    {
        public int Id { get; private set; }

        [Required]
        public string Comment { get; private set; } = string.Empty;

        [Required]
        public int RoomId { get; private set; }
        [Required]
        public DateTime StartDate { get; private set; }
        public DateTime? EndDate { get; private set; }


        public static History? Create(HistoryBindingModel model)
        {
            if (model == null) return null;

            return new History()
            {
                Id = model.Id,
                Comment = model.Comment,
                RoomId = model.RoomId,
                StartDate = model.StartDate,
                EndDate = model.EndDate
            };
        }

        public void Update(HistoryBindingModel model)
        {
            if (model == null) return;

            //TODO мне кажется опять таки убрать изменение истории аудитории
            Comment = model.Comment;
            RoomId = model.RoomId;
            StartDate = model.StartDate;
            EndDate = model.EndDate;
        }

        public HistoryViewModel GetViewModel => new()
        {
            Id = Id,
            Comment = Comment,
            RoomId = RoomId,
            StartDate = StartDate,
            EndDate = EndDate
        };
    }
}
