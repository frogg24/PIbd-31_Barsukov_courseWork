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
    public class RoomLogic: IRoomLogic
    {
        //private readonly ILogger _logger;
        private readonly IRoomStorage _roomStorage;
        public RoomLogic(/*ILogger<RoomLogic> logger,*/ IRoomStorage RoomStorage)
        {
            //_logger = logger;
            _roomStorage = RoomStorage;
        }
        public async Task<bool> CheckAvailability(int roomId)
        {
            var room = await _roomStorage.GetElement(new RoomSearchModel { Id = roomId });

            if (room == null)
            {
                throw new ArgumentException($"Аудитория с ID {roomId} не найдена");
            }

            return room.Available;
        }
        public async Task<List<RoomViewModel>?> ReadList(RoomSearchModel? model)
        {
            //_logger.LogInformation("ReadList. RoomName:{RoomName}. Id:{Id}", model?.RoomName, model?.Id);
            var list = model == null ? await _roomStorage.GetFullList() : await _roomStorage.GetFilteredList(model);
            if (list == null)
            {
                //_logger.LogWarning("ReadList return null list");
                return null;
            }
            //_logger.LogInformation("ReadList. Count:{Count}", list.Count);
            return list;
        }
        public async Task<RoomViewModel?> ReadElement(RoomSearchModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            //_logger.LogInformation("ReadElement. RoomName:{RoomName}. Id:{Id}", model.RoomName, model.Id);
            var element = await _roomStorage.GetElement(model);
            if (element == null)
            {
                //_logger.LogWarning("ReadElement element not found");
                return null;
            }
            //_logger.LogInformation("ReadElement find. Id:{Id}", element.Id);
            return element;
        }
        public async Task<RoomViewModel> Create(RoomBindingModel model)
        {
            CheckModel(model);
            var result = await _roomStorage.Insert(model);
            if ( result == null)
            {
                //_logger.LogWarning("Insert operation failed");
                return null;
            }
            return result;
        }
        public async Task<bool> Update(RoomBindingModel model)
        {
            CheckModel(model);
            var result = await _roomStorage.Update(model);
            if ( result == null)
            {
                //_logger.LogWarning("Update operation failed");
                return false;
            }
            return true;
        }
        public async Task<bool> Delete(RoomBindingModel model)
        {
            CheckModel(model, false);
            //_logger.LogInformation("Delete. Id:{Id}", model.Id);
            var result = await _roomStorage.Delete(model);
            if (result == null)
            {
                //_logger.LogWarning("Delete operation failed");
                return false;
            }
            return true;
        }
        private void CheckModel(RoomBindingModel model, bool withParams = true)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!withParams)
            {
                return;
            }

            if (model.Number <= 0)
            {
                throw new ArgumentException("Номер аудитории должен быть больше 0", nameof(model.Number));
            }

            var existingRoom = _roomStorage.GetElement(new RoomSearchModel
            {
                Number = model.Number,
                BuildingId = model.BuildingId
            }).Result;

            if (existingRoom != null && existingRoom.Id != model.Id)
            {
                throw new InvalidOperationException(
                    $"Аудитория с номером {model.Number} уже существует в здании {model.BuildingId}"
                );
            }
        }
    }
}
