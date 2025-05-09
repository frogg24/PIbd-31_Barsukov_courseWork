using DataModels.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
    public class HistoryViewModel: IHistoryModel
    {
        public int Id { get; set; }

        [DisplayName("Дата начала")]
        public DateTime StartDate { get; set; }

        [DisplayName("Дата окончания")]
        public DateTime? EndDate { get; set; }

        [DisplayName("Комментарий")]
        public string Comment { get; set; } = string.Empty;

        [DisplayName("ID аудитории")]
        public int RoomId { get; set; }
    }
}
