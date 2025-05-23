using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using Database.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database.Implements
{
    public class HistoryStorage: IHistoryStorage
    {
        public List<HistoryViewModel> GetFullList()
        {
            using var context = new UniversityDatabase();
            return context.Histories.Select(x => x.GetViewModel).ToList();
        }
        public List<HistoryViewModel> GetFilteredList(HistorySearchModel model)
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

            return query.Select(x => x.GetViewModel).ToList();
        }
        public HistoryViewModel? GetElement(HistorySearchModel model)
        {
            using var context = new UniversityDatabase();

            if (model.Id.HasValue)
            {
                return context.Histories
                    .FirstOrDefault(x => x.Id == model.Id.Value)?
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

            return query.FirstOrDefault()?.GetViewModel;
        }
        public HistoryViewModel? Insert(HistoryBindingModel model)
        {
            var newHis = History.Create(model);
            if (newHis == null)
            {
                return null;
            }
            using var context = new UniversityDatabase();
            context.Histories.Add(newHis);
            context.SaveChanges();
            return newHis.GetViewModel;
        }
        public HistoryViewModel? Update(HistoryBindingModel model)
        {
            using var context = new UniversityDatabase();
            var History = context.Histories.FirstOrDefault(x => x.Id == model.Id);
            if (History == null)
            {
                return null;
            }
            History.Update(model);
            context.SaveChanges();
            return History.GetViewModel;
        }
        public HistoryViewModel? Delete(HistoryBindingModel model)
        {
            using var context = new UniversityDatabase();
            var History = context.Histories.FirstOrDefault(x => x.Id == model.Id);
            if (History != null)
            {
                context.Histories.Remove(History);
                context.SaveChanges();
                return History.GetViewModel;
            }
            return null;
        }
    }
}
