<!-- Generated file — do not edit; regenerated with the SDK. -->

# StateTemplate — operations

Accessor: `client.StateTemplate` · Source: `src/AmazonIotFleetwise/Api/StateTemplate.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateStateTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `CreateStateTemplate(CreateStateTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateStateTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStateTemplateOperationRequest` | `src/AmazonIotFleetwise/Requests/StateTemplate/CreateStateTemplateOperationRequest.cs` |
| `XAmzTargetAwsIoTFleetWiseStateTemplateApi` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetAwsIoTFleetWiseStateTemplateApi.cs` |
| `CreateStateTemplateError` | `src/AmazonIotFleetwise/Errors/CreateStateTemplateError.cs` |

### DeleteStateTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteStateTemplate(DeleteStateTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteStateTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteStateTemplateOperationRequest` | `src/AmazonIotFleetwise/Requests/StateTemplate/DeleteStateTemplateOperationRequest.cs` |
| `XAmzTargetDeleteStateTemplate` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetDeleteStateTemplate.cs` |
| `DeleteStateTemplateError` | `src/AmazonIotFleetwise/Errors/DeleteStateTemplateError.cs` |

### GetStateTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `GetStateTemplate(GetStateTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetStateTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStateTemplateOperationRequest` | `src/AmazonIotFleetwise/Requests/StateTemplate/GetStateTemplateOperationRequest.cs` |
| `XAmzTargetGetStateTemplate` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetGetStateTemplate.cs` |
| `GetStateTemplateError` | `src/AmazonIotFleetwise/Errors/GetStateTemplateError.cs` |

### ListStateTemplates

- **Auth**: `options.Sigv4`
- **Signature**: `ListStateTemplates(ListStateTemplatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListStateTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStateTemplatesOperationRequest` | `src/AmazonIotFleetwise/Requests/StateTemplate/ListStateTemplatesOperationRequest.cs` |
| `XAmzTargetListStateTemplates` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetListStateTemplates.cs` |
| `ListStateTemplatesError` | `src/AmazonIotFleetwise/Errors/ListStateTemplatesError.cs` |

### UpdateStateTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateStateTemplate(UpdateStateTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateStateTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateStateTemplateOperationRequest` | `src/AmazonIotFleetwise/Requests/StateTemplate/UpdateStateTemplateOperationRequest.cs` |
| `XAmzTargetUpdateStateTemplate` | `src/AmazonIotFleetwise/Models/Enums/XAmzTargetUpdateStateTemplate.cs` |
| `UpdateStateTemplateError` | `src/AmazonIotFleetwise/Errors/UpdateStateTemplateError.cs` |

