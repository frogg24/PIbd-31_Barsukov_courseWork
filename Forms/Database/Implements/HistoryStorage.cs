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
    public class HistoryStorage: IHistoryStorage
    {
        public async Task<List<HistoryViewModel>> GetFullList()
        {
            using var context = new UniversityDatabase();
            return await context.Histories.Select(x => x.GetViewModel).ToListAsync();
        }
        public async Task<List<HistoryViewModel>> GetFilteredList(HistorySearchModel model)
        {
            using var context = new UniversityDatabase();
            var query = context.Histories.AsQueryable();

            if (model.RoomId.HasValue)
            {
                query = query.Where(x => x.RoomId == model.RoomId.Value);
            }

            if (model.StartDateFrom.HasValue)
            {
                query = query.Where(x => x.StartDate >= model.StartDateFrom.Value);
            }
            if (model.StartDateTo.HasValue)
            {
                query = query.Where(x => x.StartDate <= model.StartDateTo.Value);
            }   

            if (model.EndDateFrom.HasValue)
            {
                query = query.Where(x => x.EndDate >= model.EndDateFrom.Value || x.EndDate == null);
            }
            if (model.EndDateTo.HasValue)
            {
                query = query.Where(x => x.EndDate <= model.EndDateTo.Value || x.EndDate == null);
            }

            return await query.Select(x => x.GetViewModel).ToListAsync();
        }
        public async Task<HistoryViewModel?> GetElement(HistorySearchModel model)
        {
            using var context = new UniversityDatabase();

            if (model.Id.HasValue)
            {
                return await context.Histories
                    .FirstOrDefaultAsync(x => x.Id == model.Id.Value)?
                    .GetViewModel;
            }

            var query = context.Histories.AsQueryable();
            if (model.RoomId.HasValue)
            {
                query = query.Where(x => x.RoomId == model.RoomId.Value);
            }
            if (model.StartDateFrom.HasValue)
            {
                query = query.Where(x => x.StartDate >= model.StartDateFrom.Value);
            }
            if (model.StartDateTo.HasValue)
            {
                query = query.Where(x => x.StartDate <= model.StartDateTo.Value);
            }

            var history = await query.FirstOrDefaultAsync();
            return history?.GetViewModel;
        }
        public async Task<HistoryViewModel?> Insert(HistoryBindingModel model)
        {
            var newHis = History.Create(model);
            if (newHis == null)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            await context.Histories.AddAsync(newHis);
            await context.SaveChangesAsync();
            return newHis.GetViewModel;
        }
        public async Task<HistoryViewModel?> Update(HistoryBindingModel model)
        {
            using var context = new UniversityDatabase();
            var History = await context.Histories.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (History == null)
            {
                return null;
            }
            History.Update(model);
            await context.SaveChangesAsync();
            return History.GetViewModel;
        }
        public async Task<HistoryViewModel?> Delete(HistoryBindingModel model)
        {
            using var context = new UniversityDatabase();
            var History = await context.Histories.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (History != null)
            {
                context.Histories.Remove(History);
                await context.SaveChangesAsync();
                return History.GetViewModel;
            }
            return null;
        }
    }
}
