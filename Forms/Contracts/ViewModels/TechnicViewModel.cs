using DataModels.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
    public class TechnicViewModel: ITechnicModel
    {
        public int Id { get; set; }

        [DisplayName("Название")]
        public string Name { get; set; } = string.Empty;
        [DisplayName("Описание")]
        public string? Description { get; set; } = string.Empty;
    }
}
