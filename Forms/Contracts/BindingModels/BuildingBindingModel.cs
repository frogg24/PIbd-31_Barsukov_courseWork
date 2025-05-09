using DataModels.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BindingModels
{
    public class BuildingBindingModel: IBuildingModel
    {
        public int Id { get; set; }
        public int Number { get; set; }
    }
}
