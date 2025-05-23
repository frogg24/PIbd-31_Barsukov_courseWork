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
    public class RoomTechnicStorage: IRoomTechnicStorage
    {
        public List<RoomTechnicViewModel> GetFullList()
        {
            using var context = new UniversityDatabase();
            return context.RoomTechnics.Select(x => x.GetViewModel).ToList();
        }
        public List<RoomTechnicViewModel> GetFilteredList(RoomTechnicSearchModel model)
        {
            using var context = new UniversityDatabase();

            var query = context.RoomTechnics.AsQueryable();
            if (model.Id.HasValue)
            {
                query = query.Where(x => x.Id == model.Id.Value);
            }
            else
            {
                // Фильтрация по связке TechnicId + RoomId (если оба заданы)
                if (model.TechnicId.HasValue && model.RoomId.HasValue)
                {
                    query = query.Where(x =>
                        x.TechnicId == model.TechnicId.Value &&
                        x.RoomId == model.RoomId.Value);
                }
                // Фильтрация только по TechnicId
                else if (model.TechnicId.HasValue)
                {
                    query = query.Where(x => x.TechnicId == model.TechnicId.Value);
                }
                // Фильтрация только по RoomId
                else if (model.RoomId.HasValue)
                {
                    query = query.Where(x => x.RoomId == model.RoomId.Value);
                }
            }

            return query.Select(x => x.GetViewModel).ToList();
        }

        public RoomTechnicViewModel? GetElement(RoomTechnicSearchModel model)
        {
            using var context = new UniversityDatabase();

            if (model.Id.HasValue)
            {
                return context.RoomTechnics
                    .FirstOrDefault(x => x.Id == model.Id.Value)?
                    .GetViewModel;
            }

            
            if (model.TechnicId.HasValue && model.RoomId.HasValue)
            {
                return context.RoomTechnics
                    .FirstOrDefault(x =>
                        x.TechnicId == model.TechnicId.Value &&
                        x.RoomId == model.RoomId.Value)?
                    .GetViewModel;
            }

            if (model.TechnicId.HasValue)
            {
                return context.RoomTechnics
                    .FirstOrDefault(x => x.TechnicId == model.TechnicId.Value)?
                    .GetViewModel;
            }

            if (model.RoomId.HasValue)
            {
                return context.RoomTechnics
                    .FirstOrDefault(x => x.RoomId == model.RoomId.Value)?
                    .GetViewModel;
            }

            return null;
        }
        public RoomTechnicViewModel? Insert(RoomTechnicBindingModel model)
        {
            var newRoomTechnic = RoomTechnic.Create(model);
            if (newRoomTechnic == null)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            context.RoomTechnics.Add(newRoomTechnic);
            context.SaveChanges();
            return newRoomTechnic.GetViewModel;
        }
        public RoomTechnicViewModel? Update(RoomTechnicBindingModel model)
        {
            using var context = new UniversityDatabase();
            var RoomTechnic = context.RoomTechnics.FirstOrDefault(x => x.Id == model.Id);
            if (RoomTechnic == null)
            {
                return null;
            }
            RoomTechnic.Update(model);
            context.SaveChanges();
            return RoomTechnic.GetViewModel;
        }
        public RoomTechnicViewModel? Delete(RoomTechnicBindingModel model)
        {
            using var context = new UniversityDatabase();
            var RoomTechnic = context.RoomTechnics.FirstOrDefault(x => x.Id == model.Id);
            if (RoomTechnic != null)
            {
                context.RoomTechnics.Remove(RoomTechnic);
                context.SaveChanges();
                return RoomTechnic.GetViewModel;
            }
            return null;
        }
    }
}
