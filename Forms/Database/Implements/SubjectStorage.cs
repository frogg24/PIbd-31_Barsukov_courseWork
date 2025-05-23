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
    public class SubjectStorage: ISubjectStorage
    {
        public List<SubjectViewModel> GetFullList()
        {
            using var context = new UniversityDatabase();
            return context.Subjects.Select(x => x.GetViewModel).ToList();
        }
        public List<SubjectViewModel> GetFilteredList(SubjectSearchModel model)
        {
            using var context = new UniversityDatabase();

            var query = context.Subjects.AsQueryable();

            if (model.Id.HasValue)
            {
                query = query.Where(x => x.Id == model.Id.Value);
            }
            if (!string.IsNullOrEmpty(model.Title))
            {
                query = query.Where(x => x.Title == model.Title);
            }

            return query.Select(x => x.GetViewModel).ToList();
        }

        public SubjectViewModel? GetElement(SubjectSearchModel model)
        {
            using var context = new UniversityDatabase();

            if (model.Id.HasValue)
            {
                return context.Subjects
                    .FirstOrDefault(x => x.Id == model.Id.Value)?
                    .GetViewModel;
            }

            if (!string.IsNullOrEmpty(model.Title))
            {
                return context.Subjects
                    .FirstOrDefault(x => x.Title.Equals(model.Title, StringComparison.OrdinalIgnoreCase))?
                    .GetViewModel;
            }

            return null;
        }
        public SubjectViewModel? Insert(SubjectBindingModel model)
        {
            var newSubject = Subject.Create(model);
            if (newSubject == null)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            context.Subjects.Add(newSubject);
            context.SaveChanges();
            return newSubject.GetViewModel;
        }
        public SubjectViewModel? Update(SubjectBindingModel model)
        {
            using var context = new UniversityDatabase();
            var Subject = context.Subjects.FirstOrDefault(x => x.Id == model.Id);
            if (Subject == null)
            {
                return null;
            }
            Subject.Update(model);
            context.SaveChanges();
            return Subject.GetViewModel;
        }
        public SubjectViewModel? Delete(SubjectBindingModel model)
        {
            using var context = new UniversityDatabase();
            var Subject = context.Subjects.FirstOrDefault(x => x.Id == model.Id);
            if (Subject != null)
            {
                context.Subjects.Remove(Subject);
                context.SaveChanges();
                return Subject.GetViewModel;
            }
            return null;
        }
    }
}
