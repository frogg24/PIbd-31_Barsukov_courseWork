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
    public class TechnicStorage: ITechnicStorage
    {
        public List<TechnicViewModel> GetFullList()
        {
            using var context = new UniversityDatabase();
            return context.Technics.Select(x => x.GetViewModel).ToList();
        }
        public List<TechnicViewModel> GetFilteredList(TechnicSearchModel model)
        {
            using var context = new UniversityDatabase();

            var query = context.Technics.AsQueryable();

            if (model.Id.HasValue)
            {
                query = query.Where(x => x.Id == model.Id.Value);
            }
            if (!string.IsNullOrEmpty(model.Name))
            {
                query = query.Where(x => x.Name == model.Name);
            }

            return query.Select(x => x.GetViewModel).ToList();
        }

        public TechnicViewModel? GetElement(TechnicSearchModel model)
        {
            using var context = new UniversityDatabase();

            if (model.Id.HasValue)
            {
                return context.Technics
                    .FirstOrDefault(x => x.Id == model.Id.Value)?
                    .GetViewModel;
            }

            if (!string.IsNullOrEmpty(model.Name))
            {
                return context.Technics
                    .FirstOrDefault(x => x.Name.Equals(model.Name, StringComparison.OrdinalIgnoreCase))?
                    .GetViewModel;
            }

            return null;
        }
        public TechnicViewModel? Insert(TechnicBindingModel model)
        {
            var newTechnic = Technic.Create(model);
            if (newTechnic == null)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            context.Technics.Add(newTechnic);
            context.SaveChanges();
            return newTechnic.GetViewModel;
        }
        public TechnicViewModel? Update(TechnicBindingModel model)
        {
            using var context = new UniversityDatabase();
            var Technic = context.Technics.FirstOrDefault(x => x.Id == model.Id);
            if (Technic == null)
            {
                return null;
            }
            Technic.Update(model);
            context.SaveChanges();
            return Technic.GetViewModel;
        }
        public TechnicViewModel? Delete(TechnicBindingModel model)
        {
            using var context = new UniversityDatabase();
            var Technic = context.Technics.FirstOrDefault(x => x.Id == model.Id);
            if (Technic != null)
            {
                context.Technics.Remove(Technic);
                context.SaveChanges();
                return Technic.GetViewModel;
            }
            return null;
        }
    }
}
