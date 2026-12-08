<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonIotFleetwise/Api/Operations.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetEncryptionConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetEncryptionConfiguration(GetEncryptionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetEncryptionConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEncryptionConfigurationRequest` | `src/AmazonIotFleetwise/Requests/Operations/GetEncryptionConfigurationRequest.cs` |
| `XAmzTargetAwsIoTFleetWiseOperationsApi` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetAwsIoTFleetWiseOperationsApi.cs` |
| `GetEncryptionConfigurationError` | `src/AmazonIotFleetwise/Errors/GetEncryptionConfigurationError.cs` |

### PutEncryptionConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `PutEncryptionConfiguration(PutEncryptionConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutEncryptionConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutEncryptionConfigurationOperationRequest` | `src/AmazonIotFleetwise/Requests/Operations/PutEncryptionConfigurationOperationRequest.cs` |
| `XAmzTargetPutEncryptionConfiguration` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetPutEncryptionConfiguration.cs` |
| `PutEncryptionConfigurationError` | `src/AmazonIotFleetwise/Errors/PutEncryptionConfigurationError.cs` |

