using Google.Protobuf.WellKnownTypes;
using GrpcClient.Models;
using GrpcPoc;

namespace GrpcClient.Services
{
    public class EntityClientService
    {
        private readonly EntityService.EntityServiceClient? _grpcClient;

        public EntityClientService(GrpcChannelProvider channelProvider)
        {
            if (channelProvider.Channel != null)
            {
                _grpcClient = new EntityService.EntityServiceClient(channelProvider.Channel);
            }
        }

        public async Task<EntityUpdatedEventResponse> PostToSignalR(EntityUpdatedEvent entityUpdatedEvent)
        {
            if (entityUpdatedEvent == null || _grpcClient == null) {
                throw new ArgumentNullException(nameof(entityUpdatedEvent));
            }

            var request = new EntityUpdatedEventRequest {
                Action = entityUpdatedEvent.Action,
                EntityType = entityUpdatedEvent.EntityType,
                EntityId = entityUpdatedEvent.EntityId,
                EventTime = Timestamp.FromDateTime(entityUpdatedEvent.EventTime.ToUniversalTime()),
                PersonId = entityUpdatedEvent.PersonId,
                Json = string.Empty
            };

            return await _grpcClient.PostToSignalRAsync(request);
        }

        public async Task<EntityUpdatedEventResponse> PostToAnalytics(EntityUpdatedEvent entityUpdatedEvent)
        {
            if (entityUpdatedEvent == null || _grpcClient == null) {
                throw new ArgumentNullException(nameof(entityUpdatedEvent));
            }

            var request = new EntityUpdatedEventRequest {
                Action = entityUpdatedEvent.Action,
                EntityType = entityUpdatedEvent.EntityType,
                EntityId = entityUpdatedEvent.EntityId,
                EventTime = Timestamp.FromDateTime(entityUpdatedEvent.EventTime.ToUniversalTime()),
                PersonId = entityUpdatedEvent.PersonId,
                Json = string.Empty
            };

            return await _grpcClient.PostToAnalyticsAsync(request);
        }
    }
}
