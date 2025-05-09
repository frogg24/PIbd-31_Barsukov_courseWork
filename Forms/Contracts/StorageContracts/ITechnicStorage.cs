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
        List<TechnicViewModel> GetFullList();
        List<TechnicViewModel> GetFilteredList(TechnicSearchModel model);
        TechnicViewModel? GetElement(TechnicSearchModel model);
        TechnicViewModel? Insert(TechnicBindingModel model);
        TechnicViewModel? Update(TechnicBindingModel model);
        TechnicViewModel? Delete(TechnicBindingModel model);
    }
}
