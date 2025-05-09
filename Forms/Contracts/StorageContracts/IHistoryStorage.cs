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
        List<HistoryViewModel> GetFullList();
        List<HistoryViewModel> GetFilteredList(HistorySearchModel model);
        HistoryViewModel? GetElement(HistorySearchModel model);
        HistoryViewModel? Insert(HistoryBindingModel model);
        HistoryViewModel? Update(HistoryBindingModel model);
        HistoryViewModel? Delete(HistoryBindingModel model);
    }
}
