using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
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
            using var context = new ComputersShopDatabase();
            return context.Components.Select(x => x.GetViewModel).ToList();
        }
        public List<DepartmentViewModel> GetFilteredList(DepartmentSearchModel model)
        {

        }
        public DepartmentViewModel? GetElement(DepartmentSearchModel model)
        {

        }
        public DepartmentViewModel? Insert(DepartmentBindingModel model)
        {

        }
        public DepartmentViewModel? Update(DepartmentBindingModel model)
        {

        }
        public DepartmentViewModel? Delete(DepartmentBindingModel model)
        {

        }
    }
}
