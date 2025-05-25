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
    public interface IHistoryLogic
    {
        Task<List<HistoryViewModel>?> ReadList(HistorySearchModel? model);
        Task<HistoryViewModel?> ReadElement(HistorySearchModel model);
        //bool CloseHistoryRecord(int historyId, DateTime endDate); // Закрыть запись истории
        Task<bool> Create(HistoryBindingModel model);
        Task<bool> Update(HistoryBindingModel model);
        Task<bool> Delete(HistoryBindingModel model);
    }
}
