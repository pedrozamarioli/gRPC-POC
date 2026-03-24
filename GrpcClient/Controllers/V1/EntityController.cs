using GrpcClient.Models;
using GrpcClient.Services;
using GrpcPoc;
using Microsoft.AspNetCore.Mvc;

namespace GrpcClient.Controllers.V1
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class EntityController(EntityClientService entityClientService) : ControllerBase
    {
        [HttpPost("signalr")]
        public async Task<ActionResult<EntityUpdatedEventResponse>> PostToSignalR(EntityUpdatedEvent entityUpdatedEvent)
        {
            try {

                var result = await entityClientService.PostToSignalR(entityUpdatedEvent);
                return Ok(result);
                 
            } catch (Exception ex) {                
                return Problem($"The PostToSignalR Entity V1 call failed with the error: {ex.Message}");
            }
        }

        [HttpPost("analytics")]
        public async Task<ActionResult<EntityUpdatedEventResponse>> PostToAnalytics(EntityUpdatedEvent entityUpdatedEvent)
        {
            try
            {

                var result = await entityClientService.PostToAnalytics(entityUpdatedEvent);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Problem($"The PostToAnalytics Entity V1 call failed with the error: {ex.Message}");
            }
        }
    }
}