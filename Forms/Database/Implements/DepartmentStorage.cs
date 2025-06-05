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
    public class DepartmentStorage : IDepartmentStorage
    {
        private readonly ILogger<DepartmentStorage> _logger;

        public DepartmentStorage(ILogger<DepartmentStorage> logger)
        {
            _logger = logger;
        }

        public async Task<List<DepartmentViewModel>> GetFullList()
        {
            _logger.LogInformation("Запрос на получение полного списка кафедр");
            using var context = new UniversityDatabase();
            var result = await context.Departments.Select(x => x.GetViewModel).ToListAsync();
            _logger.LogInformation($"Получено {result.Count} кафедр");
            return result;
        }

        public async Task<List<DepartmentViewModel>> GetFilteredList(DepartmentSearchModel model)
        {
            _logger.LogInformation($"Фильтрация кафедр. Параметры: Id={model.Id}, Name={model.Name}");
            using var context = new UniversityDatabase();

            var query = context.Departments.AsQueryable();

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
            _logger.LogInformation($"Найдено {result.Count} кафедр по фильтру");
            return result;
        }

        public async Task<DepartmentViewModel?> GetElement(DepartmentSearchModel model)
        {
            if (string.IsNullOrEmpty(model.Name) && !model.Id.HasValue)
            {
                _logger.LogWarning("Попытка получить кафедру без указания Id или Name");
                return null;
            }

            _logger.LogInformation($"Поиск кафедры. Параметры: Id={model.Id}, Name={model.Name}");
            using var context = new UniversityDatabase();
            var department = await context.Departments.FirstOrDefaultAsync(x => (!string.IsNullOrEmpty(model.Name)
                && x.Name == model.Name) || (model.Id.HasValue && x.Id == model.Id));

            if (department == null)
            {
                _logger.LogWarning("Кафедра не найдена");
            }
            else
            {
                _logger.LogInformation($"Кафедра найдена: Id={department.Id}");
            }

            return department?.GetViewModel;
        }

        public async Task<DepartmentViewModel?> Insert(DepartmentBindingModel model)
        {
            _logger.LogInformation("Создание новой кафедры");
            var newDep = Department.Create(model);
            if (newDep == null)
            {
                _logger.LogError("Ошибка при создании кафедры");
                return null;
            }

            using var context = new UniversityDatabase();
            await context.Departments.AddAsync(newDep);
            await context.SaveChangesAsync();
            _logger.LogInformation($"Кафедра создана успешно. Id: {newDep.Id}, Name: {newDep.Name}");
            return newDep.GetViewModel;
        }

        public async Task<DepartmentViewModel?> Update(DepartmentBindingModel model)
        {
            _logger.LogInformation($"Обновление кафедры. Id: {model.Id}");
            using var context = new UniversityDatabase();
            var department = await context.Departments.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (department == null)
            {
                _logger.LogWarning($"Кафедра с Id {model.Id} не найдена");
                return null;
            }

            department.Update(model);
            await context.SaveChangesAsync();
            _logger.LogInformation($"Кафедра обновлена. Id: {department.Id}, новое название: {department.Name}");
            return department.GetViewModel;
        }

        public async Task<DepartmentViewModel?> Delete(DepartmentBindingModel model)
        {
            _logger.LogInformation($"Удаление кафедры. Id: {model.Id}");
            using var context = new UniversityDatabase();
            var department = await context.Departments.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (department != null)
            {
                context.Departments.Remove(department);
                await context.SaveChangesAsync();
                _logger.LogInformation($"Кафедра удалена. Id: {department.Id}, название: {department.Name}");
                return department.GetViewModel;
            }

            _logger.LogWarning($"Кафедра с Id {model.Id} не найдена");
            return null;
        }
    }
}