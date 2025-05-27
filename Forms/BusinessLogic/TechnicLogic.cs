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
    public class TechnicLogic: ITechnicLogic
    {
        //private readonly ILogger _logger;
        private readonly ITechnicStorage _technicStorage;
        public TechnicLogic(/*ILogger<TechnicLogic> logger,*/ ITechnicStorage TechnicStorage)
        {
            //_logger = logger;
            _technicStorage = TechnicStorage;
        }
        public async Task<List<TechnicViewModel>?> ReadList(TechnicSearchModel? model)
        {
            //_logger.LogInformation("ReadList. TechnicName:{TechnicName}. Id:{Id}", model?.TechnicName, model?.Id);
            var list = model == null ? await _technicStorage.GetFullList() : await _technicStorage.GetFilteredList(model);
            if (list == null)
            {
                //_logger.LogWarning("ReadList return null list");
                return null;
            }
            //_logger.LogInformation("ReadList. Count:{Count}", list.Count);
            return list;
        }
        public async Task<TechnicViewModel?> ReadElement(TechnicSearchModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            //_logger.LogInformation("ReadElement. TechnicName:{TechnicName}. Id:{Id}", model.TechnicName, model.Id);
            var element = await _technicStorage.GetElement(model);
            if (element == null)
            {
                //_logger.LogWarning("ReadElement element not found");
                return null;
            }
            //_logger.LogInformation("ReadElement find. Id:{Id}", element.Id);
            return element;
        }
        public async Task<bool> Create(TechnicBindingModel model)
        {
            CheckModel(model);
            var result = await _technicStorage.Insert(model);
            if ( result == null)
            {
                //_logger.LogWarning("Insert operation failed");
                return false;
            }
            return true;
        }
        public async Task<bool> Update(TechnicBindingModel model)
        {
            CheckModel(model);
            var result = await _technicStorage.Update(model);
            if ( result == null)
            {
                //_logger.LogWarning("Update operation failed");
                return false;
            }
            return true;
        }
        public async Task<bool> Delete(TechnicBindingModel model)
        {
            CheckModel(model, false);
            //_logger.LogInformation("Delete. Id:{Id}", model.Id);
            var result = await _technicStorage.Delete(model);
            if ( result == null)
            {
                //_logger.LogWarning("Delete operation failed");
                return false;
            }
            return true;
        }
        private void CheckModel(TechnicBindingModel model, bool withParams = true)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!withParams)
            {
                return;
            }
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                throw new ArgumentException("Название техники не может быть пустым", nameof(model.Name));
            }

            // Проверка уникальности названия группы в рамках кафедры
            var existingTechnic = _technicStorage.GetElement(new TechnicSearchModel
            {
                Name = model.Name,
            }).Result;

            if (existingTechnic != null && existingTechnic.Id != model.Id&&
                string.Equals(existingTechnic.Name, model.Name, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"Техника с названием '{model.Name}' уже существует"
                );
            }
        }
    }
}
