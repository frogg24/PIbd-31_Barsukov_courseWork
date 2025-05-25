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
    public interface IRoomTechnicLogic
    {
        Task<List<RoomTechnicViewModel>?> ReadList(RoomTechnicSearchModel? model);
        Task<RoomTechnicViewModel?> ReadElement(RoomTechnicSearchModel model);
        //bool AddGroupToLesson(int lessonId, int groupId); // Специфический метод
        //bool RemoveGroupFromLesson(int lessonId, int groupId);
        Task<bool> Create(RoomTechnicBindingModel model);
        Task<bool> Update(RoomTechnicBindingModel model);
        Task<bool> Delete(RoomTechnicBindingModel model);
    }
}
