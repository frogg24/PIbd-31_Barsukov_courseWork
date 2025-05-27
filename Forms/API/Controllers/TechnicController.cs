using Contracts.BindingModels;
using Contracts.BusinesLogicContracts;
using Contracts.SearchModels;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class TechnicController : Controller
    {
        private readonly ITechnicLogic _technicLogic;
        public TechnicController(ITechnicLogic technicLogic)
        {
            _technicLogic = technicLogic;
        }

        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] TechnicSearchModel? model)
        {
            try
            {
                var result = await _technicLogic.ReadList(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateTechnic(TechnicBindingModel model)
        {
            try
            {
                var result = await _technicLogic.Create(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut]
        public async Task<IActionResult> UpdateTechnic(TechnicBindingModel model)
        {
            try
            {
                var result = await _technicLogic.Update(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTechnic(int id)
        {
            try
            {
                var result = await _technicLogic.Delete(new TechnicBindingModel { Id = id });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
