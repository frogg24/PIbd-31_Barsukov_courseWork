using DataModels.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BindingModels
{
    public class LessonGroupsBindingModel: ILessonGroupModel
    {
        public int Id { get; set; }
        public int LessonId { get; set; }
        public int GroupId { get; set; }
    }
}
