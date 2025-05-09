using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BusinesLogicContracts
{
    public interface IGroupLogic
    {
        List<GroupViewModel>? ReadList(GroupSearchModel? model);
        GroupViewModel? ReadElement(GroupSearchModel model);
        bool Create(GroupBindingModel model);
        bool Update(GroupBindingModel model);
        bool Delete(GroupBindingModel model);
    }
}
