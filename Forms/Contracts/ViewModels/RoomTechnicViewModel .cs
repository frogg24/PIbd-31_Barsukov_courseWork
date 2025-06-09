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

        [DisplayName("Аудитория")]
        public int RoomNumber { get; set; }

        [DisplayName("Названия техники")]
        public string TechnicName { get; set; } = string.Empty;
        
        [DisplayName("Описание техники")]
        public string? Descriprion { get; set; } = string.Empty;
    }
}
