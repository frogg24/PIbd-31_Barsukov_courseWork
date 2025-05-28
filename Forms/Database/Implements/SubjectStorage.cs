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
    public class SubjectStorage: ISubjectStorage
    {
        public async Task<List<SubjectViewModel>> GetFullList()
        {
            using var context = new UniversityDatabase();
            return await context.Subjects.Select(x => x.GetViewModel).ToListAsync();
        }
        public async Task<List<SubjectViewModel>> GetFilteredList(SubjectSearchModel model)
        {
            using var context = new UniversityDatabase();

            var query = context.Subjects.AsQueryable();

            if (model.Id.HasValue)
            {
                query = query.Where(x => x.Id == model.Id.Value);
            }
            if (!string.IsNullOrEmpty(model.Title))
            {
                var nameLower = model.Title.ToLower();
                query = query.Where(x => x.Title.ToLower().Contains(nameLower));
            }

            return await query.Select(x => x.GetViewModel).ToListAsync();
        }

        public async Task<SubjectViewModel?> GetElement(SubjectSearchModel model)
        {
            using var context = new UniversityDatabase();

            if (model.Id.HasValue)
            {
                var sub = await context.Subjects.FirstOrDefaultAsync(x => x.Id == model.Id.Value);
                return sub?.GetViewModel;
            }

            if (!string.IsNullOrEmpty(model.Title))
            {
                var sub = await context.Subjects.FirstOrDefaultAsync(x => x.Title.Equals(model.Title));
                return sub?.GetViewModel;
            }

            return null;
        }
        public async Task<SubjectViewModel?> Insert(SubjectBindingModel model)
        {
            var newSubject = Subject.Create(model);
            if (newSubject == null)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            await context.Subjects.AddAsync(newSubject);
            await context.SaveChangesAsync();
            return newSubject.GetViewModel;
        }
        public async Task<SubjectViewModel?> Update(SubjectBindingModel model)
        {
            using var context = new UniversityDatabase();
            var Subject = await context.Subjects.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (Subject == null)
            {
                return null;
            }
            Subject.Update(model);
            await context.SaveChangesAsync();
            return Subject.GetViewModel;
        }
        public async Task<SubjectViewModel?> Delete(SubjectBindingModel model)
        {
            using var context = new UniversityDatabase();
            var Subject = await context.Subjects.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (Subject != null)
            {
                context.Subjects.Remove(Subject);
                await context.SaveChangesAsync();
                return Subject.GetViewModel;
            }
            return null;
        }
    }
}
