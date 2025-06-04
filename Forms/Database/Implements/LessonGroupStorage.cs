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
    public class LessonGroupStorage: ILessonGroupStorage
    {
        public async Task<List<LessonGroupViewModel>> GetFullList()
        {
            using var context = new UniversityDatabase();
            return await context.LessonGroups.Include(d => d.Lesson).Include(t => t.Group).Select(x => x.GetViewModel).ToListAsync();
        }
        public async Task<List<LessonGroupViewModel>> GetFilteredList(LessonGroupSearchModel model)
        {
            using var context = new UniversityDatabase();

            var query = context.LessonGroups.Include(d => d.Lesson).Include(t => t.Group).AsQueryable();
            if (model.Id.HasValue)
            {
                query = query.Where(x => x.Id == model.Id.Value);
            }
            else
            {
                if (model.LessonId.HasValue)
                {
                    query = query.Where(x => x.LessonId == model.LessonId.Value);
                }
                if (model.GroupId.HasValue)
                {
                    query = query.Where(x => x.GroupId == model.GroupId.Value);
                }
            }

            return await query.Select(x => x.GetViewModel).ToListAsync();
        }
        public async Task<LessonGroupViewModel?> GetElement(LessonGroupSearchModel model)
        {
            using var context = new UniversityDatabase();

            // Поиск по Id (высший приоритет)
            if (model.Id.HasValue)
            {
                var lesgr = await context.LessonGroups.Include(d => d.Lesson).Include(t => t.Group).FirstOrDefaultAsync(x => x.Id == model.Id.Value);
                return lesgr?.GetViewModel;
            }

            // Поиск по связке LessonId + GroupId (если оба указаны)
            if (model.LessonId.HasValue && model.GroupId.HasValue)
            {
                var lesgr = await context.LessonGroups.Include(d => d.Lesson).Include(t => t.Group).FirstOrDefaultAsync(x =>
                        x.LessonId == model.LessonId.Value &&
                        x.GroupId == model.GroupId.Value);
                return lesgr?.GetViewModel;
            }

            // Поиск только по LessonId
            if (model.LessonId.HasValue)
            {
                var lesgr = await context.LessonGroups.Include(d => d.Lesson).Include(t => t.Group).FirstOrDefaultAsync(x => x.LessonId == model.LessonId.Value);
                return lesgr?.GetViewModel;
            }

            // Поиск только по GroupId
            if (model.GroupId.HasValue)
            {
                var lesgr = await context.LessonGroups.Include(d => d.Lesson).Include(t => t.Group).FirstOrDefaultAsync(x => x.GroupId == model.GroupId.Value);
                return lesgr?.GetViewModel;
            }

            return null;
        }
        public async Task<LessonGroupViewModel?> Insert(LessonGroupBindingModel model)
        {
            using var context = new UniversityDatabase();

            var newLesGroup = LessonGroup.Create(context, model);
            if (newLesGroup == null)
            {
                return null;
            }
            
            await context.LessonGroups.AddAsync(newLesGroup);
            await context.SaveChangesAsync();
            return newLesGroup.GetViewModel;
        }
        public async Task<LessonGroupViewModel?> Update(LessonGroupBindingModel model)
        {
            using var context = new UniversityDatabase();
            var lesgroup = await context.LessonGroups.Include(d => d.Lesson).Include(t => t.Group).FirstOrDefaultAsync(x => x.Id == model.Id);
            if (lesgroup == null)
            {
                return null;
            }
            lesgroup.Update(context, model);
            await context.SaveChangesAsync();
            return lesgroup.GetViewModel;
        }
        public async Task<LessonGroupViewModel?> Delete(LessonGroupBindingModel model)
        {
            using var context = new UniversityDatabase();
            var lesgroup = await context.LessonGroups.Include(d => d.Lesson).Include(t => t.Group).FirstOrDefaultAsync(x => x.Id == model.Id);
            if (lesgroup != null)
            {
                context.LessonGroups.Remove(lesgroup);
                await context.SaveChangesAsync();
                return lesgroup.GetViewModel;
            }
            return null;
        }
    }
}
