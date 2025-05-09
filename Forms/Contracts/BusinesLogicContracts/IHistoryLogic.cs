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
        List<HistoryViewModel>? ReadList(HistorySearchModel? model);
        HistoryViewModel? ReadElement(HistorySearchModel model);
        //bool CloseHistoryRecord(int historyId, DateTime endDate); // Закрыть запись истории
        bool Create(HistoryBindingModel model);
        bool Update(HistoryBindingModel model);
        bool Delete(HistoryBindingModel model);
    }
}
