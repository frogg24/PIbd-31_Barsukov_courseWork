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
    public class DepartmentLogic: IDepartmentLogic
    {
        //private readonly ILogger _logger;
        private readonly IDepartmentStorage _departmentStorage;
        public DepartmentLogic(/*ILogger<DepartmentLogic> logger,*/ IDepartmentStorage DepartmentStorage)
        {
            //_logger = logger;
            _departmentStorage = DepartmentStorage;
        }
        public async Task<List<DepartmentViewModel>?> ReadList(DepartmentSearchModel? model)
        {
            //_logger.LogInformation("ReadList. DepartmentName:{DepartmentName}. Id:{Id}", model?.DepartmentName, model?.Id);
            var list = model == null ? await _departmentStorage.GetFullList() : await _departmentStorage.GetFilteredList(model);
            if (list == null)
            {
                //_logger.LogWarning("ReadList return null list");
                return null;
            }
            //_logger.LogInformation("ReadList. Count:{Count}", list.Count);
            return list;
        }
        public async Task<DepartmentViewModel?> ReadElement(DepartmentSearchModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            //_logger.LogInformation("ReadElement. DepartmentName:{DepartmentName}. Id:{Id}", model.DepartmentName, model.Id);
            var element = await _departmentStorage.GetElement(model);
            if (element == null)
            {
                //_logger.LogWarning("ReadElement element not found");
                return null;
            }
            //_logger.LogInformation("ReadElement find. Id:{Id}", element.Id);
            return element;
        }
        public async Task<bool> Create(DepartmentBindingModel model)
        {
            CheckModel(model);
            var result = await _departmentStorage.Insert(model);
            if ( result== null)
            {
                //_logger.LogWarning("Insert operation failed");
                return false;
            }
            return true;
        }
        public async Task<bool> Update(DepartmentBindingModel model)
        {
            CheckModel(model);
            var result = await _departmentStorage.Update(model);
            if ( result == null)
            {
                //_logger.LogWarning("Update operation failed");
                return false;
            }
            return true;
        }
        public async Task<bool> Delete(DepartmentBindingModel model)
        {
            CheckModel(model, false);
            //_logger.LogInformation("Delete. Id:{Id}", model.Id);
            var result = await (_departmentStorage.Delete(model));
            if (result == null)
            {
                //_logger.LogWarning("Delete operation failed");
                return false;
            }
            return true;
        }
        private void CheckModel(DepartmentBindingModel model, bool withParams = true)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!withParams)
            {
                return;
            }
            if (string.IsNullOrEmpty(model.Name))
            {
                throw new ArgumentException("Название кафедры не может быть пустым", nameof(model.Name));
            }
            //_logger.LogInformation("Department. DepartmentName:{DepartmentName}. Cost:{Cost}. Id:{Id}", model.DepartmentName, model.Cost, model.Id);
            var element = _departmentStorage.GetElement(new DepartmentSearchModel
            {
                Name = model.Name
            }).Result;
            if (element != null && element.Id != model.Id)
            {
                throw new InvalidOperationException("Кафедра с таким названием уже есть");
            }
        }
    }
}
