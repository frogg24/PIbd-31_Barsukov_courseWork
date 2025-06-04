using Contracts.BusinesLogicContracts;
using Contracts.Other;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ReportController : Controller
    {
        private readonly IReportLogic _reportLogic;
        public ReportController(IReportLogic reportLogic)
        {
            _reportLogic = reportLogic;
        }

        [HttpPost]
        public async Task<IActionResult> CreateDocAV([FromBody] RoomReport model)
        {
            try
            {
                var bytes = await _reportLogic.CreateDoc(model);

                return File(bytes, "application/pdf", $"Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoomCard([FromBody] RoomCard model)
        {
            try
            {
                var bytes = await _reportLogic.CreateRoomCard(model);

                return File(bytes, "application/pdf", $"Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> CreateAnal()
        {
            try
            {
                var bytes = await _reportLogic.CreateAnalisis();

                return File(bytes, "application/pdf", $"Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}