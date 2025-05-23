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
    public class RoomStorage: IRoomStorage
    {
        public List<RoomViewModel> GetFullList()
        {
            using var context = new UniversityDatabase();
            return context.Rooms.Select(x => x.GetViewModel).ToList();
        }
        public List<RoomViewModel> GetFilteredList(RoomSearchModel model)
        {
            using var context = new UniversityDatabase();

            var query = context.Rooms.AsQueryable();

            if (model.Id.HasValue)
            {
                query = query.Where(x => x.Id == model.Id.Value);
            }
            if (model.Number.HasValue)
            {
                query = query.Where(x => x.Number == model.Number.Value);
            }
            if (model.Available.HasValue)
            {
                query = query.Where(x => x.Available == model.Available.Value);
            }
            if (model.BuildingId.HasValue)
            {
                query = query.Where(x => x.BuildingId == model.BuildingId.Value);
            }

            return query.Select(x => x.GetViewModel).ToList();
        }

        public RoomViewModel? GetElement(RoomSearchModel model)
        {
            using var context = new UniversityDatabase();

            if (model.Id.HasValue)
            {
                return context.Rooms
                    .FirstOrDefault(x => x.Id == model.Id.Value)?
                    .GetViewModel;
            }

            var query = context.Rooms.AsQueryable();
            if (model.Number.HasValue)
            {
                query = query.Where(x => x.Number == model.Number.Value);
            }
            if (model.Available.HasValue)
            {
                query = query.Where(x => x.Available == model.Available.Value);
            }
            if (model.BuildingId.HasValue)
            {
                query = query.Where(x => x.BuildingId == model.BuildingId.Value);
            }

            return query.FirstOrDefault()?.GetViewModel;
        }
        public RoomViewModel? Insert(RoomBindingModel model)
        {
            var newRoom = Room.Create(model);
            if (newRoom == null)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            context.Rooms.Add(newRoom);
            context.SaveChanges();
            return newRoom.GetViewModel;
        }
        public RoomViewModel? Update(RoomBindingModel model)
        {
            using var context = new UniversityDatabase();
            var Room = context.Rooms.FirstOrDefault(x => x.Id == model.Id);
            if (Room == null)
            {
                return null;
            }
            Room.Update(model);
            context.SaveChanges();
            return Room.GetViewModel;
        }
        public RoomViewModel? Delete(RoomBindingModel model)
        {
            using var context = new UniversityDatabase();
            var Room = context.Rooms.FirstOrDefault(x => x.Id == model.Id);
            if (Room != null)
            {
                context.Rooms.Remove(Room);
                context.SaveChanges();
                return Room.GetViewModel;
            }
            return null;
        }
    }
}
