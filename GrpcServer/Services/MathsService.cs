using Grpc.Core;
using GrpcPoc;

namespace GrpcServer.Services;

public class MathsGrpcService : MathsService.MathsServiceBase
{
    private readonly ILogger<MathsGrpcService> _logger;

    public MathsGrpcService(ILogger<MathsGrpcService> logger)
    {
        _logger = logger;
    }

    public override Task<Response> Sum2Numbers(
        Request request,
        ServerCallContext context)
    {
        _logger.LogInformation(
            "Received Sum2Numbers request: {Number1} + {Number2}",
            request.Number1,
            request.Number2);

        var result = request.Number1 + request.Number2;

        _logger.LogInformation("Sum result: {Result}", result);

        return Task.FromResult(new Response
        {
            Result = result
        });
    }

    public override Task<Response> Multiply2Numbers(
        Request request,
        ServerCallContext context)
    {
        _logger.LogInformation(
            "Received Multiply2Numbers request: {Number1} + {Number2}",
            request.Number1,
            request.Number2);

        var result = request.Number1 * request.Number2;

        _logger.LogInformation("Multiply result: {Result}", result);

        return Task.FromResult(new Response
        {
            Result = result
        });
    }
}
