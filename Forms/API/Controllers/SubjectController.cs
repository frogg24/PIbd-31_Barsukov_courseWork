using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    using BusinessLogic;
    using Contracts.BindingModels;
    using Contracts.BusinesLogicContracts;
    using Contracts.SearchModels;
    using Microsoft.AspNetCore.Mvc;

    namespace API.Controllers
    {
        [Route("api/[controller]/[action]")]
        [ApiController]
        public class SubjectController : Controller
        {
            private readonly ISubjectLogic _subjectLogic;
            public SubjectController(ISubjectLogic subjectLogic)
            {
                _subjectLogic = subjectLogic;
            }

            [HttpGet]
            public async Task<IActionResult> GetList([FromQuery] SubjectSearchModel? model)
            {
                try
                {
                    var result = await _subjectLogic.ReadList(model);
                    return Ok(result);
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }

            [HttpPost]
            public async Task<IActionResult> CreateSubject(SubjectBindingModel model)
            {
                try
                {
                    var result = await _subjectLogic.Create(model);
                    return Ok(result);
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }
            [HttpPut]
            public async Task<IActionResult> UpdateSubject(SubjectBindingModel model)
            {
                try
                {
                    var result = await _subjectLogic.Update(model);
                    return Ok(result);
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }
            [HttpDelete("{id:int}")]
            public async Task<IActionResult> DeleteSubject(int id)
            {
                try
                {
                    var result = await _subjectLogic.Delete(new SubjectBindingModel { Id = id });
                    return Ok(result);
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }
        }
    }

}
