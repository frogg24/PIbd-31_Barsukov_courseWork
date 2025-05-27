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
    public class BuildingLogic: IBuildingLogic
    {
        //private readonly ILogger _logger;
        private readonly IBuildingStorage _buildingStorage;
        public BuildingLogic(/*ILogger<BuildingLogic> logger,*/ IBuildingStorage buildingStorage)
        {
            //_logger = logger;
            _buildingStorage = buildingStorage;
        }
        public async Task<List<BuildingViewModel>?> ReadList(BuildingSearchModel? model)
        {
            //_logger.LogInformation("ReadList. BuildingName:{BuildingName}. Id:{Id}", model?.BuildingName, model?.Id);
            var list = model == null ? await _buildingStorage.GetFullList() : await _buildingStorage.GetFilteredList(model);
            if (list == null)
            {
                //_logger.LogWarning("ReadList return null list");
                return null;
            }
            //_logger.LogInformation("ReadList. Count:{Count}", list.Count);
            return list;
        }
        public async Task<BuildingViewModel?> ReadElement(BuildingSearchModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            //_logger.LogInformation("ReadElement. BuildingName:{BuildingName}. Id:{Id}", model.BuildingName, model.Id);
            var element = await _buildingStorage.GetElement(model);
            if (element == null)
            {
                //_logger.LogWarning("ReadElement element not found");
                return null;
            }
            //_logger.LogInformation("ReadElement find. Id:{Id}", element.Id);
            return element;
        }
        public async Task<bool> Create(BuildingBindingModel model)
        {
            CheckModel(model);
            var result = await _buildingStorage.Insert(model);
            if (result == null)
            {
                //_logger.LogWarning("Insert operation failed");
                return false;
            }
            return true;
        }
        public async Task<bool> Update(BuildingBindingModel model)
        {
            CheckModel(model);
            var result = await _buildingStorage.Update(model);
            if (result == null)
            {
                //_logger.LogWarning("Update operation failed");
                return false;
            }
            return true;
        }
        public async Task<bool> Delete(BuildingBindingModel model)
        {
            CheckModel(model, false);
            //_logger.LogInformation("Delete. Id:{Id}", model.Id);
            var result = await _buildingStorage.Delete(model);
            if (result == null)
            {
                //_logger.LogWarning("Delete operation failed");
                return false;
            }
            return true;
        }
        private void CheckModel(BuildingBindingModel model, bool withParams = true)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!withParams)
            {
                return;
            }
            if (model.Number < 1)
            {
                throw new ArgumentException("Номер корпуса должен быть больше 0", nameof(model.Number));
            }
            //_logger.LogInformation("Building. BuildingName:{BuildingName}. Cost:{Cost}. Id:{Id}", model.BuildingName, model.Cost, model.Id);
            var element = _buildingStorage.GetElement(new BuildingSearchModel
            {
                Number = model.Number
            }).Result;
            Console.WriteLine($"Found element: {element?.Id}, Model ID: {model.Id}");
            if (element != null && element.Id != model.Id)
            {
                throw new InvalidOperationException("Корпус с таким номером уже есть");
            }
        }
    }
}
