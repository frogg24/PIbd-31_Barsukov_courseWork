using DataModels.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
    public class BuildingViewModel: IBuildingModel
    {
        public int Id { get; set; }

        [DisplayName("Номер корпуса")]
        public int Number { get; set; }
    }
}
