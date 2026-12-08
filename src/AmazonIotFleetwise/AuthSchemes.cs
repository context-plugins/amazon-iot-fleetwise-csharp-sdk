using AmazonIotFleetwise.Core;
using AmazonIotFleetwise.Core.Authentication;
using AmazonIotFleetwise.Core.Authentication.ApiKey;

namespace AmazonIotFleetwise;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonIotFleetwiseClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_IOT_FLEETWISE_SIGV4"));
    }
}
