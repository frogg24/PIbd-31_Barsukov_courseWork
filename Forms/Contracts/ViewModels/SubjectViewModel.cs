using DataModels.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
    public class SubjectViewModel: ISubjectModel
    {
        public int Id { get; set; }

        [DisplayName("Название предмета")]
        public string Title { get; set; } = string.Empty;
    }
}
