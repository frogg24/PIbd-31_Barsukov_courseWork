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
    public class TechnicStorage: ITechnicStorage
    {
        public async Task<List<TechnicViewModel>> GetFullList()
        {
            using var context = new UniversityDatabase();
            return await context.Technics.Select(x => x.GetViewModel).ToListAsync();
        }
        public async Task<List<TechnicViewModel>> GetFilteredList(TechnicSearchModel model)
        {
            using var context = new UniversityDatabase();

            var query = context.Technics.AsQueryable();

            if (model.Id.HasValue)
            {
                query = query.Where(x => x.Id == model.Id.Value);
            }
            if (!string.IsNullOrEmpty(model.Name))
            {
                var nameLower = model.Name.ToLower();
                query = query.Where(x => x.Name.ToLower().Contains(nameLower));
            }

            return await query.Select(x => x.GetViewModel).ToListAsync();
        }

        public async Task<TechnicViewModel?> GetElement(TechnicSearchModel model)
        {
            using var context = new UniversityDatabase();

            if (model.Id.HasValue)
            {
                var tec = await context.Technics.FirstOrDefaultAsync(x => x.Id == model.Id.Value);
                return tec?.GetViewModel;
            }

            if (!string.IsNullOrEmpty(model.Name))
            {
                var tec = await context.Technics.FirstOrDefaultAsync(x => x.Name.Equals(model.Name));
                return tec?.GetViewModel;
            }

            return null;
        }
        public async Task<TechnicViewModel?> Insert(TechnicBindingModel model)
        {
            var newTechnic = Technic.Create(model);
            if (newTechnic == null)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            await context.Technics.AddAsync(newTechnic);
            await context.SaveChangesAsync();
            return newTechnic.GetViewModel;
        }
        public async Task<TechnicViewModel?> Update(TechnicBindingModel model)
        {
            using var context = new UniversityDatabase();
            var Technic = await context.Technics.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (Technic == null)
            {
                return null;
            }
            Technic.Update(model);
            await context.SaveChangesAsync();
            return Technic.GetViewModel;
        }
        public async Task<TechnicViewModel?> Delete(TechnicBindingModel model)
        {
            using var context = new UniversityDatabase();
            var Technic = await context.Technics.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (Technic != null)
            {
                context.Technics.Remove(Technic);
                await context.SaveChangesAsync();
                return Technic.GetViewModel;
            }
            return null;
        }
    }
}
