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
    public class GroupStorage: IGroupStorage
    {
        public List<GroupViewModel> GetFullList()
        {
            using var context = new UniversityDatabase();
            return context.Groups.Select(x => x.GetViewModel).ToList();
        }
        public List<GroupViewModel> GetFilteredList(GroupSearchModel model)
        {
            if (string.IsNullOrEmpty(model.Name) && !model.DepartmentId.HasValue)
            {
                return new();
            }
            using var context = new UniversityDatabase();
            if (model.DepartmentId.HasValue)
            {
                return context.Groups.Where(x => x.DepartmentId == model.DepartmentId).Select(x => x.GetViewModel).ToList();
            }
            else if (!string.IsNullOrEmpty(model.Name))
            {
                return context.Groups.Where(x => x.Name.Contains(model.Name)).Select(x => x.GetViewModel).ToList();
            }
            return new();
        }
        public GroupViewModel? GetElement(GroupSearchModel model)
        {
            using var context = new UniversityDatabase();
            if (model.Id.HasValue)
            {
                return context.Groups.FirstOrDefault(x => (x.Id == model.Id))?.GetViewModel;
            }
            if (!string.IsNullOrEmpty(model.Name))
            {
                return context.Groups.FirstOrDefault(x => (x.Name == model.Name))?.GetViewModel;
            }
            return null;
        }
        public GroupViewModel? Insert(GroupBindingModel model)
        {
            var newGroup = Group.Create(model);
            if (newGroup == null)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            context.Groups.Add(newGroup);
            context.SaveChanges();
            return newGroup.GetViewModel;
        }
        public GroupViewModel? Update(GroupBindingModel model)
        {
            using var context = new UniversityDatabase();
            var group = context.Groups.FirstOrDefault(x => x.Id == model.Id);
            if (group == null)
            {
                return null;
            }
            group.Update(model);
            context.SaveChanges();
            return group.GetViewModel;
        }
        public GroupViewModel? Delete(GroupBindingModel model)
        {
            using var context = new UniversityDatabase();
            var group = context.Groups.FirstOrDefault(x => x.Id == model.Id);
            if (group != null)
            {
                context.Groups.Remove(group);
                context.SaveChanges();
                return group.GetViewModel;
            }
            return null;
        }
    }
}
