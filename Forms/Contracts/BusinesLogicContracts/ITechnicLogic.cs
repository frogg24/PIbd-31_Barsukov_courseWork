using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BusinesLogicContracts
{
    public interface ITechnicLogic
    {
        Task<List<TechnicViewModel>?> ReadList(TechnicSearchModel? model);
        Task<TechnicViewModel?> ReadElement(TechnicSearchModel model);
        Task<bool> Create(TechnicBindingModel model);
        Task<bool> Update(TechnicBindingModel model);
        Task<bool> Delete(TechnicBindingModel model);
    }
}
