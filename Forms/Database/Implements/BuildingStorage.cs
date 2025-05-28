using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using Database.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database.Implements
{
    public class BuildingStorage: IBuildingStorage
    {
        public async Task<List<BuildingViewModel>> GetFullList()
        {
            using var context = new UniversityDatabase();
            return await context.Buildings.Select(x => x.GetViewModel).ToListAsync();
        }
        public async Task<List<BuildingViewModel>> GetFilteredList(BuildingSearchModel model)
        {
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
                return null;
            }
            using var context = new UniversityDatabase();
            var building = await context.Buildings.FirstOrDefaultAsync(x => (model.Number.HasValue
            && x.Number == model.Number) || (model.Id.HasValue && x.Id == model.Id));

            return building?.GetViewModel;
        }
        public async Task<BuildingViewModel?> Insert(BuildingBindingModel model)
        {
            var newBuilding = Building.Create(model);
            if (newBuilding == null)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            await context.Buildings.AddAsync(newBuilding);
            await context.SaveChangesAsync();
            return newBuilding.GetViewModel;
        }
        public async Task<BuildingViewModel?> Update(BuildingBindingModel model)
        {
            using var context = new UniversityDatabase();
            var building = await context.Buildings.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (building == null)
            {
                return null;
            }
            building.Update(model);
            await context.SaveChangesAsync();
            return building.GetViewModel;
        }
        public async Task<BuildingViewModel?> Delete(BuildingBindingModel model)
        {
            using var context = new UniversityDatabase();
            var building = await context.Buildings.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (building != null)
            {
                context.Buildings.Remove(building);
                await context.SaveChangesAsync();
                return building.GetViewModel;
            }
            return null;
        }
    }
}
