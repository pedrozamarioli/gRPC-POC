using Grpc.Core;
using Grpc.Core.Interceptors;
using GrpcClient.Services;
using Microsoft.AspNetCore.Mvc;
using static Grpc.Core.Interceptors.Interceptor;

namespace GrpcClient.Controllers.V1
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class MathsController(MathsClientService mathsClientService) : ControllerBase
    {
        [HttpGet("sum/{number1}/{number2}")]
        public async Task<ActionResult<int>> Sum(int number1, int number2)
        {
            try
            {
                var response = await mathsClientService.Sum2Numbers(number1, number2);
                return Ok(response.Result);
            }
            catch (Exception ex)
            {
                return Problem($"The Sum call failed with the error: {ex.Message}");
            }
        }

        [HttpGet("multiply/{number1}/{number2}")]
        public async Task<ActionResult<int>> Multiply(int number1, int number2)
        {
            try
            {
                var response = await mathsClientService.Multiply2Numbers(number1, number2);
                return Ok(response.Result);
            }
            catch (Exception ex)
            {
                return Problem($"The Multiply call failed with the error: {ex.Message}");
            }
        }
    }
}
