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
    public class RoomTechnicLogic: IRoomTechnicLogic
    {
        //private readonly ILogger _logger;
        private readonly IRoomTechnicStorage _roomTechnicStorage;
        public RoomTechnicLogic(/*ILogger<RoomTechnicLogic> logger,*/ IRoomTechnicStorage RoomTechnicStorage)
        {
            //_logger = logger;
            _roomTechnicStorage = RoomTechnicStorage;
        }
        public async Task<List<RoomTechnicViewModel>?> ReadList(RoomTechnicSearchModel? model)
        {
            //_logger.LogInformation("ReadList. RoomTechnicName:{RoomTechnicName}. Id:{Id}", model?.RoomTechnicName, model?.Id);
            var list = model == null ? await _roomTechnicStorage.GetFullList() : await _roomTechnicStorage.GetFilteredList(model);
            if (list == null)
            {
                //_logger.LogWarning("ReadList return null list");
                return null;
            }
            //_logger.LogInformation("ReadList. Count:{Count}", list.Count);
            return list;
        }
        public async Task<RoomTechnicViewModel?> ReadElement(RoomTechnicSearchModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            //_logger.LogInformation("ReadElement. RoomTechnicName:{RoomTechnicName}. Id:{Id}", model.RoomTechnicName, model.Id);
            var element = await _roomTechnicStorage.GetElement(model);
            if (element == null)
            {
                //_logger.LogWarning("ReadElement element not found");
                return null;
            }
            //_logger.LogInformation("ReadElement find. Id:{Id}", element.Id);
            return element;
        }
        public async Task<bool> Create(RoomTechnicBindingModel model)
        {
            CheckModel(model);
            var result = await _roomTechnicStorage.Insert(model);
            if ( result == null)
            {
                //_logger.LogWarning("Insert operation failed");
                return false;
            }
            return true;
        }
        public async Task<bool> Update(RoomTechnicBindingModel model)
        {
            CheckModel(model);
            var result = await _roomTechnicStorage.Update(model);
            if (result == null)
            {
                //_logger.LogWarning("Update operation failed");
                return false;
            }
            return true;
        }
        public async Task<bool> Delete(RoomTechnicBindingModel model)
        {
            CheckModel(model);
            //_logger.LogInformation("Delete. Id:{Id}", model.Id);
            var result = await _roomTechnicStorage.Delete(model);
            if ( result == null)
            {
                //_logger.LogWarning("Delete operation failed");
                return false;
            }
            return true;
        }
        private void CheckModel(RoomTechnicBindingModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
        }
    }
}
