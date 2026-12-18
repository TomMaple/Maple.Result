# Maple.Results Namespace
Provides records and interfaces with the types to use as a returned value of an operation—that can be either successful (with a value or without) or failure (with an error).

## Records
| Name | Description |
| ---- | ----------- |
| [Error](Error/Error.md) | Represents the error of the failed operation. |
| [ErrorDetail](ErrorDetail/ErrorDetail.md) | Represents one (of possibly many) problem details providing additional information about an error. |
| [ErrorUri](ErrorUri/ErrorUri.md) | Represents a URI used to identify the type or instance of an error. |
| [Result](Result/Result.md) | Represents the result of an operation without a value that can either be successful or failed. |
| [Result&lt;T&gt;](ResultT/ResultT.md) | Represents the result of an operation with a value that can either be successful (with the value) or failed (with an error). |
| [TemplatedMessage](TemplatedMessage/TemplatedMessage.md) | Represents a message template with parameters to be used for rendering a localized message. |

## Classes
| Name | Description |
| ---- | ----------- |
| [ErrorBuilder](ErrorBuilder/ErrorBuilder.md) | A mutable builder of an immutable [Error](Error/Error.md), for assembling an error step by step. |
| [ErrorExtensionCollection](ErrorExtensionCollection/ErrorExtensionCollection.md) | The extension items of an [Error](Error/Error.md): at most one item of a type, in the order in which they were added. |
| [ErrorExtensionEntry](ErrorExtensionEntry/ErrorExtensionEntry.md) | An entry of an [ErrorExtensionCollection](ErrorExtensionCollection/ErrorExtensionCollection.md): an extension item with the name of its type and its written value. |
| [ResultConfiguration](ResultConfiguration/ResultConfiguration.md) | Global settings of the library, e.g., the default context of the asynchronous extension methods. |

## Interfaces
| Name | Description |
| ---- | ----------- |
| [IErrorExtension](IErrorExtension/IErrorExtension.md) | An extension item of an [Error](Error/Error.md): data of a type of its own that the error carries. |
| [IErrorExtension&lt;TSelf&gt;](IErrorExtensionT/IErrorExtensionT.md) | An extension item of the type `TSelf`, which can be read back from its written value. |
| [IJsonErrorExtension&lt;TSelf&gt;](IJsonErrorExtensionT/IJsonErrorExtensionT.md) | An extension item of the type `TSelf` whose written value is its JSON. |
| [IOperationResult](IOperationResult/IOperationResult.md) | Represents the result of an operation (with or without a value) that can either be successful or failed. |
| [IPublicErrorExtension](IPublicErrorExtension/IPublicErrorExtension.md) | An extension item that a response may carry: it gives the members that are written for it. |
| [IPublicErrorExtension&lt;TSelf&gt;](IPublicErrorExtensionT/IPublicErrorExtensionT.md) | An extension item of the type `TSelf` that a response may carry, which can be read back from its members. |
| [IPublicJsonErrorExtension&lt;TSelf&gt;](IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md) | An extension item of the type `TSelf` that a response may carry as one member, whose value is its JSON. |

## Enums
| Name | Description |
| ---- | ----------- |
| [ErrorCategory](ErrorCategory.md) | Specifies the category of the error that occurred during an operation. |

## See Also
* [Maple.Results.Extensions namespace](Extensions/namespace.md)
* [Maple.Results.Http namespace](Http/namespace.md)
