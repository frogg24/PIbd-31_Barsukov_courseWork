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
    public class GroupStorage : IGroupStorage
    {
        private readonly ILogger<GroupStorage> _logger;

        public GroupStorage(ILogger<GroupStorage> logger)
        {
            _logger = logger;
        }

        public async Task<List<GroupViewModel>> GetFullList()
        {
            _logger.LogInformation("Запрос на получение полного списка групп");
            using var context = new UniversityDatabase();
            var result = await context.Groups.Include(d => d.Department).Select(x => x.GetViewModel).ToListAsync();
            _logger.LogInformation($"Получено {result.Count} групп");
            return result;
        }

        public async Task<List<GroupViewModel>> GetFilteredList(GroupSearchModel model)
        {
            _logger.LogInformation($"Фильтрация групп. Параметры: Id={model.Id}, DepartmentId={model.DepartmentId}, Name={model.Name}");
            using var context = new UniversityDatabase();
            var query = context.Groups.Include(d => d.Department).AsQueryable();

            if (model.Id.HasValue)
            {
                query = query.Where(x => x.Id == model.Id.Value);
            }
            if (model.DepartmentId.HasValue)
            {
                query = query.Where(x => x.DepartmentId == model.DepartmentId.Value);
            }
            if (!string.IsNullOrWhiteSpace(model.Name))
            {
                query = query.Where(x => x.Name.Contains(model.Name));
            }

            var result = await query.Select(x => x.GetViewModel).ToListAsync();
            _logger.LogInformation($"Найдено {result.Count} групп по фильтру");
            return result;
        }

        public async Task<GroupViewModel?> GetElement(GroupSearchModel model)
        {
            if (!model.Id.HasValue && string.IsNullOrEmpty(model.Name))
            {
                _logger.LogWarning("Попытка получить группу без указания Id или Name");
                return null;
            }

            _logger.LogInformation($"Поиск группы. Параметры: Id={model.Id}, Name={model.Name}");
            using var context = new UniversityDatabase();

            Group? group = null;
            if (model.Id.HasValue)
            {
                group = await context.Groups.Include(d => d.Department)
                    .FirstOrDefaultAsync(x => x.Id == model.Id);
            }
            else if (!string.IsNullOrEmpty(model.Name))
            {
                group = await context.Groups.Include(d => d.Department)
                    .FirstOrDefaultAsync(x => x.Name == model.Name);
            }

            if (group == null)
            {
                _logger.LogWarning("Группа не найдена");
            }
            else
            {
                _logger.LogInformation($"Группа найдена: Id={group.Id}, Name={group.Name}");
            }

            return group?.GetViewModel;
        }

        public async Task<GroupViewModel?> Insert(GroupBindingModel model)
        {
            _logger.LogInformation($"Создание новой группы. Name: {model.Name}, DepartmentId: {model.DepartmentId}");
            using var context = new UniversityDatabase();
            var newGroup = Group.Create(context, model);

            if (newGroup == null)
            {
                _logger.LogError("Ошибка при создании группы");
                return null;
            }

            await context.Groups.AddAsync(newGroup);
            await context.SaveChangesAsync();
            _logger.LogInformation($"Группа создана успешно. Id: {newGroup.Id}, Name: {newGroup.Name}");
            return newGroup.GetViewModel;
        }

        public async Task<GroupViewModel?> Update(GroupBindingModel model)
        {
            _logger.LogInformation($"Обновление группы. Id: {model.Id}");
            using var context = new UniversityDatabase();
            var group = await context.Groups.Include(d => d.Department)
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (group == null)
            {
                _logger.LogWarning($"Группа с Id {model.Id} не найдена");
                return null;
            }

            group.Update(context, model);
            await context.SaveChangesAsync();
            _logger.LogInformation($"Группа обновлена. Id: {group.Id}, новое название: {group.Name}");
            return group.GetViewModel;
        }

        public async Task<GroupViewModel?> Delete(GroupBindingModel model)
        {
            _logger.LogInformation($"Удаление группы. Id: {model.Id}");
            using var context = new UniversityDatabase();
            var group = await context.Groups.Include(d => d.Department)
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (group != null)
            {
                context.Groups.Remove(group);
                await context.SaveChangesAsync();
                _logger.LogInformation($"Группа удалена. Id: {group.Id}, название: {group.Name}");
                return group.GetViewModel;
            }

            _logger.LogWarning($"Группа с Id {model.Id} не найдена");
            return null;
        }
    }
}