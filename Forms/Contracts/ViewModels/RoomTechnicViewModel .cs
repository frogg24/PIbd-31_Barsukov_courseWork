using DataModels.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
    public class RoomTechnicViewModel: IRoomTechnicModel
    {
        public int Id { get; set; }

        [DisplayName("ID техники")]
        public int TechnicId { get; set; }

        [DisplayName("ID аудитории")]
        public int RoomId { get; set; }

        [DisplayName("Количество")]
        public int Quantity { get; set; }
    }
}
