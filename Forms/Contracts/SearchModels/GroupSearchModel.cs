using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.SearchModels
{
    public class GroupSearchModel
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
        public int? DepartmentId { get; set; }
    }
}
