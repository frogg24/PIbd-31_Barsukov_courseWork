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
    public class GroupStorage: IGroupStorage
    {
        public async Task<List<GroupViewModel>> GetFullList()
        {
            using var context = new UniversityDatabase();
            return await context.Groups.Select(x => x.GetViewModel).ToListAsync();
        }
        public async Task<List<GroupViewModel>> GetFilteredList(GroupSearchModel model)
        {
            if (string.IsNullOrEmpty(model.Name) && !model.DepartmentId.HasValue)
            {
                return new();
            }
            using var context = new UniversityDatabase();
            if (model.DepartmentId.HasValue)
            {
                return await context.Groups.Where(x => x.DepartmentId == model.DepartmentId).Select(x => x.GetViewModel).ToListAsync();
            }
            else if (!string.IsNullOrEmpty(model.Name))
            {
                return await context.Groups.Where(x => x.Name.Contains(model.Name)).Select(x => x.GetViewModel).ToListAsync();
            }
            return new();
        }
        public async Task<GroupViewModel?> GetElement(GroupSearchModel model)
        {
            using var context = new UniversityDatabase();
            if (model.Id.HasValue)
            {
                var group = await context.Groups.FirstOrDefaultAsync(x => (x.Id == model.Id));
                return group?.GetViewModel;
            }
            if (!string.IsNullOrEmpty(model.Name))
            {
                var group = await context.Groups.FirstOrDefaultAsync(x => (x.Name == model.Name));
                return group?.GetViewModel;
            }
            return null;
        }
        public async Task<GroupViewModel?> Insert(GroupBindingModel model)
        {
            var newGroup = Group.Create(model);
            if (newGroup == null)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            await context.Groups.AddAsync(newGroup);
            await context.SaveChangesAsync();
            return newGroup.GetViewModel;
        }
        public async Task<GroupViewModel?> Update(GroupBindingModel model)
        {
            using var context = new UniversityDatabase();
            var group = await context.Groups.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (group == null)
            {
                return null;
            }
            group.Update(model);
            await context.SaveChangesAsync();
            return group.GetViewModel;
        }
        public async Task<GroupViewModel?> Delete(GroupBindingModel model)
        {
            using var context = new UniversityDatabase();
            var group = await context.Groups.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (group != null)
            {
                context.Groups.Remove(group);
                await context.SaveChangesAsync();
                return group.GetViewModel;
            }
            return null;
        }
    }
}
