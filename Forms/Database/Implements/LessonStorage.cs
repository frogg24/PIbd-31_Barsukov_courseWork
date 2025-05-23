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
    public class LessonStorage: ILessonStorage
    {
        public List<LessonViewModel> GetFullList()
        {
            using var context = new UniversityDatabase();
            return context.Lessons.Select(x => x.GetViewModel).ToList();
        }
        public List<LessonViewModel> GetFilteredList(LessonSearchModel model)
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
            return query.Select(x => x.GetViewModel).ToList();
        }
        public LessonViewModel? GetElement(LessonSearchModel model)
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

            return query.FirstOrDefault()?.GetViewModel;
        }
        public LessonViewModel? Insert(LessonBindingModel model)
        {
            var newLesson = Lesson.Create(model);
            if (newLesson == null)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            context.Lessons.Add(newLesson);
            context.SaveChanges();
            return newLesson.GetViewModel;
        }
        public LessonViewModel? Update(LessonBindingModel model)
        {
            using var context = new UniversityDatabase();
            var Lesson = context.Lessons.FirstOrDefault(x => x.Id == model.Id);
            if (Lesson == null)
            {
                return null;
            }
            Lesson.Update(model);
            context.SaveChanges();
            return Lesson.GetViewModel;
        }
        public LessonViewModel? Delete(LessonBindingModel model)
        {
            using var context = new UniversityDatabase();
            var Lesson = context.Lessons.FirstOrDefault(x => x.Id == model.Id);
            if (Lesson != null)
            {
                context.Lessons.Remove(Lesson);
                context.SaveChanges();
                return Lesson.GetViewModel;
            }
            return null;
        }
    }
}
