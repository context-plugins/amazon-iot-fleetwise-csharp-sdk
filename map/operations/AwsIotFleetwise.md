<!-- Generated file — do not edit; regenerated with the SDK. -->

# AwsIotFleetwise — operations

Accessor: `client.AwsIotFleetwise` · Source: `src/AmazonIotFleetwise/Api/AwsIotFleetwise.cs` · 50 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateVehicleFleet

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateVehicleFleet(AssociateVehicleFleetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AssociateVehicleFleetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateVehicleFleetOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/AssociateVehicleFleetOperationRequest.cs` |
| `XAmzTargetAssociateVehicleFleet` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetAssociateVehicleFleet.cs` |
| `AssociateVehicleFleetError` | `src/AmazonIotFleetwise/Errors/AssociateVehicleFleetError.cs` |

### BatchCreateVehicle

- **Auth**: `options.Sigv4`
- **Signature**: `BatchCreateVehicle(BatchCreateVehicleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<BatchCreateVehicleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchCreateVehicleOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/BatchCreateVehicleOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonIotFleetwise/Models/Enums/XAmzTarget.cs` |
| `BatchCreateVehicleError` | `src/AmazonIotFleetwise/Errors/BatchCreateVehicleError.cs` |

### BatchUpdateVehicle

- **Auth**: `options.Sigv4`
- **Signature**: `BatchUpdateVehicle(BatchUpdateVehicleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<BatchUpdateVehicleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchUpdateVehicleOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/BatchUpdateVehicleOperationRequest.cs` |
| `XAmzTargetBatchUpdateVehicle` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetBatchUpdateVehicle.cs` |
| `BatchUpdateVehicleError` | `src/AmazonIotFleetwise/Errors/BatchUpdateVehicleError.cs` |

### CreateCampaign

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCampaign(CreateCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateCampaignError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCampaignOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/CreateCampaignOperationRequest.cs` |
| `XAmzTargetCreateCampaign` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetCreateCampaign.cs` |
| `CreateCampaignError` | `src/AmazonIotFleetwise/Errors/CreateCampaignError.cs` |

### CreateDecoderManifest

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDecoderManifest(CreateDecoderManifestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateDecoderManifestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDecoderManifestOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/CreateDecoderManifestOperationRequest.cs` |
| `XAmzTargetCreateDecoderManifest` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetCreateDecoderManifest.cs` |
| `CreateDecoderManifestError` | `src/AmazonIotFleetwise/Errors/CreateDecoderManifestError.cs` |

### CreateFleet

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFleet(CreateFleetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateFleetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFleetOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/CreateFleetOperationRequest.cs` |
| `XAmzTargetCreateFleet` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetCreateFleet.cs` |
| `CreateFleetError` | `src/AmazonIotFleetwise/Errors/CreateFleetError.cs` |

### CreateModelManifest

- **Auth**: `options.Sigv4`
- **Signature**: `CreateModelManifest(CreateModelManifestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateModelManifestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateModelManifestOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/CreateModelManifestOperationRequest.cs` |
| `XAmzTargetCreateModelManifest` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetCreateModelManifest.cs` |
| `CreateModelManifestError` | `src/AmazonIotFleetwise/Errors/CreateModelManifestError.cs` |

### CreateSignalCatalog

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSignalCatalog(CreateSignalCatalogOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateSignalCatalogError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSignalCatalogOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/CreateSignalCatalogOperationRequest.cs` |
| `XAmzTargetCreateSignalCatalog` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetCreateSignalCatalog.cs` |
| `CreateSignalCatalogError` | `src/AmazonIotFleetwise/Errors/CreateSignalCatalogError.cs` |

### CreateVehicle

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVehicle(CreateVehicleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateVehicleApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateVehicleOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/CreateVehicleOperationRequest.cs` |
| `XAmzTargetCreateVehicle` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetCreateVehicle.cs` |
| `CreateVehicleApiError` | `src/AmazonIotFleetwise/Errors/CreateVehicleApiError.cs` |

### DeleteCampaign

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCampaign(DeleteCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteCampaignError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCampaignOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/DeleteCampaignOperationRequest.cs` |
| `XAmzTargetDeleteCampaign` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetDeleteCampaign.cs` |
| `DeleteCampaignError` | `src/AmazonIotFleetwise/Errors/DeleteCampaignError.cs` |

### DeleteDecoderManifest

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDecoderManifest(DeleteDecoderManifestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteDecoderManifestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDecoderManifestOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/DeleteDecoderManifestOperationRequest.cs` |
| `XAmzTargetDeleteDecoderManifest` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetDeleteDecoderManifest.cs` |
| `DeleteDecoderManifestError` | `src/AmazonIotFleetwise/Errors/DeleteDecoderManifestError.cs` |

### DeleteFleet

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFleet(DeleteFleetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteFleetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFleetOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/DeleteFleetOperationRequest.cs` |
| `XAmzTargetDeleteFleet` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetDeleteFleet.cs` |
| `DeleteFleetError` | `src/AmazonIotFleetwise/Errors/DeleteFleetError.cs` |

### DeleteModelManifest

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteModelManifest(DeleteModelManifestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteModelManifestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteModelManifestOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/DeleteModelManifestOperationRequest.cs` |
| `XAmzTargetDeleteModelManifest` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetDeleteModelManifest.cs` |
| `DeleteModelManifestError` | `src/AmazonIotFleetwise/Errors/DeleteModelManifestError.cs` |

### DeleteSignalCatalog

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSignalCatalog(DeleteSignalCatalogOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteSignalCatalogError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSignalCatalogOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/DeleteSignalCatalogOperationRequest.cs` |
| `XAmzTargetDeleteSignalCatalog` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetDeleteSignalCatalog.cs` |
| `DeleteSignalCatalogError` | `src/AmazonIotFleetwise/Errors/DeleteSignalCatalogError.cs` |

### DeleteVehicle

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVehicle(DeleteVehicleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteVehicleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteVehicleOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/DeleteVehicleOperationRequest.cs` |
| `XAmzTargetDeleteVehicle` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetDeleteVehicle.cs` |
| `DeleteVehicleError` | `src/AmazonIotFleetwise/Errors/DeleteVehicleError.cs` |

### DisassociateVehicleFleet

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateVehicleFleet(DisassociateVehicleFleetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DisassociateVehicleFleetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateVehicleFleetOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/DisassociateVehicleFleetOperationRequest.cs` |
| `XAmzTargetDisassociateVehicleFleet` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetDisassociateVehicleFleet.cs` |
| `DisassociateVehicleFleetError` | `src/AmazonIotFleetwise/Errors/DisassociateVehicleFleetError.cs` |

### GetCampaign

- **Auth**: `options.Sigv4`
- **Signature**: `GetCampaign(GetCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetCampaignError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCampaignOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/GetCampaignOperationRequest.cs` |
| `XAmzTargetGetCampaign` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetGetCampaign.cs` |
| `GetCampaignError` | `src/AmazonIotFleetwise/Errors/GetCampaignError.cs` |

### GetDecoderManifest

- **Auth**: `options.Sigv4`
- **Signature**: `GetDecoderManifest(GetDecoderManifestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetDecoderManifestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDecoderManifestOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/GetDecoderManifestOperationRequest.cs` |
| `XAmzTargetGetDecoderManifest` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetGetDecoderManifest.cs` |
| `GetDecoderManifestError` | `src/AmazonIotFleetwise/Errors/GetDecoderManifestError.cs` |

### GetFleet

- **Auth**: `options.Sigv4`
- **Signature**: `GetFleet(GetFleetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetFleetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFleetOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/GetFleetOperationRequest.cs` |
| `XAmzTargetGetFleet` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetGetFleet.cs` |
| `GetFleetError` | `src/AmazonIotFleetwise/Errors/GetFleetError.cs` |

### GetLoggingOptions

- **Auth**: `options.Sigv4`
- **Signature**: `GetLoggingOptions(GetLoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetLoggingOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLoggingOptionsRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/GetLoggingOptionsRequest.cs` |
| `XAmzTargetGetLoggingOptions` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetGetLoggingOptions.cs` |
| `GetLoggingOptionsError` | `src/AmazonIotFleetwise/Errors/GetLoggingOptionsError.cs` |

### GetModelManifest

- **Auth**: `options.Sigv4`
- **Signature**: `GetModelManifest(GetModelManifestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetModelManifestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetModelManifestOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/GetModelManifestOperationRequest.cs` |
| `XAmzTargetGetModelManifest` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetGetModelManifest.cs` |
| `GetModelManifestError` | `src/AmazonIotFleetwise/Errors/GetModelManifestError.cs` |

### GetRegisterAccountStatus

- **Auth**: `options.Sigv4`
- **Signature**: `GetRegisterAccountStatus(GetRegisterAccountStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetRegisterAccountStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRegisterAccountStatusRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/GetRegisterAccountStatusRequest.cs` |
| `XAmzTargetGetRegisterAccountStatus` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetGetRegisterAccountStatus.cs` |
| `GetRegisterAccountStatusError` | `src/AmazonIotFleetwise/Errors/GetRegisterAccountStatusError.cs` |

### GetSignalCatalog

- **Auth**: `options.Sigv4`
- **Signature**: `GetSignalCatalog(GetSignalCatalogOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetSignalCatalogError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSignalCatalogOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/GetSignalCatalogOperationRequest.cs` |
| `XAmzTargetGetSignalCatalog` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetGetSignalCatalog.cs` |
| `GetSignalCatalogError` | `src/AmazonIotFleetwise/Errors/GetSignalCatalogError.cs` |

### GetVehicle

- **Auth**: `options.Sigv4`
- **Signature**: `GetVehicle(GetVehicleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetVehicleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetVehicleOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/GetVehicleOperationRequest.cs` |
| `XAmzTargetGetVehicle` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetGetVehicle.cs` |
| `GetVehicleError` | `src/AmazonIotFleetwise/Errors/GetVehicleError.cs` |

### GetVehicleStatus

- **Auth**: `options.Sigv4`
- **Signature**: `GetVehicleStatus(GetVehicleStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetVehicleStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetVehicleStatusOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/GetVehicleStatusOperationRequest.cs` |
| `XAmzTargetGetVehicleStatus` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetGetVehicleStatus.cs` |
| `GetVehicleStatusError` | `src/AmazonIotFleetwise/Errors/GetVehicleStatusError.cs` |

### ImportDecoderManifest

- **Auth**: `options.Sigv4`
- **Signature**: `ImportDecoderManifest(ImportDecoderManifestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ImportDecoderManifestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportDecoderManifestOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ImportDecoderManifestOperationRequest.cs` |
| `XAmzTargetImportDecoderManifest` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetImportDecoderManifest.cs` |
| `ImportDecoderManifestError` | `src/AmazonIotFleetwise/Errors/ImportDecoderManifestError.cs` |

### ImportSignalCatalog

- **Auth**: `options.Sigv4`
- **Signature**: `ImportSignalCatalog(ImportSignalCatalogOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ImportSignalCatalogError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportSignalCatalogOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ImportSignalCatalogOperationRequest.cs` |
| `XAmzTargetImportSignalCatalog` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetImportSignalCatalog.cs` |
| `ImportSignalCatalogError` | `src/AmazonIotFleetwise/Errors/ImportSignalCatalogError.cs` |

### ListCampaigns

- **Auth**: `options.Sigv4`
- **Signature**: `ListCampaigns(ListCampaignsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListCampaignsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCampaignsOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListCampaignsOperationRequest.cs` |
| `XAmzTargetListCampaigns` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetListCampaigns.cs` |
| `ListCampaignsError` | `src/AmazonIotFleetwise/Errors/ListCampaignsError.cs` |

### ListDecoderManifestNetworkInterfaces

- **Auth**: `options.Sigv4`
- **Signature**: `ListDecoderManifestNetworkInterfaces(ListDecoderManifestNetworkInterfacesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListDecoderManifestNetworkInterfacesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDecoderManifestNetworkInterfacesOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListDecoderManifestNetworkInterfacesOperationRequest.cs` |
| `XAmzTargetListDecoderManifestNetworkInterfaces` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetListDecoderManifestNetworkInterfaces.cs` |
| `ListDecoderManifestNetworkInterfacesError` | `src/AmazonIotFleetwise/Errors/ListDecoderManifestNetworkInterfacesError.cs` |

### ListDecoderManifestSignals

- **Auth**: `options.Sigv4`
- **Signature**: `ListDecoderManifestSignals(ListDecoderManifestSignalsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListDecoderManifestSignalsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDecoderManifestSignalsOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListDecoderManifestSignalsOperationRequest.cs` |
| `XAmzTargetListDecoderManifestSignals` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetListDecoderManifestSignals.cs` |
| `ListDecoderManifestSignalsError` | `src/AmazonIotFleetwise/Errors/ListDecoderManifestSignalsError.cs` |

### ListDecoderManifests

- **Auth**: `options.Sigv4`
- **Signature**: `ListDecoderManifests(ListDecoderManifestsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListDecoderManifestsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDecoderManifestsOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListDecoderManifestsOperationRequest.cs` |
| `XAmzTargetListDecoderManifests` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetListDecoderManifests.cs` |
| `ListDecoderManifestsError` | `src/AmazonIotFleetwise/Errors/ListDecoderManifestsError.cs` |

### ListFleets

- **Auth**: `options.Sigv4`
- **Signature**: `ListFleets(ListFleetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListFleetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFleetsOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListFleetsOperationRequest.cs` |
| `XAmzTargetListFleets` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetListFleets.cs` |
| `ListFleetsError` | `src/AmazonIotFleetwise/Errors/ListFleetsError.cs` |

### ListFleetsForVehicle

- **Auth**: `options.Sigv4`
- **Signature**: `ListFleetsForVehicle(ListFleetsForVehicleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListFleetsForVehicleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFleetsForVehicleOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListFleetsForVehicleOperationRequest.cs` |
| `XAmzTargetListFleetsForVehicle` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetListFleetsForVehicle.cs` |
| `ListFleetsForVehicleError` | `src/AmazonIotFleetwise/Errors/ListFleetsForVehicleError.cs` |

### ListModelManifestNodes

- **Auth**: `options.Sigv4`
- **Signature**: `ListModelManifestNodes(ListModelManifestNodesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListModelManifestNodesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListModelManifestNodesOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListModelManifestNodesOperationRequest.cs` |
| `XAmzTargetListModelManifestNodes` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetListModelManifestNodes.cs` |
| `ListModelManifestNodesError` | `src/AmazonIotFleetwise/Errors/ListModelManifestNodesError.cs` |

### ListModelManifests

- **Auth**: `options.Sigv4`
- **Signature**: `ListModelManifests(ListModelManifestsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListModelManifestsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListModelManifestsOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListModelManifestsOperationRequest.cs` |
| `XAmzTargetListModelManifests` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetListModelManifests.cs` |
| `ListModelManifestsError` | `src/AmazonIotFleetwise/Errors/ListModelManifestsError.cs` |

### ListSignalCatalogNodes

- **Auth**: `options.Sigv4`
- **Signature**: `ListSignalCatalogNodes(ListSignalCatalogNodesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListSignalCatalogNodesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSignalCatalogNodesOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListSignalCatalogNodesOperationRequest.cs` |
| `XAmzTargetListSignalCatalogNodes` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetListSignalCatalogNodes.cs` |
| `ListSignalCatalogNodesError` | `src/AmazonIotFleetwise/Errors/ListSignalCatalogNodesError.cs` |

### ListSignalCatalogs

- **Auth**: `options.Sigv4`
- **Signature**: `ListSignalCatalogs(ListSignalCatalogsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListSignalCatalogsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSignalCatalogsOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListSignalCatalogsOperationRequest.cs` |
| `XAmzTargetListSignalCatalogs` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetListSignalCatalogs.cs` |
| `ListSignalCatalogsError` | `src/AmazonIotFleetwise/Errors/ListSignalCatalogsError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListTagsForResourceOperationRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonIotFleetwise/Errors/ListTagsForResourceError.cs` |

### ListVehicles

- **Auth**: `options.Sigv4`
- **Signature**: `ListVehicles(ListVehiclesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListVehiclesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListVehiclesOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListVehiclesOperationRequest.cs` |
| `XAmzTargetListVehicles` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetListVehicles.cs` |
| `ListVehiclesError` | `src/AmazonIotFleetwise/Errors/ListVehiclesError.cs` |

### ListVehiclesInFleet

- **Auth**: `options.Sigv4`
- **Signature**: `ListVehiclesInFleet(ListVehiclesInFleetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListVehiclesInFleetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListVehiclesInFleetOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/ListVehiclesInFleetOperationRequest.cs` |
| `XAmzTargetListVehiclesInFleet` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetListVehiclesInFleet.cs` |
| `ListVehiclesInFleetError` | `src/AmazonIotFleetwise/Errors/ListVehiclesInFleetError.cs` |

### PutLoggingOptions

- **Auth**: `options.Sigv4`
- **Signature**: `PutLoggingOptions(PutLoggingOptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutLoggingOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutLoggingOptionsOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/PutLoggingOptionsOperationRequest.cs` |
| `XAmzTargetPutLoggingOptions` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetPutLoggingOptions.cs` |
| `PutLoggingOptionsError` | `src/AmazonIotFleetwise/Errors/PutLoggingOptionsError.cs` |

### RegisterAccount

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterAccount(RegisterAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RegisterAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterAccountOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/RegisterAccountOperationRequest.cs` |
| `XAmzTargetRegisterAccount` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetRegisterAccount.cs` |
| `RegisterAccountError` | `src/AmazonIotFleetwise/Errors/RegisterAccountError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonIotFleetwise/Errors/TagResourceError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonIotFleetwise/Errors/UntagResourceError.cs` |

### UpdateCampaign

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCampaign(UpdateCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateCampaignError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCampaignOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/UpdateCampaignOperationRequest.cs` |
| `XAmzTargetUpdateCampaign` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetUpdateCampaign.cs` |
| `UpdateCampaignError` | `src/AmazonIotFleetwise/Errors/UpdateCampaignError.cs` |

### UpdateDecoderManifest

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDecoderManifest(UpdateDecoderManifestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateDecoderManifestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDecoderManifestOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/UpdateDecoderManifestOperationRequest.cs` |
| `XAmzTargetUpdateDecoderManifest` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetUpdateDecoderManifest.cs` |
| `UpdateDecoderManifestError` | `src/AmazonIotFleetwise/Errors/UpdateDecoderManifestError.cs` |

### UpdateFleet

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFleet(UpdateFleetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateFleetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFleetOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/UpdateFleetOperationRequest.cs` |
| `XAmzTargetUpdateFleet` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetUpdateFleet.cs` |
| `UpdateFleetError` | `src/AmazonIotFleetwise/Errors/UpdateFleetError.cs` |

### UpdateModelManifest

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateModelManifest(UpdateModelManifestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateModelManifestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateModelManifestOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/UpdateModelManifestOperationRequest.cs` |
| `XAmzTargetUpdateModelManifest` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetUpdateModelManifest.cs` |
| `UpdateModelManifestError` | `src/AmazonIotFleetwise/Errors/UpdateModelManifestError.cs` |

### UpdateSignalCatalog

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSignalCatalog(UpdateSignalCatalogOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateSignalCatalogError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSignalCatalogOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/UpdateSignalCatalogOperationRequest.cs` |
| `XAmzTargetUpdateSignalCatalog` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetUpdateSignalCatalog.cs` |
| `UpdateSignalCatalogError` | `src/AmazonIotFleetwise/Errors/UpdateSignalCatalogError.cs` |

### UpdateVehicle

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateVehicle(UpdateVehicleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateVehicleApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateVehicleOperationRequest` | `src/AmazonIotFleetwise/Requests/AwsIotFleetwise/UpdateVehicleOperationRequest.cs` |
| `XAmzTargetUpdateVehicle` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetUpdateVehicle.cs` |
| `UpdateVehicleApiError` | `src/AmazonIotFleetwise/Errors/UpdateVehicleApiError.cs` |

