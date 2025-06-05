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
    public class TechnicStorage : ITechnicStorage
    {
        private readonly ILogger<TechnicStorage> _logger;

        public TechnicStorage(ILogger<TechnicStorage> logger)
        {
            _logger = logger;
        }

        public async Task<List<TechnicViewModel>> GetFullList()
        {
            using var context = new UniversityDatabase();
            _logger.LogInformation("Получен полный список техники.");
            return await context.Technics.Select(x => x.GetViewModel).ToListAsync();
        }

        public async Task<List<TechnicViewModel>> GetFilteredList(TechnicSearchModel model)
        {
            using var context = new UniversityDatabase();

            var query = context.Technics.AsQueryable();

            if (model.Id.HasValue)
            {
                query = query.Where(x => x.Id == model.Id.Value);
            }
            if (!string.IsNullOrEmpty(model.Name))
            {
                var nameLower = model.Name.ToLower();
                query = query.Where(x => x.Name.ToLower().Contains(nameLower));
            }

            var result = await query.Select(x => x.GetViewModel).ToListAsync();
            _logger.LogInformation("Получен отфильтрованный список техники.");
            return result;
        }

        public async Task<TechnicViewModel?> GetElement(TechnicSearchModel model)
        {
            using var context = new UniversityDatabase();

            if (model.Id.HasValue)
            {
                var tec = await context.Technics.FirstOrDefaultAsync(x => x.Id == model.Id.Value);
                if (tec == null)
                {
                    _logger.LogWarning($"Техника с ID {model.Id.Value} не найдена.");
                }
                else
                {
                    _logger.LogInformation($"Найдена техника с ID {model.Id.Value}.");
                }
                return tec?.GetViewModel;
            }

            if (!string.IsNullOrEmpty(model.Name))
            {
                var tec = await context.Technics.FirstOrDefaultAsync(x => x.Name.Equals(model.Name));
                if (tec == null)
                {
                    _logger.LogWarning($"Техника с названием '{model.Name}' не найдена.");
                }
                else
                {
                    _logger.LogInformation($"Найдена техника с названием '{model.Name}'.");
                }
                return tec?.GetViewModel;
            }

            _logger.LogWarning("Не удалось найти технику по предоставленным параметрам.");
            return null;
        }

        public async Task<TechnicViewModel?> Insert(TechnicBindingModel model)
        {
            var newTechnic = Technic.Create(model);
            if (newTechnic == null)
            {
                _logger.LogError("Не удалось создать новую технику. Модель данных некорректна.");
                return null;
            }
            using var context = new UniversityDatabase();
            await context.Technics.AddAsync(newTechnic);
            await context.SaveChangesAsync();
            _logger.LogInformation("Новая техника успешно создана.");
            return newTechnic.GetViewModel;
        }

        public async Task<TechnicViewModel?> Update(TechnicBindingModel model)
        {
            using var context = new UniversityDatabase();
            var technic = await context.Technics.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (technic == null)
            {
                _logger.LogWarning($"Техника с ID {model.Id} не найдена для обновления.");
                return null;
            }
            technic.Update(model);
            await context.SaveChangesAsync();
            _logger.LogInformation($"Техника с ID {model.Id} успешно обновлена.");
            return technic.GetViewModel;
        }

        public async Task<TechnicViewModel?> Delete(TechnicBindingModel model)
        {
            using var context = new UniversityDatabase();
            var technic = await context.Technics.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (technic == null)
            {
                _logger.LogWarning($"Техника с ID {model.Id} не найдена для удаления.");
                return null;
            }
            context.Technics.Remove(technic);
            await context.SaveChangesAsync();
            _logger.LogInformation($"Техника с ID {model.Id} успешно удалена.");
            return technic.GetViewModel;
        }
    }
}