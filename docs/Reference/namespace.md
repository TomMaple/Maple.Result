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
| [ErrorDetails](ErrorDetails/ErrorDetails.md) | The error details of an [Error](Error/Error.md): the occurrences of the error, e.g., one for each property that failed a validation. |
| [ErrorDetailsExtensions](ErrorDetailsExtensions/ErrorDetailsExtensions.md) | Extension methods of [Error](Error/Error.md) and [ErrorBuilder](ErrorBuilder/ErrorBuilder.md) that read and change the error details of an error. |
| [ErrorExtensionCollection](ErrorExtensionCollection/ErrorExtensionCollection.md) | The extension items of an [Error](Error/Error.md): at most one item of a type, in the order in which they were added. |
| [ErrorExtensionEntry](ErrorExtensionEntry/ErrorExtensionEntry.md) | An entry of an [ErrorExtensionCollection](ErrorExtensionCollection/ErrorExtensionCollection.md): an extension item with the name of its type and its written value. |
| [InternalMetadata](InternalMetadata/InternalMetadata.md) | The internal metadata of an [Error](Error/Error.md): values under keys of the application, for its own code and its logs, that never reach a response. |
| [InternalMetadataExtensions](InternalMetadataExtensions/InternalMetadataExtensions.md) | Extension methods of [Error](Error/Error.md) and [ErrorBuilder](ErrorBuilder/ErrorBuilder.md) that read and change the internal metadata of an error. |
| [Metadata](Metadata/Metadata.md) | The metadata of an [Error](Error/Error.md): values under keys of the application that are part of the response that tells a client about the error. |
| [MetadataExtensions](MetadataExtensions/MetadataExtensions.md) | Extension methods of [Error](Error/Error.md) and [ErrorBuilder](ErrorBuilder/ErrorBuilder.md) that read and change the metadata of an error. |
| [ResultConfiguration](ResultConfiguration/ResultConfiguration.md) | Global settings of the library, e.g., the default context of the asynchronous extension methods. |

## Structs
| Name | Description |
| ---- | ----------- |
| [MetadataValue](MetadataValue/MetadataValue.md) | A value of the [Metadata](Metadata/Metadata.md) or the [InternalMetadata](InternalMetadata/InternalMetadata.md) of an error: nothing, a boolean, a number, a text, a list of values, or an object with named values. |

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
| [MetadataValueKind](MetadataValueKind.md) | Specifies what a [MetadataValue](MetadataValue/MetadataValue.md) holds. |

## See Also
* [Maple.Results.Extensions namespace](Extensions/namespace.md)
* [Maple.Results.Http namespace](Http/namespace.md)
