using DataModels.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BindingModels
{
    public class SubjectBindingModel: ISubjectModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
    }
}
