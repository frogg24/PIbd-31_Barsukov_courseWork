using BusinessLogic;
using Contracts.BindingModels;
using Contracts.BusinesLogicContracts;
using Contracts.SearchModels;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GroupController : Controller
    {
        private readonly IGroupLogic _groupLogic;
        public GroupController(IGroupLogic groupLogic)
        {
            _groupLogic = groupLogic;
        }

        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] GroupSearchModel? model)
        {
            try
            {
                var result = await _groupLogic.ReadList(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateGroup(GroupBindingModel model)
        {
            try
            {
                var result = await _groupLogic.Create(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut]
        public async Task<IActionResult> UpdateGroup(GroupBindingModel model)
        {
            try
            {
                var result = await _groupLogic.Update(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteGroup(int id)
        {
            try
            {
                var result = await _groupLogic.Delete(new GroupBindingModel { Id = id });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteDepartmentGroups(int id)
        {
            try
            {
                var rooms = await _groupLogic.ReadList(new GroupSearchModel { DepartmentId = id });
                foreach (var room in rooms)
                {
                    await _groupLogic.Delete(new GroupBindingModel { Id = room.Id });
                }
                return Ok(rooms);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
