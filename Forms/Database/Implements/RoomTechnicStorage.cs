using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using Database.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database.Implements
{
    public class RoomTechnicStorage: IRoomTechnicStorage
    {
        public async Task<List<RoomTechnicViewModel>> GetFullList()
        {
            using var context = new UniversityDatabase();
            return await context.RoomTechnics.Select(x => x.GetViewModel).ToListAsync();
        }
        public async Task<List<RoomTechnicViewModel>> GetFilteredList(RoomTechnicSearchModel model)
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

            return await query.Select(x => x.GetViewModel).ToListAsync();
        }

        public async Task<RoomTechnicViewModel?> GetElement(RoomTechnicSearchModel model)
        {
            using var context = new UniversityDatabase();

            if (model.Id.HasValue)
            {
                var roomtec = await context.RoomTechnics.FirstOrDefaultAsync(x => x.Id == model.Id.Value);
                return roomtec?.GetViewModel;
            }

            
            if (model.TechnicId.HasValue && model.RoomId.HasValue)
            {
                var roomtec = await context.RoomTechnics.FirstOrDefaultAsync(x => x.TechnicId == model.TechnicId.Value &&  x.RoomId == model.RoomId.Value);
                return roomtec?.GetViewModel;
            }

            if (model.TechnicId.HasValue)
            {
                var roomtec = await context.RoomTechnics.FirstOrDefaultAsync(x => x.TechnicId == model.TechnicId.Value);
                return roomtec?.GetViewModel;
            }

            if (model.RoomId.HasValue)
            {
                var roomtec = await context.RoomTechnics.FirstOrDefaultAsync(x => x.RoomId == model.RoomId.Value);
                return roomtec?.GetViewModel;
            }

            return null;
        }
        public async Task<RoomTechnicViewModel?> Insert(RoomTechnicBindingModel model)
        {
            var newRoomTechnic = RoomTechnic.Create(model);
            if (newRoomTechnic == null)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            await context.RoomTechnics.AddAsync(newRoomTechnic);
            await context.SaveChangesAsync();
            return newRoomTechnic.GetViewModel;
        }
        public async Task<RoomTechnicViewModel?> Update(RoomTechnicBindingModel model)
        {
            using var context = new UniversityDatabase();
            var RoomTechnic = await context.RoomTechnics.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (RoomTechnic == null)
            {
                return null;
            }
            RoomTechnic.Update(model);
            await context.SaveChangesAsync();
            return RoomTechnic.GetViewModel;
        }
        public async Task<RoomTechnicViewModel?> Delete(RoomTechnicBindingModel model)
        {
            using var context = new UniversityDatabase();
            var RoomTechnic = await context.RoomTechnics.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (RoomTechnic != null)
            {
                context.RoomTechnics.Remove(RoomTechnic);
                await context.SaveChangesAsync();
                return RoomTechnic.GetViewModel;
            }
            return null;
        }
    }
}
