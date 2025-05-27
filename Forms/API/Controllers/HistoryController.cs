using Contracts.BindingModels;
using Contracts.BusinesLogicContracts;
using Contracts.SearchModels;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]/[action]")]
[ApiController]
public class HistoryController : Controller
{
    private readonly IHistoryLogic _historyLogic;
    public HistoryController(IHistoryLogic historyLogic)
    {
        _historyLogic = historyLogic;
    }

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] HistorySearchModel? model)
    {
        try
        {
            var result = await _historyLogic.ReadList(model);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateHistory(HistoryBindingModel model)
    {
        try
        {
            var result = await _historyLogic.Create(model);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpPut]
    public async Task<IActionResult> UpdateHistory(HistoryBindingModel model)
    {
        try
        {
            var result = await _historyLogic.Update(model);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteHistory(int id)
    {
        try
        {
            var result = await _historyLogic.Delete(new HistoryBindingModel { Id = id });
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}