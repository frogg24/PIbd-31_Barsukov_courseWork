using Contracts.BindingModels;
using Contracts.ViewModels;
using Contracts.SearchModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.StorageContracts
{
    public interface IGroupStorage
    {
        Task<List<GroupViewModel>> GetFullList();
        Task<List<GroupViewModel>> GetFilteredList(GroupSearchModel model);
        Task<GroupViewModel?> GetElement(GroupSearchModel model);
        Task<GroupViewModel?> Insert(GroupBindingModel model);
        Task<GroupViewModel?> Update(GroupBindingModel model);
        Task<GroupViewModel?> Delete(GroupBindingModel model);
    }
}
