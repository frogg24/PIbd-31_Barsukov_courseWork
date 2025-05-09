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
        List<TechnicViewModel>? ReadList(TechnicSearchModel? model);
        TechnicViewModel? ReadElement(TechnicSearchModel model);
        bool Create(TechnicBindingModel model);
        bool Update(TechnicBindingModel model);
        bool Delete(TechnicBindingModel model);
    }
}
