using DataModels.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
    public class GroupViewModel: IGroupModel
    {
        public int Id { get; set; }

        [DisplayName("Название группы")]
        public string Name { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        [DisplayName("Кафедра")]
        public string DepartmentName { get; set; } = string.Empty;

    }
}
