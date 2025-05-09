using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.SearchModels
{
    public class LessonGroupsSearchModel
    {
        public int? Id { get; set; }
        public int? LessonId { get; set; }
        public int? GroupId { get; set; }
    }
}
