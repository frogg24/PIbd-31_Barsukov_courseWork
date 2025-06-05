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
    public class RoomTechnicStorage : IRoomTechnicStorage
    {
        private readonly ILogger<RoomTechnicStorage> _logger;

        public RoomTechnicStorage(ILogger<RoomTechnicStorage> logger)
        {
            _logger = logger;
        }

        public async Task<List<RoomTechnicViewModel>> GetFullList()
        {
            using var context = new UniversityDatabase();
            _logger.LogInformation("Получен полный список оборудования в комнатах.");
            return await context.RoomTechnics.Include(d => d.Room).Include(t => t.Technic).Select(x => x.GetViewModel).ToListAsync();
        }

        public async Task<List<RoomTechnicViewModel>> GetFilteredList(RoomTechnicSearchModel model)
        {
            using var context = new UniversityDatabase();

            var query = context.RoomTechnics.Include(rt => rt.Room).Include(rt => rt.Technic).AsQueryable();

            if (model.Id.HasValue)
            {
                query = query.Where(x => x.Id == model.Id.Value);
            }

            if (model.TechnicId.HasValue)
            {
                query = query.Where(x => x.TechnicId == model.TechnicId.Value);
            }

            if (model.RoomId.HasValue)
            {
                query = query.Where(x => x.RoomId == model.RoomId.Value);
            }

            var result = await query.Select(rt => rt.GetViewModel).ToListAsync();
            _logger.LogInformation("Получен отфильтрованный список оборудования в комнатах.");
            return result;
        }

        public async Task<RoomTechnicViewModel?> GetElement(RoomTechnicSearchModel model)
        {
            using var context = new UniversityDatabase();

            if (model.Id.HasValue)
            {
                var roomtec = await context.RoomTechnics.Include(d => d.Room).Include(t => t.Technic).FirstOrDefaultAsync(x => x.Id == model.Id.Value);
                if (roomtec == null)
                {
                    _logger.LogWarning($"Оборудование в комнате с ID {model.Id.Value} не найдено.");
                }
                else
                {
                    _logger.LogInformation($"Найдено оборудование в комнате с ID {model.Id.Value}.");
                }
                return roomtec?.GetViewModel;
            }

            if (model.TechnicId.HasValue && model.RoomId.HasValue)
            {
                var roomtec = await context.RoomTechnics.Include(d => d.Room).Include(t => t.Technic).FirstOrDefaultAsync(x => x.TechnicId == model.TechnicId.Value && x.RoomId == model.RoomId.Value);
                if (roomtec == null)
                {
                    _logger.LogWarning($"Оборудование с TechnicId {model.TechnicId.Value} и RoomId {model.RoomId.Value} не найдено.");
                }
                else
                {
                    _logger.LogInformation($"Найдено оборудование с TechnicId {model.TechnicId.Value} и RoomId {model.RoomId.Value}.");
                }
                return roomtec?.GetViewModel;
            }

            if (model.TechnicId.HasValue)
            {
                var roomtec = await context.RoomTechnics.Include(d => d.Room).Include(t => t.Technic).FirstOrDefaultAsync(x => x.TechnicId == model.TechnicId.Value);
                if (roomtec == null)
                {
                    _logger.LogWarning($"Оборудование с TechnicId {model.TechnicId.Value} не найдено.");
                }
                else
                {
                    _logger.LogInformation($"Найдено оборудование с TechnicId {model.TechnicId.Value}.");
                }
                return roomtec?.GetViewModel;
            }

            if (model.RoomId.HasValue)
            {
                var roomtec = await context.RoomTechnics.Include(d => d.Room).Include(t => t.Technic).FirstOrDefaultAsync(x => x.RoomId == model.RoomId.Value);
                if (roomtec == null)
                {
                    _logger.LogWarning($"Оборудование с RoomId {model.RoomId.Value} не найдено.");
                }
                else
                {
                    _logger.LogInformation($"Найдено оборудование с RoomId {model.RoomId.Value}.");
                }
                return roomtec?.GetViewModel;
            }

            _logger.LogWarning("Не удалось найти оборудование в комнатах по предоставленным параметрам.");
            return null;
        }

        public async Task<RoomTechnicViewModel?> Insert(RoomTechnicBindingModel model)
        {
            using var context = new UniversityDatabase();
            var newRoomTechnic = RoomTechnic.Create(context, model);
            if (newRoomTechnic == null)
            {
                _logger.LogError("Не удалось создать новое оборудование в комнате. Модель данных некорректна.");
                return null;
            }
            await context.RoomTechnics.AddAsync(newRoomTechnic);
            await context.SaveChangesAsync();
            _logger.LogInformation("Новое оборудование в комнате успешно создано.");
            return newRoomTechnic.GetViewModel;
        }

        public async Task<RoomTechnicViewModel?> Update(RoomTechnicBindingModel model)
        {
            using var context = new UniversityDatabase();
            var RoomTechnic = await context.RoomTechnics.Include(d => d.Room).Include(t => t.Technic).FirstOrDefaultAsync(x => x.Id == model.Id);
            if (RoomTechnic == null)
            {
                _logger.LogWarning($"Оборудование в комнате с ID {model.Id} не найдено для обновления.");
                return null;
            }
            RoomTechnic.Update(context, model);
            await context.SaveChangesAsync();
            _logger.LogInformation($"Оборудование в комнате с ID {model.Id} успешно обновлено.");
            return RoomTechnic.GetViewModel;
        }

        public async Task<RoomTechnicViewModel?> Delete(RoomTechnicBindingModel model)
        {
            using var context = new UniversityDatabase();
            var RoomTechnic = await context.RoomTechnics.Include(d => d.Room).Include(t => t.Technic).FirstOrDefaultAsync(x => x.Id == model.Id);
            if (RoomTechnic == null)
            {
                _logger.LogWarning($"Оборудование в комнате с ID {model.Id} не найдено для удаления.");
                return null;
            }
            context.RoomTechnics.Remove(RoomTechnic);
            await context.SaveChangesAsync();
            _logger.LogInformation($"Оборудование в комнате с ID {model.Id} успешно удалено.");
            return RoomTechnic.GetViewModel;
        }
    }
}