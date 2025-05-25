using Contracts.BindingModels;
using Contracts.ViewModels;
using Contracts.SearchModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.StorageContracts
{
    public interface ITechnicStorage
    {
        Task<List<TechnicViewModel>> GetFullList();
        Task<List<TechnicViewModel>> GetFilteredList(TechnicSearchModel model);
        Task<TechnicViewModel?> GetElement(TechnicSearchModel model);
        Task<TechnicViewModel?> Insert(TechnicBindingModel model);
        Task<TechnicViewModel?> Update(TechnicBindingModel model);
        Task<TechnicViewModel?> Delete(TechnicBindingModel model);
    }
}
