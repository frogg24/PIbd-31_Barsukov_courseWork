using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database.Implements
{
    public class RoomStorage : IRoomStorage
    {
        private readonly ILogger<RoomStorage> _logger;

        public RoomStorage(ILogger<RoomStorage> logger)
        {
            _logger = logger;
        }

        public async Task<List<RoomViewModel>> GetFullList()
        {
            _logger.LogInformation("Запрос всех аудиторий");
            using var context = new UniversityDatabase();
            return await context.Rooms.Include(b => b.Building).Select(x => x.GetViewModel).ToListAsync();
        }

        public async Task<List<RoomViewModel>> GetFilteredList(RoomSearchModel model)
        {
            _logger.LogInformation("Фильтрация аудиторий");
            using var context = new UniversityDatabase();

            var query = context.Rooms.Include(b => b.Building).AsQueryable();

            if (model.Id.HasValue)
            {
                query = query.Where(x => x.Id == model.Id.Value);
            }
            if (model.Number.HasValue)
            {
                query = query.Where(x => x.Number.ToString().Contains(model.Number.Value.ToString()));
            }
            if (model.Available.HasValue)
            {
                query = query.Where(x => x.Available == model.Available.Value);
            }
            if (model.BuildingId.HasValue)
            {
                query = query.Where(x => x.BuildingId == model.BuildingId.Value);
            }

            return await query.Select(x => x.GetViewModel).ToListAsync();
        }

        public async Task<RoomViewModel?> GetElement(RoomSearchModel model)
        {
            _logger.LogInformation("Поиск аудитории");
            using var context = new UniversityDatabase();

            if (model.Id.HasValue)
            {
                var r = await context.Rooms.Include(b => b.Building).FirstOrDefaultAsync(x => x.Id == model.Id.Value);
                return r?.GetViewModel;
            }

            var query = context.Rooms.Include(b => b.Building).AsQueryable();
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
            var room = await query.FirstOrDefaultAsync();
            return room?.GetViewModel;
        }

        public async Task<RoomViewModel?> Insert(RoomBindingModel model)
        {
            _logger.LogInformation("Добавление аудитории");
            using var context = new UniversityDatabase();
            var newRoom = Room.Create(context, model);
            if (newRoom == null)
            {
                _logger.LogError("Ошибка создания аудитории");
                return null;
            }

            await context.Rooms.AddAsync(newRoom);
            await context.SaveChangesAsync();
            return newRoom.GetViewModel;
        }

        public async Task<RoomViewModel?> Update(RoomBindingModel model)
        {
            _logger.LogInformation($"Обновление аудитории {model.Id}");
            using var context = new UniversityDatabase();
            var Room = await context.Rooms.Include(b => b.Building).FirstOrDefaultAsync(x => x.Id == model.Id);
            if (Room == null)
            {
                _logger.LogWarning("Аудитория не найдена");
                return null;
            }
            Room.Update(context, model);
            await context.SaveChangesAsync();
            return Room.GetViewModel;
        }

        public async Task<RoomViewModel?> Delete(RoomBindingModel model)
        {
            _logger.LogInformation($"Удаление аудитории {model.Id}");
            using var context = new UniversityDatabase();
            var Room = await context.Rooms.Include(b => b.Building).FirstOrDefaultAsync(x => x.Id == model.Id);
            if (Room != null)
            {
                context.Rooms.Remove(Room);
                await context.SaveChangesAsync();
                return Room.GetViewModel;
            }
            _logger.LogWarning("Аудитория не найдена");
            return null;
        }
    }
}