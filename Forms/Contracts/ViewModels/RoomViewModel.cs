using DataModels.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
    public class RoomViewModel:IRoomModel
    {
        public int Id { get; set; }

        [DisplayName("Номер аудитории")]
        public int Number { get; set; }

        [DisplayName("В эксплуатации")]
        public bool Available { get; set; }

        public int BuildingId { get; set; }

        [DisplayName("Номер корпуса")]
        public int BuildingNumber { get; set; }

        public string DisplayString => $"{BuildingNumber}-{Number}";
    }
}
