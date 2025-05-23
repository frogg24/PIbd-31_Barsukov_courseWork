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
    public class DepartmentStorage: IDepartmentStorage
    {
        public List<DepartmentViewModel> GetFullList()
        {
            using var context = new UniversityDatabase();
            return context.Departments.Select(x => x.GetViewModel).ToList();
        }
        public List<DepartmentViewModel> GetFilteredList(DepartmentSearchModel model)
        {
            if (string.IsNullOrEmpty(model.Name))
            {
                return new();
            }
            using var context = new UniversityDatabase();
            return context.Departments.Where(x => x.Name.Contains(model.Name)).Select(x => x.GetViewModel).ToList();
        }
        public DepartmentViewModel? GetElement(DepartmentSearchModel model)
        {
            if (string.IsNullOrEmpty(model.Name) && !model.Id.HasValue)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            return context.Departments.FirstOrDefault(x => (!string.IsNullOrEmpty(model.Name)
            && x.Name == model.Name) || (model.Id.HasValue && x.Id == model.Id))?.GetViewModel;
        }
        public DepartmentViewModel? Insert(DepartmentBindingModel model)
        {
            var newDep = Department.Create(model);
            if (newDep == null)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            context.Departments.Add(newDep);
            context.SaveChanges();
            return newDep.GetViewModel;
        }
        public DepartmentViewModel? Update(DepartmentBindingModel model)
        {
            using var context = new UniversityDatabase();
            var department = context.Departments.FirstOrDefault(x => x.Id == model.Id);
            if (department == null)
            {
                return null;
            }
            department.Update(model);
            context.SaveChanges();
            return department.GetViewModel;
        }
        public DepartmentViewModel? Delete(DepartmentBindingModel model)
        {
            using var context = new UniversityDatabase();
            var department = context.Departments.FirstOrDefault(x => x.Id == model.Id);
            if (department != null)
            {
                context.Departments.Remove(department);
                context.SaveChanges();
                return department.GetViewModel;
            }
            return null;
        }
    }
}
