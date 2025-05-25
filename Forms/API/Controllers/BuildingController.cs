using BusinessLogic;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BuildingController : Controller
    {
        private readonly BuildingLogic _buildingLogic;
        public BuildingController(BuildingLogic buildingLogic)
        {
            _buildingLogic = buildingLogic;
        }

        [HttpGet]
        public async Task<IActionResult> GetBuildings()
        {
            var buildings = await _buildingLogic.ReadList(null);
            return Ok(buildings);
        }
    }
}
