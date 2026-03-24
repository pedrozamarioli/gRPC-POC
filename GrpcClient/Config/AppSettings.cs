
namespace GrpcClient.Config
{
    /// <summary>
    /// Class containing the application settings object
    /// </summary>
    public class AppSettings
    {
        /// <summary>
        /// The endpoint to use for the gRPC calls after posting an entity.
        /// </summary> 
        public string GrpcServerUrl { get; set; } = "";
        public string AllowedOrigins { get; set; }
    }
}