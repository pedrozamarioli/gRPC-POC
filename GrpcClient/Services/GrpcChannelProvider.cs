using Grpc.Net.Client;
using GrpcClient.Config;

namespace GrpcClient.Services
{
    public class GrpcChannelProvider
    {
        private readonly GrpcChannel? _channel;

        public GrpcChannelProvider(AppSettings appSettings)
        {
            if (!string.IsNullOrWhiteSpace(appSettings.GrpcServerUrl))
            {
                var socketsHandler = new SocketsHttpHandler
                {
                    EnableMultipleHttp2Connections = true
                };

                var channelOptions = new GrpcChannelOptions
                {
                    HttpHandler = socketsHandler
                };

                _channel = GrpcChannel.ForAddress(appSettings.GrpcServerUrl, channelOptions);
            }
        }

        public GrpcChannel? Channel => _channel;
    }
}
