using BusinessLogic;
using Contracts.BindingModels;
using Contracts.BusinesLogicContracts;
using Contracts.SearchModels;
using Database.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class RoomController : Controller
    {
        private readonly IRoomLogic _roomLogic;
        private readonly IRoomTechnicLogic _roomTechnicLogic;
        public RoomController(IRoomLogic roomLogic, IRoomTechnicLogic roomTechnicLogic)
        {
            _roomLogic = roomLogic;
            _roomTechnicLogic = roomTechnicLogic; 
        }

        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] RoomSearchModel? model)
        {
            try
            {
                var result = await _roomLogic.ReadList(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoom(RoomBindingModel model)
        {
            try
            {
                var result = await _roomLogic.Create(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut]
        public async Task<IActionResult> UpdateRoom(RoomBindingModel model)
        {
            try
            {
                var result = await _roomLogic.Update(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetRoomTechnic([FromQuery] RoomTechnicSearchModel? model)
        {
            try
            {
                var result = await _roomTechnicLogic.ReadList(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddRoomTechnic(RoomTechnicBindingModel model)
        {
            try
            {
                var result = await _roomTechnicLogic.Create(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateRoomTechnics(RoomTechnicBindingModel model)
        {
            try
            {
                var result = await _roomTechnicLogic.Update(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteRoomTechnics(int id)
        {
            try
            {
                var result = await _roomTechnicLogic.Delete(new RoomTechnicBindingModel {Id = id });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            try
            {
                var result = await _roomLogic.Delete(new RoomBindingModel { Id = id });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteBuildingRooms(int id)
        {
            try
            {
                var rooms = await _roomLogic.ReadList(new RoomSearchModel { BuildingId = id });
                foreach (var room in rooms)
                {
                    await _roomLogic.Delete(new RoomBindingModel { Id = room.Id });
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
