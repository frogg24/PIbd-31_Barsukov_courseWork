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
    public class DepartmentStorage: IDepartmentStorage
    {
        public async Task<List<DepartmentViewModel>> GetFullList()
        {
            using var context = new UniversityDatabase();
            return await context.Departments.Select(x => x.GetViewModel).ToListAsync();
        }
        public async Task<List<DepartmentViewModel>> GetFilteredList(DepartmentSearchModel model)
        {
            using var context = new UniversityDatabase();

            var query = context.Departments.AsQueryable();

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
        public async Task<DepartmentViewModel?> GetElement(DepartmentSearchModel model)
        {
            if (string.IsNullOrEmpty(model.Name) && !model.Id.HasValue)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            var department = await context.Departments.FirstOrDefaultAsync(x => (!string.IsNullOrEmpty(model.Name)
            && x.Name == model.Name) || (model.Id.HasValue && x.Id == model.Id));

            return department?.GetViewModel;
        }
        public async Task<DepartmentViewModel?> Insert(DepartmentBindingModel model)
        {
            var newDep = Department.Create(model);
            if (newDep == null)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            await context.Departments.AddAsync(newDep);
            await context.SaveChangesAsync();
            return newDep.GetViewModel;
        }
        public async Task<DepartmentViewModel?> Update(DepartmentBindingModel model)
        {
            using var context = new UniversityDatabase();
            var department = await context.Departments.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (department == null)
            {
                return null;
            }
            department.Update(model);
            await context.SaveChangesAsync();
            return department.GetViewModel;
        }
        public async Task<DepartmentViewModel?> Delete(DepartmentBindingModel model)
        {
            using var context = new UniversityDatabase();
            var department = await context.Departments.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (department != null)
            {
                context.Departments.Remove(department);
                await context.SaveChangesAsync();
                return department.GetViewModel;
            }
            return null;
        }
    }
}
