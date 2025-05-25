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
        Task<List<GroupViewModel>?> ReadList(GroupSearchModel? model);
        Task<GroupViewModel?> ReadElement(GroupSearchModel model);
        Task<bool> Create(GroupBindingModel model);
        Task<bool> Update(GroupBindingModel model);
        Task<bool> Delete(GroupBindingModel model);
    }
}
