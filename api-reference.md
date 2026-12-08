# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonIotFleetwiseClient](src/AmazonIotFleetwise/AmazonIotFleetwiseClient.cs)

## AwsIotFleetwise

> Source: [AwsIotFleetwise](src/AmazonIotFleetwise/Api/AwsIotFleetwise.cs)

<details>
<summary><code>Task AssociateVehicleFleet(AssociateVehicleFleetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds, or associates, a vehicle with a fleet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.AssociateVehicleFleet(new AssociateVehicleFleetOperationRequest
    {
        XAmzTarget = XAmzTargetAssociateVehicleFleet.IoTAutobahnControlPlaneAssociateVehicleFleet,
    });
}
catch (ApiException<AssociateVehicleFleetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateVehicleFleetOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/AssociateVehicleFleetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[AssociateVehicleFleetError](src/AmazonIotFleetwise/Errors/AssociateVehicleFleetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchCreateVehicle(BatchCreateVehicleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a group, or batch, of vehicles. You must specify a decoder manifest and a vehicle model (model manifest) for each vehicle. For more information, see Create multiple vehicles (AWS CLI) in the Amazon Web Services IoT FleetWise Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.BatchCreateVehicle(new BatchCreateVehicleOperationRequest
    {
        XAmzTarget = XAmzTarget.IoTAutobahnControlPlaneBatchCreateVehicle,
    });
}
catch (ApiException<BatchCreateVehicleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchCreateVehicleOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/BatchCreateVehicleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[BatchCreateVehicleError](src/AmazonIotFleetwise/Errors/BatchCreateVehicleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchUpdateVehicle(BatchUpdateVehicleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a group, or batch, of vehicles. You must specify a decoder manifest and a vehicle model (model manifest) for each vehicle. For more information, see Update multiple vehicles (AWS CLI) in the Amazon Web Services IoT FleetWise Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.BatchUpdateVehicle(new BatchUpdateVehicleOperationRequest
    {
        XAmzTarget = XAmzTargetBatchUpdateVehicle.IoTAutobahnControlPlaneBatchUpdateVehicle,
    });
}
catch (ApiException<BatchUpdateVehicleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchUpdateVehicleOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/BatchUpdateVehicleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[BatchUpdateVehicleError](src/AmazonIotFleetwise/Errors/BatchUpdateVehicleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateCampaign(CreateCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an orchestration of data collection rules. The Amazon Web Services IoT FleetWise Edge Agent software running in vehicles uses campaigns to decide how to collect and transfer data to the cloud. You create campaigns in the cloud. After you or your team approve campaigns, Amazon Web Services IoT FleetWise automatically deploys them to vehicles. For more information, see Collect and transfer data with campaigns in the Amazon Web Services IoT FleetWise Developer Guide. Access to certain Amazon Web Services IoT FleetWise features is currently gated. For more information, see Amazon Web Services Region and feature availability in the Amazon Web Services IoT FleetWise Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.CreateCampaign(new CreateCampaignOperationRequest
    {
        XAmzTarget = XAmzTargetCreateCampaign.IoTAutobahnControlPlaneCreateCampaign,
    });
}
catch (ApiException<CreateCampaignError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCampaignOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/CreateCampaignOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[CreateCampaignError](src/AmazonIotFleetwise/Errors/CreateCampaignError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateDecoderManifest(CreateDecoderManifestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates the decoder manifest associated with a model manifest. To create a decoder manifest, the following must be true: Every signal decoder has a unique name. Each signal decoder is associated with a network interface. Each network interface has a unique ID. The signal decoders are specified in the model manifest.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.CreateDecoderManifest(new CreateDecoderManifestOperationRequest
    {
        XAmzTarget = XAmzTargetCreateDecoderManifest.IoTAutobahnControlPlaneCreateDecoderManifest,
    });
}
catch (ApiException<CreateDecoderManifestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDecoderManifestOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/CreateDecoderManifestOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[CreateDecoderManifestError](src/AmazonIotFleetwise/Errors/CreateDecoderManifestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateFleet(CreateFleetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a fleet that represents a group of vehicles. You must create both a signal catalog and vehicles before you can create a fleet. For more information, see Fleets in the Amazon Web Services IoT FleetWise Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.CreateFleet(new CreateFleetOperationRequest
    {
        XAmzTarget = XAmzTargetCreateFleet.IoTAutobahnControlPlaneCreateFleet,
    });
}
catch (ApiException<CreateFleetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFleetOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/CreateFleetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[CreateFleetError](src/AmazonIotFleetwise/Errors/CreateFleetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateModelManifest(CreateModelManifestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a vehicle model (model manifest) that specifies signals (attributes, branches, sensors, and actuators). For more information, see Vehicle models in the Amazon Web Services IoT FleetWise Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.CreateModelManifest(new CreateModelManifestOperationRequest
    {
        XAmzTarget = XAmzTargetCreateModelManifest.IoTAutobahnControlPlaneCreateModelManifest,
    });
}
catch (ApiException<CreateModelManifestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateModelManifestOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/CreateModelManifestOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[CreateModelManifestError](src/AmazonIotFleetwise/Errors/CreateModelManifestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateSignalCatalog(CreateSignalCatalogOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a collection of standardized signals that can be reused to create vehicle models.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.CreateSignalCatalog(new CreateSignalCatalogOperationRequest
    {
        XAmzTarget = XAmzTargetCreateSignalCatalog.IoTAutobahnControlPlaneCreateSignalCatalog,
    });
}
catch (ApiException<CreateSignalCatalogError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSignalCatalogOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/CreateSignalCatalogOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[CreateSignalCatalogError](src/AmazonIotFleetwise/Errors/CreateSignalCatalogError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateVehicle(CreateVehicleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a vehicle, which is an instance of a vehicle model (model manifest). Vehicles created from the same vehicle model consist of the same signals inherited from the vehicle model. If you have an existing Amazon Web Services IoT thing, you can use Amazon Web Services IoT FleetWise to create a vehicle and collect data from your thing. For more information, see Create a vehicle (AWS CLI) in the Amazon Web Services IoT FleetWise Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.CreateVehicle(new CreateVehicleOperationRequest
    {
        XAmzTarget = XAmzTargetCreateVehicle.IoTAutobahnControlPlaneCreateVehicle,
    });
}
catch (ApiException<CreateVehicleApiError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateVehicleOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/CreateVehicleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[CreateVehicleApiError](src/AmazonIotFleetwise/Errors/CreateVehicleApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCampaign(DeleteCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a data collection campaign. Deleting a campaign suspends all data collection and removes it from any vehicles.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.DeleteCampaign(new DeleteCampaignOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteCampaign.IoTAutobahnControlPlaneDeleteCampaign,
    });
}
catch (ApiException<DeleteCampaignError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCampaignOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/DeleteCampaignOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[DeleteCampaignError](src/AmazonIotFleetwise/Errors/DeleteCampaignError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDecoderManifest(DeleteDecoderManifestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a decoder manifest. You can't delete a decoder manifest if it has vehicles associated with it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.DeleteDecoderManifest(new DeleteDecoderManifestOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteDecoderManifest.IoTAutobahnControlPlaneDeleteDecoderManifest,
    });
}
catch (ApiException<DeleteDecoderManifestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDecoderManifestOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/DeleteDecoderManifestOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[DeleteDecoderManifestError](src/AmazonIotFleetwise/Errors/DeleteDecoderManifestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteFleet(DeleteFleetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a fleet. Before you delete a fleet, all vehicles must be dissociated from the fleet. For more information, see Delete a fleet (AWS CLI) in the Amazon Web Services IoT FleetWise Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.DeleteFleet(new DeleteFleetOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteFleet.IoTAutobahnControlPlaneDeleteFleet,
    });
}
catch (ApiException<DeleteFleetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFleetOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/DeleteFleetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[DeleteFleetError](src/AmazonIotFleetwise/Errors/DeleteFleetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteModelManifest(DeleteModelManifestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a vehicle model (model manifest).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.DeleteModelManifest(new DeleteModelManifestOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteModelManifest.IoTAutobahnControlPlaneDeleteModelManifest,
    });
}
catch (ApiException<DeleteModelManifestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteModelManifestOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/DeleteModelManifestOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[DeleteModelManifestError](src/AmazonIotFleetwise/Errors/DeleteModelManifestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteSignalCatalog(DeleteSignalCatalogOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a signal catalog.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.DeleteSignalCatalog(new DeleteSignalCatalogOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteSignalCatalog.IoTAutobahnControlPlaneDeleteSignalCatalog,
    });
}
catch (ApiException<DeleteSignalCatalogError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSignalCatalogOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/DeleteSignalCatalogOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[DeleteSignalCatalogError](src/AmazonIotFleetwise/Errors/DeleteSignalCatalogError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteVehicle(DeleteVehicleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a vehicle and removes it from any campaigns.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.DeleteVehicle(new DeleteVehicleOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteVehicle.IoTAutobahnControlPlaneDeleteVehicle,
    });
}
catch (ApiException<DeleteVehicleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteVehicleOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/DeleteVehicleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[DeleteVehicleError](src/AmazonIotFleetwise/Errors/DeleteVehicleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisassociateVehicleFleet(DisassociateVehicleFleetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes, or disassociates, a vehicle from a fleet. Disassociating a vehicle from a fleet doesn't delete the vehicle.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.DisassociateVehicleFleet(new DisassociateVehicleFleetOperationRequest
    {
        XAmzTarget = XAmzTargetDisassociateVehicleFleet.IoTAutobahnControlPlaneDisassociateVehicleFleet,
    });
}
catch (ApiException<DisassociateVehicleFleetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateVehicleFleetOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/DisassociateVehicleFleetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[DisassociateVehicleFleetError](src/AmazonIotFleetwise/Errors/DisassociateVehicleFleetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetCampaign(GetCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a campaign. Access to certain Amazon Web Services IoT FleetWise features is currently gated. For more information, see Amazon Web Services Region and feature availability in the Amazon Web Services IoT FleetWise Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.GetCampaign(new GetCampaignOperationRequest
    {
        XAmzTarget = XAmzTargetGetCampaign.IoTAutobahnControlPlaneGetCampaign,
    });
}
catch (ApiException<GetCampaignError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCampaignOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/GetCampaignOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[GetCampaignError](src/AmazonIotFleetwise/Errors/GetCampaignError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDecoderManifest(GetDecoderManifestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a created decoder manifest.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.GetDecoderManifest(new GetDecoderManifestOperationRequest
    {
        XAmzTarget = XAmzTargetGetDecoderManifest.IoTAutobahnControlPlaneGetDecoderManifest,
    });
}
catch (ApiException<GetDecoderManifestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDecoderManifestOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/GetDecoderManifestOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[GetDecoderManifestError](src/AmazonIotFleetwise/Errors/GetDecoderManifestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetFleet(GetFleetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a fleet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.GetFleet(new GetFleetOperationRequest
    {
        XAmzTarget = XAmzTargetGetFleet.IoTAutobahnControlPlaneGetFleet,
    });
}
catch (ApiException<GetFleetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFleetOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/GetFleetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[GetFleetError](src/AmazonIotFleetwise/Errors/GetFleetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetLoggingOptions(GetLoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the logging options.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.GetLoggingOptions(new GetLoggingOptionsRequest
    {
        XAmzTarget = XAmzTargetGetLoggingOptions.IoTAutobahnControlPlaneGetLoggingOptions,
    });
}
catch (ApiException<GetLoggingOptionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLoggingOptionsRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/GetLoggingOptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[GetLoggingOptionsError](src/AmazonIotFleetwise/Errors/GetLoggingOptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetModelManifest(GetModelManifestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a vehicle model (model manifest).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.GetModelManifest(new GetModelManifestOperationRequest
    {
        XAmzTarget = XAmzTargetGetModelManifest.IoTAutobahnControlPlaneGetModelManifest,
    });
}
catch (ApiException<GetModelManifestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetModelManifestOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/GetModelManifestOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[GetModelManifestError](src/AmazonIotFleetwise/Errors/GetModelManifestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetRegisterAccountStatus(GetRegisterAccountStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the status of registering your Amazon Web Services account, IAM, and Amazon Timestream resources so that Amazon Web Services IoT FleetWise can transfer your vehicle data to the Amazon Web Services Cloud. For more information, including step-by-step procedures, see Setting up Amazon Web Services IoT FleetWise. This API operation doesn't require input parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.GetRegisterAccountStatus(new GetRegisterAccountStatusRequest
    {
        XAmzTarget = XAmzTargetGetRegisterAccountStatus.IoTAutobahnControlPlaneGetRegisterAccountStatus,
    });
}
catch (ApiException<GetRegisterAccountStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRegisterAccountStatusRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/GetRegisterAccountStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[GetRegisterAccountStatusError](src/AmazonIotFleetwise/Errors/GetRegisterAccountStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetSignalCatalog(GetSignalCatalogOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a signal catalog.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.GetSignalCatalog(new GetSignalCatalogOperationRequest
    {
        XAmzTarget = XAmzTargetGetSignalCatalog.IoTAutobahnControlPlaneGetSignalCatalog,
    });
}
catch (ApiException<GetSignalCatalogError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSignalCatalogOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/GetSignalCatalogOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[GetSignalCatalogError](src/AmazonIotFleetwise/Errors/GetSignalCatalogError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetVehicle(GetVehicleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a vehicle.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.GetVehicle(new GetVehicleOperationRequest
    {
        XAmzTarget = XAmzTargetGetVehicle.IoTAutobahnControlPlaneGetVehicle,
    });
}
catch (ApiException<GetVehicleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetVehicleOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/GetVehicleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[GetVehicleError](src/AmazonIotFleetwise/Errors/GetVehicleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetVehicleStatus(GetVehicleStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the status of campaigns, decoder manifests, or state templates associated with a vehicle.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.GetVehicleStatus(new GetVehicleStatusOperationRequest
    {
        XAmzTarget = XAmzTargetGetVehicleStatus.IoTAutobahnControlPlaneGetVehicleStatus,
    });
}
catch (ApiException<GetVehicleStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetVehicleStatusOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/GetVehicleStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[GetVehicleStatusError](src/AmazonIotFleetwise/Errors/GetVehicleStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ImportDecoderManifest(ImportDecoderManifestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a decoder manifest using your existing CAN DBC file from your local device. The CAN signal name must be unique and not repeated across CAN message definitions in a .dbc file.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.ImportDecoderManifest(new ImportDecoderManifestOperationRequest
    {
        XAmzTarget = XAmzTargetImportDecoderManifest.IoTAutobahnControlPlaneImportDecoderManifest,
    });
}
catch (ApiException<ImportDecoderManifestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ImportDecoderManifestOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ImportDecoderManifestOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[ImportDecoderManifestError](src/AmazonIotFleetwise/Errors/ImportDecoderManifestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ImportSignalCatalog(ImportSignalCatalogOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a signal catalog using your existing VSS formatted content from your local device.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.ImportSignalCatalog(new ImportSignalCatalogOperationRequest
    {
        XAmzTarget = XAmzTargetImportSignalCatalog.IoTAutobahnControlPlaneImportSignalCatalog,
    });
}
catch (ApiException<ImportSignalCatalogError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ImportSignalCatalogOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ImportSignalCatalogOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[ImportSignalCatalogError](src/AmazonIotFleetwise/Errors/ImportSignalCatalogError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListCampaigns(ListCampaignsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists information about created campaigns. This API operation uses pagination. Specify the nextToken parameter in the request to return more results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.ListCampaigns(new ListCampaignsOperationRequest
    {
        XAmzTarget = XAmzTargetListCampaigns.IoTAutobahnControlPlaneListCampaigns,
    });
}
catch (ApiException<ListCampaignsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCampaignsOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListCampaignsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[ListCampaignsError](src/AmazonIotFleetwise/Errors/ListCampaignsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDecoderManifestNetworkInterfaces(ListDecoderManifestNetworkInterfacesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the network interfaces specified in a decoder manifest. This API operation uses pagination. Specify the nextToken parameter in the request to return more results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.ListDecoderManifestNetworkInterfaces(
        new ListDecoderManifestNetworkInterfacesOperationRequest
        {
            XAmzTarget = XAmzTargetListDecoderManifestNetworkInterfaces.IoTAutobahnControlPlaneListDecoderManifestNetworkInterfaces,
        });
}
catch (ApiException<ListDecoderManifestNetworkInterfacesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDecoderManifestNetworkInterfacesOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListDecoderManifestNetworkInterfacesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[ListDecoderManifestNetworkInterfacesError](src/AmazonIotFleetwise/Errors/ListDecoderManifestNetworkInterfacesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDecoderManifestSignals(ListDecoderManifestSignalsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A list of information about signal decoders specified in a decoder manifest. This API operation uses pagination. Specify the nextToken parameter in the request to return more results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.ListDecoderManifestSignals(new ListDecoderManifestSignalsOperationRequest
    {
        XAmzTarget = XAmzTargetListDecoderManifestSignals.IoTAutobahnControlPlaneListDecoderManifestSignals,
    });
}
catch (ApiException<ListDecoderManifestSignalsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDecoderManifestSignalsOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListDecoderManifestSignalsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[ListDecoderManifestSignalsError](src/AmazonIotFleetwise/Errors/ListDecoderManifestSignalsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDecoderManifests(ListDecoderManifestsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists decoder manifests. This API operation uses pagination. Specify the nextToken parameter in the request to return more results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.ListDecoderManifests(new ListDecoderManifestsOperationRequest
    {
        XAmzTarget = XAmzTargetListDecoderManifests.IoTAutobahnControlPlaneListDecoderManifests,
    });
}
catch (ApiException<ListDecoderManifestsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDecoderManifestsOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListDecoderManifestsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[ListDecoderManifestsError](src/AmazonIotFleetwise/Errors/ListDecoderManifestsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListFleets(ListFleetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information for each created fleet in an Amazon Web Services account. This API operation uses pagination. Specify the nextToken parameter in the request to return more results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.ListFleets(new ListFleetsOperationRequest
    {
        XAmzTarget = XAmzTargetListFleets.IoTAutobahnControlPlaneListFleets,
    });
}
catch (ApiException<ListFleetsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFleetsOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListFleetsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[ListFleetsError](src/AmazonIotFleetwise/Errors/ListFleetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListFleetsForVehicle(ListFleetsForVehicleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of IDs for all fleets that the vehicle is associated with. This API operation uses pagination. Specify the nextToken parameter in the request to return more results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.ListFleetsForVehicle(new ListFleetsForVehicleOperationRequest
    {
        XAmzTarget = XAmzTargetListFleetsForVehicle.IoTAutobahnControlPlaneListFleetsForVehicle,
    });
}
catch (ApiException<ListFleetsForVehicleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFleetsForVehicleOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListFleetsForVehicleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[ListFleetsForVehicleError](src/AmazonIotFleetwise/Errors/ListFleetsForVehicleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListModelManifestNodes(ListModelManifestNodesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists information about nodes specified in a vehicle model (model manifest). This API operation uses pagination. Specify the nextToken parameter in the request to return more results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.ListModelManifestNodes(new ListModelManifestNodesOperationRequest
    {
        XAmzTarget = XAmzTargetListModelManifestNodes.IoTAutobahnControlPlaneListModelManifestNodes,
    });
}
catch (ApiException<ListModelManifestNodesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListModelManifestNodesOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListModelManifestNodesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[ListModelManifestNodesError](src/AmazonIotFleetwise/Errors/ListModelManifestNodesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListModelManifests(ListModelManifestsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of vehicle models (model manifests). This API operation uses pagination. Specify the nextToken parameter in the request to return more results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.ListModelManifests(new ListModelManifestsOperationRequest
    {
        XAmzTarget = XAmzTargetListModelManifests.IoTAutobahnControlPlaneListModelManifests,
    });
}
catch (ApiException<ListModelManifestsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListModelManifestsOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListModelManifestsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[ListModelManifestsError](src/AmazonIotFleetwise/Errors/ListModelManifestsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSignalCatalogNodes(ListSignalCatalogNodesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists of information about the signals (nodes) specified in a signal catalog. This API operation uses pagination. Specify the nextToken parameter in the request to return more results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.ListSignalCatalogNodes(new ListSignalCatalogNodesOperationRequest
    {
        XAmzTarget = XAmzTargetListSignalCatalogNodes.IoTAutobahnControlPlaneListSignalCatalogNodes,
    });
}
catch (ApiException<ListSignalCatalogNodesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSignalCatalogNodesOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListSignalCatalogNodesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[ListSignalCatalogNodesError](src/AmazonIotFleetwise/Errors/ListSignalCatalogNodesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSignalCatalogs(ListSignalCatalogsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the created signal catalogs in an Amazon Web Services account. You can use to list information about each signal (node) specified in a signal catalog. This API operation uses pagination. Specify the nextToken parameter in the request to return more results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.ListSignalCatalogs(new ListSignalCatalogsOperationRequest
    {
        XAmzTarget = XAmzTargetListSignalCatalogs.IoTAutobahnControlPlaneListSignalCatalogs,
    });
}
catch (ApiException<ListSignalCatalogsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSignalCatalogsOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListSignalCatalogsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[ListSignalCatalogsError](src/AmazonIotFleetwise/Errors/ListSignalCatalogsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags (metadata) you have assigned to the resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.IoTAutobahnControlPlaneListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonIotFleetwise/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListVehicles(ListVehiclesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of summaries of created vehicles. This API operation uses pagination. Specify the nextToken parameter in the request to return more results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.ListVehicles(new ListVehiclesOperationRequest
    {
        XAmzTarget = XAmzTargetListVehicles.IoTAutobahnControlPlaneListVehicles,
    });
}
catch (ApiException<ListVehiclesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVehiclesOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListVehiclesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[ListVehiclesError](src/AmazonIotFleetwise/Errors/ListVehiclesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListVehiclesInFleet(ListVehiclesInFleetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of summaries of all vehicles associated with a fleet. This API operation uses pagination. Specify the nextToken parameter in the request to return more results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.ListVehiclesInFleet(new ListVehiclesInFleetOperationRequest
    {
        XAmzTarget = XAmzTargetListVehiclesInFleet.IoTAutobahnControlPlaneListVehiclesInFleet,
    });
}
catch (ApiException<ListVehiclesInFleetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVehiclesInFleetOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListVehiclesInFleetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[ListVehiclesInFleetError](src/AmazonIotFleetwise/Errors/ListVehiclesInFleetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutLoggingOptions(PutLoggingOptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates the logging option.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.PutLoggingOptions(new PutLoggingOptionsOperationRequest
    {
        XAmzTarget = XAmzTargetPutLoggingOptions.IoTAutobahnControlPlanePutLoggingOptions,
    });
}
catch (ApiException<PutLoggingOptionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutLoggingOptionsOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/PutLoggingOptionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[PutLoggingOptionsError](src/AmazonIotFleetwise/Errors/PutLoggingOptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RegisterAccount(RegisterAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API operation contains deprecated parameters. Register your account again without the Timestream resources parameter so that Amazon Web Services IoT FleetWise can remove the Timestream metadata stored. You should then pass the data destination into the CreateCampaign API operation. You must delete any existing campaigns that include an empty data destination before you register your account again. For more information, see the DeleteCampaign API operation. If you want to delete the Timestream inline policy from the service-linked role, such as to mitigate an overly permissive policy, you must first delete any existing campaigns. Then delete the service-linked role and register your account again to enable CloudWatch metrics. For more information, see DeleteServiceLinkedRole in the Identity and Access Management API Reference. Registers your Amazon Web Services account, IAM, and Amazon Timestream resources so Amazon Web Services IoT FleetWise can transfer your vehicle data to the Amazon Web Services Cloud. For more information, including step-by-step procedures, see Setting up Amazon Web Services IoT FleetWise. An Amazon Web Services account is not the same thing as a "user." A

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.RegisterAccount(new RegisterAccountOperationRequest
    {
        XAmzTarget = XAmzTargetRegisterAccount.IoTAutobahnControlPlaneRegisterAccount,
    });
}
catch (ApiException<RegisterAccountError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterAccountOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/RegisterAccountOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[RegisterAccountError](src/AmazonIotFleetwise/Errors/RegisterAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds to or modifies the tags of the given resource. Tags are metadata which can be used to manage a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.TagResource(new TagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetTagResource.IoTAutobahnControlPlaneTagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonIotFleetwise/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the given tags (metadata) from the resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.UntagResource(new UntagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetUntagResource.IoTAutobahnControlPlaneUntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonIotFleetwise/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateCampaign(UpdateCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a campaign.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.UpdateCampaign(new UpdateCampaignOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateCampaign.IoTAutobahnControlPlaneUpdateCampaign,
    });
}
catch (ApiException<UpdateCampaignError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCampaignOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/UpdateCampaignOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[UpdateCampaignError](src/AmazonIotFleetwise/Errors/UpdateCampaignError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateDecoderManifest(UpdateDecoderManifestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a decoder manifest. A decoder manifest can only be updated when the status is DRAFT. Only ACTIVE decoder manifests can be associated with vehicles.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.UpdateDecoderManifest(new UpdateDecoderManifestOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateDecoderManifest.IoTAutobahnControlPlaneUpdateDecoderManifest,
    });
}
catch (ApiException<UpdateDecoderManifestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDecoderManifestOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/UpdateDecoderManifestOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[UpdateDecoderManifestError](src/AmazonIotFleetwise/Errors/UpdateDecoderManifestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateFleet(UpdateFleetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the description of an existing fleet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.UpdateFleet(new UpdateFleetOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateFleet.IoTAutobahnControlPlaneUpdateFleet,
    });
}
catch (ApiException<UpdateFleetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFleetOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/UpdateFleetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[UpdateFleetError](src/AmazonIotFleetwise/Errors/UpdateFleetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateModelManifest(UpdateModelManifestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a vehicle model (model manifest). If created vehicles are associated with a vehicle model, it can't be updated.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.UpdateModelManifest(new UpdateModelManifestOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateModelManifest.IoTAutobahnControlPlaneUpdateModelManifest,
    });
}
catch (ApiException<UpdateModelManifestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateModelManifestOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/UpdateModelManifestOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[UpdateModelManifestError](src/AmazonIotFleetwise/Errors/UpdateModelManifestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateSignalCatalog(UpdateSignalCatalogOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a signal catalog.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.UpdateSignalCatalog(new UpdateSignalCatalogOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateSignalCatalog.IoTAutobahnControlPlaneUpdateSignalCatalog,
    });
}
catch (ApiException<UpdateSignalCatalogError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSignalCatalogOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/UpdateSignalCatalogOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[UpdateSignalCatalogError](src/AmazonIotFleetwise/Errors/UpdateSignalCatalogError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateVehicle(UpdateVehicleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a vehicle. Access to certain Amazon Web Services IoT FleetWise features is currently gated. For more information, see Amazon Web Services Region and feature availability in the Amazon Web Services IoT FleetWise Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsIotFleetwise.UpdateVehicle(new UpdateVehicleOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateVehicle.IoTAutobahnControlPlaneUpdateVehicle,
    });
}
catch (ApiException<UpdateVehicleApiError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateVehicleOperationRequest](src/AmazonIotFleetwise/Requests/AwsIotFleetwise/UpdateVehicleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[UpdateVehicleApiError](src/AmazonIotFleetwise/Errors/UpdateVehicleApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonIotFleetwise/Api/Operations.cs)

<details>
<summary><code>Task GetEncryptionConfiguration(GetEncryptionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the encryption configuration for resources and data in Amazon Web Services IoT FleetWise.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetEncryptionConfiguration(new GetEncryptionConfigurationRequest
    {
        XAmzTarget = XAmzTargetAwsIoTFleetWiseOperationsApi.IoTAutobahnControlPlaneGetEncryptionConfiguration,
    });
}
catch (ApiException<GetEncryptionConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEncryptionConfigurationRequest](src/AmazonIotFleetwise/Requests/Operations/GetEncryptionConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[GetEncryptionConfigurationError](src/AmazonIotFleetwise/Errors/GetEncryptionConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutEncryptionConfiguration(PutEncryptionConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates the encryption configuration. Amazon Web Services IoT FleetWise can encrypt your data and resources using an Amazon Web Services managed key. Or, you can use a KMS key that you own and manage. For more information, see Data encryption in the Amazon Web Services IoT FleetWise Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutEncryptionConfiguration(new PutEncryptionConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetPutEncryptionConfiguration.IoTAutobahnControlPlanePutEncryptionConfiguration,
    });
}
catch (ApiException<PutEncryptionConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutEncryptionConfigurationOperationRequest](src/AmazonIotFleetwise/Requests/Operations/PutEncryptionConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[PutEncryptionConfigurationError](src/AmazonIotFleetwise/Errors/PutEncryptionConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## StateTemplate

> Source: [StateTemplate](src/AmazonIotFleetwise/Api/StateTemplate.cs)

<details>
<summary><code>Task CreateStateTemplate(CreateStateTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a state template. State templates contain state properties, which are signals that belong to a signal catalog that is synchronized between the Amazon Web Services IoT FleetWise Edge and the Amazon Web Services Cloud. Access to certain Amazon Web Services IoT FleetWise features is currently gated. For more information, see Amazon Web Services Region and feature availability in the Amazon Web Services IoT FleetWise Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StateTemplate.CreateStateTemplate(new CreateStateTemplateOperationRequest
    {
        XAmzTarget = XAmzTargetAwsIoTFleetWiseStateTemplateApi.IoTAutobahnControlPlaneCreateStateTemplate,
    });
}
catch (ApiException<CreateStateTemplateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStateTemplateOperationRequest](src/AmazonIotFleetwise/Requests/StateTemplate/CreateStateTemplateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[CreateStateTemplateError](src/AmazonIotFleetwise/Errors/CreateStateTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteStateTemplate(DeleteStateTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a state template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StateTemplate.DeleteStateTemplate(new DeleteStateTemplateOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteStateTemplate.IoTAutobahnControlPlaneDeleteStateTemplate,
    });
}
catch (ApiException<DeleteStateTemplateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteStateTemplateOperationRequest](src/AmazonIotFleetwise/Requests/StateTemplate/DeleteStateTemplateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[DeleteStateTemplateError](src/AmazonIotFleetwise/Errors/DeleteStateTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetStateTemplate(GetStateTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a state template. Access to certain Amazon Web Services IoT FleetWise features is currently gated. For more information, see Amazon Web Services Region and feature availability in the Amazon Web Services IoT FleetWise Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StateTemplate.GetStateTemplate(new GetStateTemplateOperationRequest
    {
        XAmzTarget = XAmzTargetGetStateTemplate.IoTAutobahnControlPlaneGetStateTemplate,
    });
}
catch (ApiException<GetStateTemplateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStateTemplateOperationRequest](src/AmazonIotFleetwise/Requests/StateTemplate/GetStateTemplateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[GetStateTemplateError](src/AmazonIotFleetwise/Errors/GetStateTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListStateTemplates(ListStateTemplatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists information about created state templates. Access to certain Amazon Web Services IoT FleetWise features is currently gated. For more information, see Amazon Web Services Region and feature availability in the Amazon Web Services IoT FleetWise Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StateTemplate.ListStateTemplates(new ListStateTemplatesOperationRequest
    {
        XAmzTarget = XAmzTargetListStateTemplates.IoTAutobahnControlPlaneListStateTemplates,
    });
}
catch (ApiException<ListStateTemplatesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStateTemplatesOperationRequest](src/AmazonIotFleetwise/Requests/StateTemplate/ListStateTemplatesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[ListStateTemplatesError](src/AmazonIotFleetwise/Errors/ListStateTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateStateTemplate(UpdateStateTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a state template. Access to certain Amazon Web Services IoT FleetWise features is currently gated. For more information, see Amazon Web Services Region and feature availability in the Amazon Web Services IoT FleetWise Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StateTemplate.UpdateStateTemplate(new UpdateStateTemplateOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateStateTemplate.IoTAutobahnControlPlaneUpdateStateTemplate,
    });
}
catch (ApiException<UpdateStateTemplateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateStateTemplateOperationRequest](src/AmazonIotFleetwise/Requests/StateTemplate/UpdateStateTemplateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotFleetwise/Core/Exceptions/ApiException.cs)&lt;[UpdateStateTemplateError](src/AmazonIotFleetwise/Errors/UpdateStateTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

