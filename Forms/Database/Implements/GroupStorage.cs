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
            return await context.Groups.Include(d => d.Department).Select(x => x.GetViewModel).ToListAsync();
        }
        public async Task<List<GroupViewModel>> GetFilteredList(GroupSearchModel model)
        {
            using var context = new UniversityDatabase();
            var query = context.Groups.Include(d => d.Department).AsQueryable();

            if (model.Id.HasValue)
            {
                query = query.Where(x => x.Id == model.Id.Value);
            }
            if (model.DepartmentId.HasValue)
            {
                query = query.Where(x => x.DepartmentId == model.DepartmentId.Value);
            }
            if (!string.IsNullOrWhiteSpace(model.Name))
            {
                query = query.Where(x => x.Name.Contains(model.Name));
            }
            return await query.Select(x => x.GetViewModel).ToListAsync();

        }
        public async Task<GroupViewModel?> GetElement(GroupSearchModel model)
        {
            using var context = new UniversityDatabase();
            if (model.Id.HasValue)
            {
                var group = await context.Groups.Include(d => d.Department).FirstOrDefaultAsync(x => (x.Id == model.Id));
                return group?.GetViewModel;
            }
            if (!string.IsNullOrEmpty(model.Name))
            {
                var group = await context.Groups.Include(d => d.Department).FirstOrDefaultAsync(x => (x.Name == model.Name));
                return group?.GetViewModel;
            }
            return null;
        }
        public async Task<GroupViewModel?> Insert(GroupBindingModel model)
        {
            using var context = new UniversityDatabase();
            var newGroup = Group.Create(context, model);
            if (newGroup == null)
            {
                return null;
            }
            
            await context.Groups.AddAsync(newGroup);
            await context.SaveChangesAsync();
            return newGroup.GetViewModel;
        }
        public async Task<GroupViewModel?> Update(GroupBindingModel model)
        {
            using var context = new UniversityDatabase();
            var group = await context.Groups.Include(d => d.Department).FirstOrDefaultAsync(x => x.Id == model.Id);
            if (group == null)
            {
                return null;
            }
            group.Update(context, model);
            await context.SaveChangesAsync();
            return group.GetViewModel;
        }
        public async Task<GroupViewModel?> Delete(GroupBindingModel model)
        {
            using var context = new UniversityDatabase();
            var group = await context.Groups.Include(d => d.Department).FirstOrDefaultAsync(x => x.Id == model.Id);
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
