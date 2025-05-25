using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.StorageContracts
{
    public interface IHistoryStorage
    {
        Task<List<HistoryViewModel>> GetFullList();
        Task<List<HistoryViewModel>> GetFilteredList(HistorySearchModel model);
        Task<HistoryViewModel?> GetElement(HistorySearchModel model);
        Task<HistoryViewModel?> Insert(HistoryBindingModel model);
        Task<HistoryViewModel?> Update(HistoryBindingModel model);
        Task<HistoryViewModel?> Delete(HistoryBindingModel model);
    }
}
