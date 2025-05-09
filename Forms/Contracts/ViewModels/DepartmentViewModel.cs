using DataModels.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
    public class DepartmentViewModel: IDepartmentModel
    {
        public int Id { get; set; }

        [DisplayName("Название кафедры")]
        public string Name { get; set; } = string.Empty;
    }
}
