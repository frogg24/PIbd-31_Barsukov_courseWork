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
    public class LessonStorage: ILessonStorage
    {
        public async Task<List<LessonViewModel>> GetFullList()
        {
            using var context = new UniversityDatabase();
            return await context.Lessons.Select(x => x.GetViewModel).ToListAsync();
        }
        public async Task<List<LessonViewModel>> GetFilteredList(LessonSearchModel model)
        {
            using var context = new UniversityDatabase();
            var query = context.Lessons.AsQueryable();

            if (model.RoomId.HasValue)
            {
                query = query.Where(x => x.RoomId == model.RoomId.Value);
            }

            if (model.Day.HasValue)
            {
                query = query.Where(x => x.Day == model.Day.Value);
            }

            if (model.Time.HasValue)
            {
                query = query.Where(x => x.Time == model.Time.Value);
            }

            if (model.SubjectId.HasValue)
            {
                query = query.Where(x => x.SubjectId == model.SubjectId.Value);
            }
            return await query.Select(x => x.GetViewModel).ToListAsync();
        }
        public async Task<LessonViewModel?> GetElement(LessonSearchModel model)
        {
            using var context = new UniversityDatabase();

            if (model.Id.HasValue)
            {
                return context.Lessons
                    .FirstOrDefault(x => x.Id == model.Id.Value)?
                    .GetViewModel;
            }

            var query = context.Lessons.AsQueryable();
            if (model.RoomId.HasValue)
            {
                query = query.Where(x => x.RoomId == model.RoomId.Value);
            }
            if (model.Day.HasValue)
            {
                query = query.Where(x => x.Day == model.Day.Value);
            }
            if (model.Time.HasValue)
            {
                query = query.Where(x => x.Time == model.Time.Value);
            }
            if (model.SubjectId.HasValue)
            {
                query = query.Where(x => x.SubjectId == model.SubjectId.Value);
            }

            var les = await query.FirstOrDefaultAsync();
            return les?.GetViewModel;
        }
        public async Task<LessonViewModel?> Insert(LessonBindingModel model)
        {
            var newLesson = Lesson.Create(model);
            if (newLesson == null)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            await context.Lessons.AddAsync(newLesson);
            await context.SaveChangesAsync();
            return newLesson.GetViewModel;
        }
        public async Task<LessonViewModel?> Update(LessonBindingModel model)
        {
            using var context = new UniversityDatabase();
            var Lesson = await context.Lessons.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (Lesson == null)
            {
                return null;
            }
            Lesson.Update(model);
            await context.SaveChangesAsync();
            return Lesson.GetViewModel;
        }
        public async Task<LessonViewModel?> Delete(LessonBindingModel model)
        {
            using var context = new UniversityDatabase();
            var Lesson = await context.Lessons.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (Lesson != null)
            {
                context.Lessons.Remove(Lesson);
                await context.SaveChangesAsync();
                return Lesson.GetViewModel;
            }
            return null;
        }
    }
}
