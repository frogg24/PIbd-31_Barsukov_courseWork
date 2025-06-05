using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database.Implements
{
    public class BuildingStorage : IBuildingStorage
    {
        private readonly ILogger<BuildingStorage> _logger;

        public BuildingStorage(ILogger<BuildingStorage> logger)
        {
            _logger = logger;
        }

        public async Task<List<BuildingViewModel>> GetFullList()
        {
            _logger.LogInformation("Получение полного списка зданий");
            using var context = new UniversityDatabase();
            return await context.Buildings.Select(x => x.GetViewModel).ToListAsync();
        }

        public async Task<List<BuildingViewModel>> GetFilteredList(BuildingSearchModel model)
        {
            _logger.LogInformation($"Фильтрация списка зданий. Параметры: Id={model.Id}, Number={model.Number}");
            using var context = new UniversityDatabase();
            var query = context.Buildings.AsQueryable();

            if (model.Number.HasValue)
            {
                query = query.Where(x => x.Number.ToString().Contains(model.Number.ToString()));
            }

            if (model.Id.HasValue)
            {
                query = query.Where(x => x.Id == model.Id.Value);
            }

            return await query.Select(x => x.GetViewModel).ToListAsync();
        }

        public async Task<BuildingViewModel?> GetElement(BuildingSearchModel model)
        {
            if (!model.Number.HasValue && !model.Id.HasValue)
            {
                _logger.LogWarning("Попытка получить здание без указания Id или Number");
                return null;
            }

            _logger.LogInformation($"Поиск здания. Параметры: Id={model.Id}, Number={model.Number}");
            using var context = new UniversityDatabase();
            var building = await context.Buildings.FirstOrDefaultAsync(x => (model.Number.HasValue
                && x.Number == model.Number) || (model.Id.HasValue && x.Id == model.Id));

            if (building == null)
            {
                _logger.LogWarning("Здание не найдено");
            }

            return building?.GetViewModel;
        }

        public async Task<BuildingViewModel?> Insert(BuildingBindingModel model)
        {
            _logger.LogInformation("Создание нового здания");
            var newBuilding = Building.Create(model);
            if (newBuilding == null)
            {
                _logger.LogError("Ошибка при создании здания");
                return null;
            }

            using var context = new UniversityDatabase();
            await context.Buildings.AddAsync(newBuilding);
            await context.SaveChangesAsync();
            _logger.LogInformation($"Здание успешно создано. Id: {newBuilding.Id}");
            return newBuilding.GetViewModel;
        }

        public async Task<BuildingViewModel?> Update(BuildingBindingModel model)
        {
            _logger.LogInformation($"Обновление здания. Id: {model.Id}");
            using var context = new UniversityDatabase();
            var building = await context.Buildings.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (building == null)
            {
                _logger.LogWarning($"Здание с Id {model.Id} не найдено");
                return null;
            }

            building.Update(model);
            await context.SaveChangesAsync();
            _logger.LogInformation($"Здание с Id {model.Id} успешно обновлено");
            return building.GetViewModel;
        }

        public async Task<BuildingViewModel?> Delete(BuildingBindingModel model)
        {
            _logger.LogInformation($"Удаление здания. Id: {model.Id}");
            using var context = new UniversityDatabase();
            var building = await context.Buildings.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (building != null)
            {
                context.Buildings.Remove(building);
                await context.SaveChangesAsync();
                _logger.LogInformation($"Здание с Id {model.Id} успешно удалено");
                return building.GetViewModel;
            }

            _logger.LogWarning($"Здание с Id {model.Id} не найдено");
            return null;
        }
    }
}