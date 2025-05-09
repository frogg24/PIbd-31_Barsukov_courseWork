using DataModels.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
    public class LessonGroupsViewModel: ILessonGroupModel
    {
        public int Id { get; set; }

        [DisplayName("ID занятия")]
        public int LessonId { get; set; }

        [DisplayName("ID группы")]
        public int GroupId { get; set; }
    }
}
