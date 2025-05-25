using Contracts.BindingModels;
using Contracts.BusinesLogicContracts;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class HistoryLogic: IHistoryLogic
    {
        //private readonly ILogger _logger;
        private readonly IHistoryStorage _historyStorage;
        public HistoryLogic(/*ILogger<HistoryLogic> logger,*/ IHistoryStorage HistoryStorage)
        {
            //_logger = logger;
            _historyStorage = HistoryStorage;
        }
        public async Task<List<HistoryViewModel>?> ReadList(HistorySearchModel? model)
        {
            //_logger.LogInformation("ReadList. HistoryName:{HistoryName}. Id:{Id}", model?.HistoryName, model?.Id);
            var list = model == null ?await _historyStorage.GetFullList() : await _historyStorage.GetFilteredList(model);
            if (list == null)
            {
                //_logger.LogWarning("ReadList return null list");
                return null;
            }
            //_logger.LogInformation("ReadList. Count:{Count}", list.Count);
            return list;
        }
        public async Task<HistoryViewModel?> ReadElement(HistorySearchModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            //_logger.LogInformation("ReadElement. HistoryName:{HistoryName}. Id:{Id}", model.HistoryName, model.Id);
            var element = await _historyStorage.GetElement(model);
            if (element == null)
            {
                //_logger.LogWarning("ReadElement element not found");
                return null;
            }
            //_logger.LogInformation("ReadElement find. Id:{Id}", element.Id);
            return element;
        }
        public async Task<bool> Create(HistoryBindingModel model)
        {
            CheckModel(model);
            var result = await _historyStorage.Insert(model);
            if ( result == null)
            {
                //_logger.LogWarning("Insert operation failed");
                return false;
            }
            return true;
        }
        public async Task<bool> Update(HistoryBindingModel model)
        {
            CheckModel(model);
            var result = await _historyStorage.Update(model);
            if ( result == null)
            {
                //_logger.LogWarning("Update operation failed");
                return false;
            }
            return true;
        }
        public async Task<bool> Delete(HistoryBindingModel model)
        {
            CheckModel(model, false);
            //_logger.LogInformation("Delete. Id:{Id}", model.Id);
            var result = await _historyStorage.Delete(model);
            if ( result == null)
            {
                //_logger.LogWarning("Delete operation failed");
                return false;
            }
            return true;
        }
        private void CheckModel(HistoryBindingModel model, bool withParams = true)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!withParams)
            {
                return;
            }
            if (model.StartDate == DateTime.MinValue)
            {
                throw new ArgumentException("Дата начала не может быть пустой", nameof(model.StartDate));
            }
            if (model.EndDate.HasValue)
            {
                if (model.EndDate < model.StartDate)
                {
                    throw new ArgumentException("Дата окончания не может быть раньше даты начала",
                        nameof(model.EndDate));
                }
            }
            if (string.IsNullOrWhiteSpace(model.Comment))
            {
                throw new ArgumentException("Комментарий не может быть пустым", nameof(model.Comment));
            }
        }
    }
}
