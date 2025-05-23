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
        List<RoomTechnicViewModel>? ReadList(RoomTechnicSearchModel? model);
        RoomTechnicViewModel? ReadElement(RoomTechnicSearchModel model);
        //bool AddGroupToLesson(int lessonId, int groupId); // Специфический метод
        //bool RemoveGroupFromLesson(int lessonId, int groupId);
        bool Create(RoomTechnicBindingModel model);
        bool Update(RoomTechnicBindingModel model);
        bool Delete(RoomTechnicBindingModel model);
    }
}
