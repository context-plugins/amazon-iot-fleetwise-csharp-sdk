using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonIotFleetwise.Core;
using AmazonIotFleetwise.Core.Exceptions;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Core.Request;
using AmazonIotFleetwise.Core.Response;
using AmazonIotFleetwise.Errors;
using AmazonIotFleetwise.Requests.Operations;

namespace AmazonIotFleetwise.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Encryption Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEncryptionConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the encryption configuration for resources and data in Amazon Web Services IoT FleetWise.
    /// </remarks>
    public Task GetEncryptionConfiguration(GetEncryptionConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/#GetEncryptionConfiguration"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            GetEncryptionConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Encryption Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutEncryptionConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates or updates the encryption configuration. Amazon Web Services IoT FleetWise can encrypt your data and resources using an Amazon Web Services managed key. Or, you can use a KMS key that you own and manage. For more information, see Data encryption in the Amazon Web Services IoT FleetWise Developer Guide.
    /// </remarks>
    public Task PutEncryptionConfiguration(PutEncryptionConfigurationOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/#PutEncryptionConfiguration"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            PutEncryptionConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
