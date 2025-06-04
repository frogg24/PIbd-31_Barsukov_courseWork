using BusinessLogic;
using Contracts.BindingModels;
using Contracts.BusinesLogicContracts;
using Contracts.SearchModels;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class LessonController : Controller
    {
        private readonly ILessonLogic _lessonLogic;
        private readonly ILessonGroupLogic _lessonGroupLogic;
        public LessonController(ILessonLogic lessonLogic, ILessonGroupLogic lessonGroupLogic)
        {
            _lessonLogic = lessonLogic;
            _lessonGroupLogic=lessonGroupLogic;
        }

        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] LessonSearchModel? model)
        {
            try
            {
                var result = await _lessonLogic.ReadList(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateLesson(LessonBindingModel model)
        {
            try
            {
                var result = await _lessonLogic.Create(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut]
        public async Task<IActionResult> UpdateLesson(LessonBindingModel model)
        {
            try
            {
                var result = await _lessonLogic.Update(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteLesson(int id)
        {
            try
            {
                var result = await _lessonLogic.Delete(new LessonBindingModel { Id = id });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetListLG([FromQuery] LessonGroupSearchModel? model)
        {
            try
            {
                var result = await _lessonGroupLogic.ReadList(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddLessonGroup(LessonGroupBindingModel model)
        {
            try
            {
                var result = await _lessonGroupLogic.Create(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateRoomTechnics(LessonGroupBindingModel model)
        {
            try
            {
                var result = await _lessonGroupLogic.Create(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{lessonId:int}, {groupId:int}")]
        public async Task<IActionResult> DeleteLessonGroups(LessonGroupBindingModel model)
        {
            try
            {
                var result = await _lessonGroupLogic.Create(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
