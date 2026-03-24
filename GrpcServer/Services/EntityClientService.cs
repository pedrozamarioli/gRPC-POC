using Grpc.Core;
using GrpcPoc;
using GrpcServer.Hubs;
using GrpcServer.Models;
using Microsoft.AspNetCore.SignalR;

namespace GrpcServer.Services;

public class EntityClientService : EntityService.EntityServiceBase
{
    private readonly IHubContext<StandardHub> _hubContext;
    private readonly ILogger<EntityClientService> _logger;

    public EntityClientService(IHubContext<StandardHub> hubContext, ILogger<EntityClientService> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public override async Task<EntityUpdatedEventResponse> PostToSignalR(
        EntityUpdatedEventRequest request,
        ServerCallContext context)
    {
        try
        {
            _logger.LogInformation(
                "Received gRPC event: {EntityType} {EntityId} - {Action}",
                request.EntityType,
                request.EntityId,
                request.Action);

            var eventBody = new EntityUpdatedEvent
            {
                Action = request.Action,
                EntityType = request.EntityType,
                EntityId = request.EntityId,
                EventTime = request.EventTime.ToDateTime(),
                PersonId = request.PersonId,
                Json = request.Json
            };

            // Broadcast to all connected SignalR clients
            await _hubContext.Clients.All.SendAsync("Message", eventBody);

            _logger.LogInformation("Successfully broadcasted event to SignalR clients");

            return new EntityUpdatedEventResponse
            {
                Message = "Message sent to SignalR",
                Success = true
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message to SignalR: {Request}", request);

            return new EntityUpdatedEventResponse
            {
                Message = $"Error: {ex.Message}",
                Success = false
            };
        }
    }

    public override async Task<EntityUpdatedEventResponse> PostToAnalytics(
        EntityUpdatedEventRequest request,
        ServerCallContext context)
    {
        try
        {
            _logger.LogInformation("Analytics event processed successfully");

            return new EntityUpdatedEventResponse
            {
                Message = "Analytics event processed",
                Success = true
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing analytics event: {Request}", request);
            return new EntityUpdatedEventResponse
            {
                Message = $"Error: {ex.Message}",
                Success = false
            };
        }
    }
}
