using BusinessLogic;
using Contracts.BindingModels;
using Contracts.BusinesLogicContracts;
using Contracts.SearchModels;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BuildingController : Controller
    {
        private readonly IBuildingLogic _buildingLogic;
        public BuildingController(IBuildingLogic buildingLogic)
        {
            _buildingLogic = buildingLogic;
        }

        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] BuildingSearchModel? model)
        {
            try
            {
                var result = await _buildingLogic.ReadList(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateBuilding(BuildingBindingModel model)
        {
            try
            {
                var result = await _buildingLogic.Create(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut]
        public async Task<IActionResult> UpdateBuilding(BuildingBindingModel model)
        {
            try
            {
                var result = await _buildingLogic.Update(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteBuilding(int id)
        {
            try
            {
                var result = await _buildingLogic.Delete(new BuildingBindingModel { Id = id });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
