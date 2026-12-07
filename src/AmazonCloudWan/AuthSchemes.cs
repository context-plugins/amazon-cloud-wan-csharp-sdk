using AmazonCloudWan.Core;
using AmazonCloudWan.Core.Authentication;
using AmazonCloudWan.Core.Authentication.ApiKey;

namespace AmazonCloudWan;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonCloudWanClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_CLOUD_WAN_SIGV4"));
    }
}
