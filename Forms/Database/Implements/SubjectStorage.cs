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
    public class SubjectStorage : ISubjectStorage
    {
        private readonly ILogger<SubjectStorage> _logger;

        public SubjectStorage(ILogger<SubjectStorage> logger)
        {
            _logger = logger;
        }

        public async Task<List<SubjectViewModel>> GetFullList()
        {
            using var context = new UniversityDatabase();
            _logger.LogInformation("Получен полный список предметов.");
            return await context.Subjects.Select(x => x.GetViewModel).ToListAsync();
        }

        public async Task<List<SubjectViewModel>> GetFilteredList(SubjectSearchModel model)
        {
            using var context = new UniversityDatabase();

            var query = context.Subjects.AsQueryable();

            if (model.Id.HasValue)
            {
                query = query.Where(x => x.Id == model.Id.Value);
            }
            if (!string.IsNullOrEmpty(model.Title))
            {
                var nameLower = model.Title.ToLower();
                query = query.Where(x => x.Title.ToLower().Contains(nameLower));
            }

            var result = await query.Select(x => x.GetViewModel).ToListAsync();
            _logger.LogInformation("Получен отфильтрованный список предметов.");
            return result;
        }

        public async Task<SubjectViewModel?> GetElement(SubjectSearchModel model)
        {
            using var context = new UniversityDatabase();

            if (model.Id.HasValue)
            {
                var sub = await context.Subjects.FirstOrDefaultAsync(x => x.Id == model.Id.Value);
                if (sub == null)
                {
                    _logger.LogWarning($"Предмет с ID {model.Id.Value} не найден.");
                }
                else
                {
                    _logger.LogInformation($"Найден предмет с ID {model.Id.Value}.");
                }
                return sub?.GetViewModel;
            }

            if (!string.IsNullOrEmpty(model.Title))
            {
                var sub = await context.Subjects.FirstOrDefaultAsync(x => x.Title.Equals(model.Title));
                if (sub == null)
                {
                    _logger.LogWarning($"Предмет с названием '{model.Title}' не найден.");
                }
                else
                {
                    _logger.LogInformation($"Найден предмет с названием '{model.Title}'.");
                }
                return sub?.GetViewModel;
            }

            _logger.LogWarning("Не удалось найти предмет по предоставленным параметрам.");
            return null;
        }

        public async Task<SubjectViewModel?> Insert(SubjectBindingModel model)
        {
            var newSubject = Subject.Create(model);
            if (newSubject == null)
            {
                _logger.LogError("Не удалось создать новый предмет. Модель данных некорректна.");
                return null;
            }
            using var context = new UniversityDatabase();
            await context.Subjects.AddAsync(newSubject);
            await context.SaveChangesAsync();
            _logger.LogInformation("Новый предмет успешно создан.");
            return newSubject.GetViewModel;
        }

        public async Task<SubjectViewModel?> Update(SubjectBindingModel model)
        {
            using var context = new UniversityDatabase();
            var subject = await context.Subjects.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (subject == null)
            {
                _logger.LogWarning($"Предмет с ID {model.Id} не найден для обновления.");
                return null;
            }
            subject.Update(model);
            await context.SaveChangesAsync();
            _logger.LogInformation($"Предмет с ID {model.Id} успешно обновлен.");
            return subject.GetViewModel;
        }

        public async Task<SubjectViewModel?> Delete(SubjectBindingModel model)
        {
            using var context = new UniversityDatabase();
            var subject = await context.Subjects.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (subject == null)
            {
                _logger.LogWarning($"Предмет с ID {model.Id} не найден для удаления.");
                return null;
            }
            context.Subjects.Remove(subject);
            await context.SaveChangesAsync();
            _logger.LogInformation($"Предмет с ID {model.Id} успешно удален.");
            return subject.GetViewModel;
        }
    }
}