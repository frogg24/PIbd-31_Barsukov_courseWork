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
    public class LessonStorage : ILessonStorage
    {
        private readonly ILogger<LessonStorage> _logger;

        public LessonStorage(ILogger<LessonStorage> logger)
        {
            _logger = logger;
        }

        public async Task<List<LessonViewModel>> GetFullList()
        {
            _logger.LogInformation("Получение полного списка занятий");
            using var context = new UniversityDatabase();
            var result = await context.Lessons
                .Include(r => r.Room)
                .ThenInclude(b => b.Building)
                .Include(s => s.Subject)
                .Select(x => x.GetViewModel)
                .ToListAsync();
            _logger.LogInformation($"Получено {result.Count} занятий");
            return result;
        }

        public async Task<List<LessonViewModel>> GetFilteredList(LessonSearchModel model)
        {
            _logger.LogInformation("Фильтрация занятий");
            using var context = new UniversityDatabase();
            var query = context.Lessons
                .Include(r => r.Room)
                .ThenInclude(b => b.Building)
                .Include(s => s.Subject)
                .AsQueryable();

            if (model.RoomId.HasValue)
            {
                query = query.Where(x => x.RoomId == model.RoomId.Value);
            }

            if (model.Day.HasValue)
            {
                query = query.Where(x => x.Day == model.Day.Value);
            }

            if (model.Time.HasValue)
            {
                query = query.Where(x => x.Time == model.Time.Value);
            }

            if (model.SubjectId.HasValue)
            {
                query = query.Where(x => x.SubjectId == model.SubjectId.Value);
            }

            var result = await query.Select(x => x.GetViewModel).ToListAsync();
            _logger.LogInformation($"Найдено {result.Count} занятий по фильтру");
            return result;
        }

        public async Task<LessonViewModel?> GetElement(LessonSearchModel model)
        {
            _logger.LogInformation("Поиск занятия");
            using var context = new UniversityDatabase();

            if (model.Id.HasValue)
            {
                var lesson = await context.Lessons
                    .Include(r => r.Room)
                    .ThenInclude(b => b.Building)
                    .Include(s => s.Subject)
                    .FirstOrDefaultAsync(x => x.Id == model.Id.Value);

                if (lesson == null)
                {
                    _logger.LogWarning("Занятие не найдено");
                }
                return lesson?.GetViewModel;
            }

            var query = context.Lessons
                .Include(r => r.Room)
                .ThenInclude(b => b.Building)
                .Include(s => s.Subject)
                .AsQueryable();

            if (model.RoomId.HasValue)
            {
                query = query.Where(x => x.RoomId == model.RoomId.Value);
            }
            if (model.Day.HasValue)
            {
                query = query.Where(x => x.Day == model.Day.Value);
            }
            if (model.Time.HasValue)
            {
                query = query.Where(x => x.Time == model.Time.Value);
            }
            if (model.SubjectId.HasValue)
            {
                query = query.Where(x => x.SubjectId == model.SubjectId.Value);
            }

            var les = await query.FirstOrDefaultAsync();
            if (les == null)
            {
                _logger.LogWarning("Занятие не найдено");
            }
            return les?.GetViewModel;
        }

        public async Task<LessonViewModel?> Insert(LessonBindingModel model)
        {
            _logger.LogInformation("Создание нового занятия");
            using var context = new UniversityDatabase();
            var newLesson = Lesson.Create(context, model);
            if (newLesson == null)
            {
                _logger.LogError("Ошибка при создании занятия");
                return null;
            }

            await context.Lessons.AddAsync(newLesson);
            await context.SaveChangesAsync();
            _logger.LogInformation($"Занятие создано, ID: {newLesson.Id}");
            return await GetElement(new LessonSearchModel() { Id = newLesson.Id });
        }

        public async Task<LessonViewModel?> Update(LessonBindingModel model)
        {
            _logger.LogInformation($"Обновление занятия ID: {model.Id}");
            using var context = new UniversityDatabase();
            var Lesson = await context.Lessons
                .Include(r => r.Room)
                .ThenInclude(b => b.Building)
                .Include(s => s.Subject)
                .FirstOrDefaultAsync(x => x.Id == model.Id);
            if (Lesson == null)
            {
                _logger.LogWarning("Занятие не найдено");
                return null;
            }
            Lesson.Update(context, model);
            await context.SaveChangesAsync();
            _logger.LogInformation("Занятие обновлено");
            return Lesson.GetViewModel;
        }

        public async Task<LessonViewModel?> Delete(LessonBindingModel model)
        {
            _logger.LogInformation($"Удаление занятия ID: {model.Id}");
            using var context = new UniversityDatabase();
            var Lesson = await context.Lessons
                .Include(r => r.Room)
                .ThenInclude(b => b.Building)
                .Include(s => s.Subject)
                .FirstOrDefaultAsync(x => x.Id == model.Id);
            if (Lesson != null)
            {
                context.Lessons.Remove(Lesson);
                await context.SaveChangesAsync();
                _logger.LogInformation("Занятие удалено");
                return Lesson.GetViewModel;
            }
            _logger.LogWarning("Занятие не найдено");
            return null;
        }
    }
}