using System;
using GakushūHub.Infrastructure.ThirdParty;

namespace GakushūHub.Infrastructure.ThirdParty
{
    // Simple placeholder for a third-party client (could wrap HttpClient)
    public class ThirdPartyClient : IThirdPartyClient
    {
        public string Ping()
        {
            // In a real implementation, call the external service here
            return "pong";
        }
    }
}
