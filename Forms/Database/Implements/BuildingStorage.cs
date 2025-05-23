using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using Database.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database.Implements
{
    public class BuildingStorage: IBuildingStorage
    {
        public List<BuildingViewModel> GetFullList()
        {
            using var context = new UniversityDatabase();
            return context.Buildings.Select(x => x.GetViewModel).ToList();
        }
        public List<BuildingViewModel> GetFilteredList(BuildingSearchModel model)
        {
            if (!model.Number.HasValue)
            {
                return new();
            }
            using var context = new UniversityDatabase();
            return context.Buildings.Where(x => x.Number.ToString().Contains(model.Number.ToString())).Select(x => x.GetViewModel).ToList();
        }
        public BuildingViewModel? GetElement(BuildingSearchModel model)
        {
            if (!model.Number.HasValue && !model.Id.HasValue)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            return context.Buildings.FirstOrDefault(x => (model.Number.HasValue
            && x.Number == model.Number) || (model.Id.HasValue && x.Id == model.Id))?.GetViewModel;
        }
        public BuildingViewModel? Insert(BuildingBindingModel model)
        {
            var newBuilding = Building.Create(model);
            if (newBuilding == null)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            context.Buildings.Add(newBuilding);
            context.SaveChanges();
            return newBuilding.GetViewModel;
        }
        public BuildingViewModel? Update(BuildingBindingModel model)
        {
            using var context = new UniversityDatabase();
            var building = context.Buildings.FirstOrDefault(x => x.Id == model.Id);
            if (building == null)
            {
                return null;
            }
            building.Update(model);
            context.SaveChanges();
            return building.GetViewModel;
        }
        public BuildingViewModel? Delete(BuildingBindingModel model)
        {
            using var context = new UniversityDatabase();
            var building = context.Buildings.FirstOrDefault(x => x.Id == model.Id);
            if (building != null)
            {
                context.Buildings.Remove(building);
                context.SaveChanges();
                return building.GetViewModel;
            }
            return null;
        }
    }
}
