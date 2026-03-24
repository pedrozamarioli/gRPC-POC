using GrpcPoc;

namespace GrpcClient.Services
{
    public class MathsClientService
    {
        private readonly MathsService.MathsServiceClient? _grpcClient;

        public MathsClientService(GrpcChannelProvider channelProvider)
        {
            if (channelProvider.Channel != null)
            {
                _grpcClient = new MathsService.MathsServiceClient(channelProvider.Channel);
            }
        }

        public async Task<Response> Sum2Numbers(int number1, int number2)
        {
            if (_grpcClient == null)
            {
                throw new InvalidOperationException("gRPC client is not configured");
            }

            var request = new Request
            {
                Number1 = number1,
                Number2 = number2
            };

            var response = await _grpcClient.Sum2NumbersAsync(request);
            return response;
        }

        public async Task<Response> Multiply2Numbers(int number1, int number2)
        {
            if (_grpcClient == null)
            {
                throw new InvalidOperationException("gRPC client is not configured");
            }

            var request = new Request
            {
                Number1 = number1,
                Number2 = number2
            };

            var response = await _grpcClient.Multiply2NumbersAsync(request);
            return response;
        }
    }
}
