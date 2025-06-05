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
    public class LessonGroupStorage : ILessonGroupStorage
    {
        private readonly ILogger<LessonGroupStorage> _logger;

        public LessonGroupStorage(ILogger<LessonGroupStorage> logger)
        {
            _logger = logger;
        }

        public async Task<List<LessonGroupViewModel>> GetFullList()
        {
            _logger.LogInformation("Запрос на получение полного списка связей уроков и групп");
            using var context = new UniversityDatabase();
            var result = await context.LessonGroups
                .Include(d => d.Lesson)
                .Include(t => t.Group)
                .Select(x => x.GetViewModel)
                .ToListAsync();
            _logger.LogInformation($"Получено {result.Count} связей уроков и групп");
            return result;
        }

        public async Task<List<LessonGroupViewModel>> GetFilteredList(LessonGroupSearchModel model)
        {
            _logger.LogInformation($"Фильтрация связей уроков и групп. Параметры: Id={model.Id}, LessonId={model.LessonId}, GroupId={model.GroupId}");
            using var context = new UniversityDatabase();

            var query = context.LessonGroups
                .Include(d => d.Lesson)
                .Include(t => t.Group)
                .AsQueryable();

            if (model.Id.HasValue)
            {
                query = query.Where(x => x.Id == model.Id.Value);
                _logger.LogDebug($"Применен фильтр по Id: {model.Id.Value}");
            }
            else
            {
                if (model.LessonId.HasValue)
                {
                    query = query.Where(x => x.LessonId == model.LessonId.Value);
                    _logger.LogDebug($"Применен фильтр по LessonId: {model.LessonId.Value}");
                }
                if (model.GroupId.HasValue)
                {
                    query = query.Where(x => x.GroupId == model.GroupId.Value);
                    _logger.LogDebug($"Применен фильтр по GroupId: {model.GroupId.Value}");
                }
            }

            var result = await query.Select(x => x.GetViewModel).ToListAsync();
            _logger.LogInformation($"Найдено {result.Count} связей по фильтру");
            return result;
        }

        public async Task<LessonGroupViewModel?> GetElement(LessonGroupSearchModel model)
        {
            _logger.LogInformation($"Поиск связи урока и группы. Параметры: Id={model.Id}, LessonId={model.LessonId}, GroupId={model.GroupId}");

            using var context = new UniversityDatabase();

            // Поиск по Id (высший приоритет)
            if (model.Id.HasValue)
            {
                var lesgr = await context.LessonGroups
                    .Include(d => d.Lesson)
                    .Include(t => t.Group)
                    .FirstOrDefaultAsync(x => x.Id == model.Id.Value);

                if (lesgr == null)
                {
                    _logger.LogWarning($"Связь с Id={model.Id.Value} не найдена");
                }
                return lesgr?.GetViewModel;
            }

            // Поиск по связке LessonId + GroupId (если оба указаны)
            if (model.LessonId.HasValue && model.GroupId.HasValue)
            {
                var lesgr = await context.LessonGroups
                    .Include(d => d.Lesson)
                    .Include(t => t.Group)
                    .FirstOrDefaultAsync(x =>
                        x.LessonId == model.LessonId.Value &&
                        x.GroupId == model.GroupId.Value);

                if (lesgr == null)
                {
                    _logger.LogWarning($"Связь урока {model.LessonId.Value} с группой {model.GroupId.Value} не найдена");
                }
                return lesgr?.GetViewModel;
            }

            // Поиск только по LessonId
            if (model.LessonId.HasValue)
            {
                var lesgr = await context.LessonGroups
                    .Include(d => d.Lesson)
                    .Include(t => t.Group)
                    .FirstOrDefaultAsync(x => x.LessonId == model.LessonId.Value);

                if (lesgr == null)
                {
                    _logger.LogWarning($"Связи для урока {model.LessonId.Value} не найдены");
                }
                return lesgr?.GetViewModel;
            }

            // Поиск только по GroupId
            if (model.GroupId.HasValue)
            {
                var lesgr = await context.LessonGroups
                    .Include(d => d.Lesson)
                    .Include(t => t.Group)
                    .FirstOrDefaultAsync(x => x.GroupId == model.GroupId.Value);

                if (lesgr == null)
                {
                    _logger.LogWarning($"Связи для группы {model.GroupId.Value} не найдены");
                }
                return lesgr?.GetViewModel;
            }

            _logger.LogWarning("Не указаны параметры для поиска связи урока и группы");
            return null;
        }

        public async Task<LessonGroupViewModel?> Insert(LessonGroupBindingModel model)
        {
            _logger.LogInformation($"Создание новой связи урока и группы. LessonId: {model.LessonId}, GroupId: {model.GroupId}");
            using var context = new UniversityDatabase();

            var newLesGroup = LessonGroup.Create(context, model);
            if (newLesGroup == null)
            {
                _logger.LogError("Ошибка при создании связи урока и группы");
                return null;
            }

            await context.LessonGroups.AddAsync(newLesGroup);
            await context.SaveChangesAsync();
            _logger.LogInformation($"Связь создана успешно. Id: {newLesGroup.Id}, LessonId: {newLesGroup.LessonId}, GroupId: {newLesGroup.GroupId}");
            return newLesGroup.GetViewModel;
        }

        public async Task<LessonGroupViewModel?> Update(LessonGroupBindingModel model)
        {
            _logger.LogInformation($"Обновление связи урока и группы. Id: {model.Id}");
            using var context = new UniversityDatabase();
            var lesgroup = await context.LessonGroups
                .Include(d => d.Lesson)
                .Include(t => t.Group)
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (lesgroup == null)
            {
                _logger.LogWarning($"Связь с Id={model.Id} не найдена");
                return null;
            }

            lesgroup.Update(context, model);
            await context.SaveChangesAsync();
            _logger.LogInformation($"Связь обновлена. Id: {lesgroup.Id}, LessonId: {lesgroup.LessonId}, GroupId: {lesgroup.GroupId}");
            return lesgroup.GetViewModel;
        }

        public async Task<LessonGroupViewModel?> Delete(LessonGroupBindingModel model)
        {
            _logger.LogInformation($"Удаление связи урока и группы. Id: {model.Id}");
            using var context = new UniversityDatabase();
            var lesgroup = await context.LessonGroups
                .Include(d => d.Lesson)
                .Include(t => t.Group)
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (lesgroup != null)
            {
                context.LessonGroups.Remove(lesgroup);
                await context.SaveChangesAsync();
                _logger.LogInformation($"Связь удалена. Id: {lesgroup.Id}, LessonId: {lesgroup.LessonId}, GroupId: {lesgroup.GroupId}");
                return lesgroup.GetViewModel;
            }

            _logger.LogWarning($"Связь с Id={model.Id} не найдена");
            return null;
        }
    }
}