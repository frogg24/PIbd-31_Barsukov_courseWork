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
    public class LessonGroupStorage: ILessonGroupStorage
    {
        public List<LessonGroupViewModel> GetFullList()
        {
            using var context = new UniversityDatabase();
            return context.LessonGroups.Select(x => x.GetViewModel).ToList();
        }
        public List<LessonGroupViewModel> GetFilteredList(LessonGroupSearchModel model)
        {
            using var context = new UniversityDatabase();

            var query = context.LessonGroups.AsQueryable();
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

            return query.Select(x => x.GetViewModel).ToList();
        }
        public LessonGroupViewModel? GetElement(LessonGroupSearchModel model)
        {
            using var context = new UniversityDatabase();

            // Поиск по Id (высший приоритет)
            if (model.Id.HasValue)
            {
                return context.LessonGroups
                    .FirstOrDefault(x => x.Id == model.Id.Value)?
                    .GetViewModel;
            }

            // Поиск по связке LessonId + GroupId (если оба указаны)
            if (model.LessonId.HasValue && model.GroupId.HasValue)
            {
                return context.LessonGroups
                    .FirstOrDefault(x =>
                        x.LessonId == model.LessonId.Value &&
                        x.GroupId == model.GroupId.Value)?
                    .GetViewModel;
            }

            // Поиск только по LessonId
            if (model.LessonId.HasValue)
            {
                return context.LessonGroups
                    .FirstOrDefault(x => x.LessonId == model.LessonId.Value)?
                    .GetViewModel;
            }

            // Поиск только по GroupId
            if (model.GroupId.HasValue)
            {
                return context.LessonGroups
                    .FirstOrDefault(x => x.GroupId == model.GroupId.Value)?
                    .GetViewModel;
            }

            return null;
        }
        public LessonGroupViewModel? Insert(LessonGroupBindingModel model)
        {
            var newLesGroup = LessonGroup.Create(model);
            if (newLesGroup == null)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            context.LessonGroups.Add(newLesGroup);
            context.SaveChanges();
            return newLesGroup.GetViewModel;
        }
        public LessonGroupViewModel? Update(LessonGroupBindingModel model)
        {
            using var context = new UniversityDatabase();
            var lesgroup = context.LessonGroups.FirstOrDefault(x => x.Id == model.Id);
            if (lesgroup == null)
            {
                return null;
            }
            lesgroup.Update(model);
            context.SaveChanges();
            return lesgroup.GetViewModel;
        }
        public LessonGroupViewModel? Delete(LessonGroupBindingModel model)
        {
            using var context = new UniversityDatabase();
            var lesgroup = context.LessonGroups.FirstOrDefault(x => x.Id == model.Id);
            if (lesgroup != null)
            {
                context.LessonGroups.Remove(lesgroup);
                context.SaveChanges();
                return lesgroup.GetViewModel;
            }
            return null;
        }
    }
}
