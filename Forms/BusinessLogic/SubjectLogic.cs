using Contracts.BindingModels;
using Contracts.BusinesLogicContracts;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class SubjectLogic: ISubjectLogic
    {
        //private readonly ILogger _logger;
        private readonly ISubjectStorage _subjectStorage;
        public SubjectLogic(/*ILogger<SubjectLogic> logger,*/ ISubjectStorage SubjectStorage)
        {
            //_logger = logger;
            _subjectStorage = SubjectStorage;
        }
        public async Task<List<SubjectViewModel>?> ReadList(SubjectSearchModel? model)
        {
            //_logger.LogInformation("ReadList. SubjectName:{SubjectName}. Id:{Id}", model?.SubjectName, model?.Id);
            var list = model == null ? await _subjectStorage.GetFullList() : await _subjectStorage.GetFilteredList(model);
            if (list == null)
            {
                //_logger.LogWarning("ReadList return null list");
                return null;
            }
            //_logger.LogInformation("ReadList. Count:{Count}", list.Count);
            return list;
        }
        public async Task<SubjectViewModel?> ReadElement(SubjectSearchModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            //_logger.LogInformation("ReadElement. SubjectName:{SubjectName}. Id:{Id}", model.SubjectName, model.Id);
            var element = await _subjectStorage.GetElement(model);
            if (element == null)
            {
                //_logger.LogWarning("ReadElement element not found");
                return null;
            }
            //_logger.LogInformation("ReadElement find. Id:{Id}", element.Id);
            return element;
        }
        public async Task<bool> Create(SubjectBindingModel model)
        {
            CheckModel(model);
            var result = await _subjectStorage.Insert(model);
            if ( result == null)
            {
                //_logger.LogWarning("Insert operation failed");
                return false;
            }
            return true;
        }
        public async Task<bool> Update(SubjectBindingModel model)
        {
            CheckModel(model);
            var result = await _subjectStorage.Update(model);
            if ( result == null)
            {
                //_logger.LogWarning("Update operation failed");
                return false;
            }
            return true;
        }
        public async Task<bool> Delete(SubjectBindingModel model)
        {
            CheckModel(model, false);
            //_logger.LogInformation("Delete. Id:{Id}", model.Id);
            var result = await _subjectStorage.Delete(model);
            if ( result == null)
            {
                //_logger.LogWarning("Delete operation failed");
                return false;
            }
            return true;
        }
        private void CheckModel(SubjectBindingModel model, bool withParams = true)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!withParams)
            {
                return;
            }
            if (string.IsNullOrWhiteSpace(model.Title))
            {
                throw new ArgumentException("Название дисциплины не может быть пустым", nameof(model.Title));
            }

            var existingSubject = _subjectStorage.GetElement(new SubjectSearchModel
            {
                Title = model.Title
            }).Result;

            if (existingSubject != null && existingSubject.Id != model.Id)
            {
                throw new InvalidOperationException(
                    $"Дисциплина с названием '{model.Title}' уже существует"
                );
            }
        }
    }
}
