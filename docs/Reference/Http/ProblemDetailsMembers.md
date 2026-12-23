# ProblemDetailsMembers Class
## Definition
Namespace: [Maple.Results.Http](namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/Http/ProblemDetailsMembers.cs" target="_blank">ProblemDetailsMembers.cs</a>

The member names of the problem details object ([RFC 9457](https://datatracker.ietf.org/doc/html/rfc9457)) that represents an [Error](../Error/Error.md).

```csharp
public static class ProblemDetailsMembers
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → ProblemDetailsMembers

## Remarks
The packages that write and read problem details share these names, so that an `Error` written by one service is read back the same way by another. The format is described in [Problem Details Format](../../problem-details.md).

The top-level members (`Type`, `Title`, `Status`, `Detail`, `Instance`, `Errors` and `DetailTemplated`) are written from the properties and the error details of the error. An extension item can still have a member with one of these names (e.g., a value of the [Metadata](../Metadata/Metadata.md) under the key `type`), as no key is rejected while an error is built: the package that writes the response leaves that member out, whatever its case. See [Metadata](../../problem-details.md#metadata). The names inside an `errors` item or a `detailTemplated` object are free.

## Fields
### Top-level members
| Name            | Value               | Description |
| --------------- | ------------------- | ----------- |
| <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/Http/ProblemDetailsMembers.cs#L36" target="_blank">Type</a> | `"type"` | The [TypeUri](../Error/Error_TypeUri.md) that identifies the problem type (RFC 9457, section 3.1.1). |
| <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/Http/ProblemDetailsMembers.cs#L41" target="_blank">Title</a> | `"title"` | The [Title](../Error/Error_Title.md), a short summary of the problem type (RFC 9457, section 3.1.3). |
| <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/Http/ProblemDetailsMembers.cs#L46" target="_blank">Status</a> | `"status"` | The HTTP status code mapped from the [Category](../Error/Error_Category.md) (RFC 9457, section 3.1.2); the [default mapping](../../problem-details.md#category-and-status) can be customized. |
| <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/Http/ProblemDetailsMembers.cs#L51" target="_blank">Detail</a> | `"detail"` | The [Detail](../Error/Error_Detail.md), an explanation of this occurrence (RFC 9457, section 3.1.4). |
| <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/Http/ProblemDetailsMembers.cs#L56" target="_blank">Instance</a> | `"instance"` | The [InstanceUri](../Error/Error_InstanceUri.md) of this occurrence (RFC 9457, section 3.1.5). |
| <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/Http/ProblemDetailsMembers.cs#L64" target="_blank">Errors</a> | `"errors"` | An array with one object per [ErrorDetail](../ErrorDetail/ErrorDetail.md) (extension member). |
| <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/Http/ProblemDetailsMembers.cs#L72" target="_blank">DetailTemplated</a> | `"detailTemplated"` | The [DetailTemplated](../Error/Error_DetailTemplated.md) object (extension member). |

### Members of an `errors` item
| Name            | Value               | Description |
| --------------- | ------------------- | ----------- |
| <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/Http/ProblemDetailsMembers.cs#L77" target="_blank">ErrorPointer</a> | `"pointer"` | The [PropertyPointer](../ErrorDetail/ErrorDetail_PropertyPointer.md) of the error detail. |
| <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/Http/ProblemDetailsMembers.cs#L82" target="_blank">ErrorDetail</a> | `"detail"` | The [Detail](../ErrorDetail/ErrorDetail_Detail.md) of the error detail. |
| <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/Http/ProblemDetailsMembers.cs#L88" target="_blank">ErrorDetailTemplated</a> | `"detailTemplated"` | The [DetailTemplated](../ErrorDetail/ErrorDetail_DetailTemplated.md) object of the error detail. |

### Members of a templated message
| Name            | Value               | Description |
| --------------- | ------------------- | ----------- |
| <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/Http/ProblemDetailsMembers.cs#L93" target="_blank">TemplateId</a> | `"templateId"` | The [TemplateId](../TemplatedMessage/TemplatedMessage_TemplateId.md). |
| <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/Http/ProblemDetailsMembers.cs#L98" target="_blank">TemplateParams</a> | `"params"` | The [Parameters](../TemplatedMessage/TemplatedMessage_Parameters.md), omitted when there are none. |

## See Also
* [Problem Details Format](../../problem-details.md)
* [Error.Extensions](../Error/Error_Extensions.md)
* [RFC 9457: Problem Details for HTTP APIs](https://datatracker.ietf.org/doc/html/rfc9457)
