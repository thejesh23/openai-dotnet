using Microsoft.TypeSpec.Generator.Customizations;
using System.ClientModel;
using System.ClientModel.Primitives;
using System.Collections.Generic;

namespace OpenAI.Files;

[CodeGenSuppress("InternalAddUploadPartRequest")]
[CodeGenSuppress("ToMultipartFormContent")]
internal partial class InternalAddUploadPartRequest
{
    private protected IDictionary<string, global::System.BinaryData> _additionalBinaryDataProperties;

#pragma warning disable SCME0004
    internal InternalAddUploadPartRequest(FileBinaryContent data)
    {
        Data = data;
    }
#pragma warning restore SCME0004

    internal IDictionary<string, global::System.BinaryData> SerializedAdditionalRawData
    {
        get => _additionalBinaryDataProperties;
        set => _additionalBinaryDataProperties = value;
    }

#pragma warning disable SCME0004
    internal MultiPartFormContent ToMultipartFormContent()
    {
        MultiPartFormContent content = new MultiPartFormContent();

        content.Add("data", Data);

        return content;
    }
#pragma warning restore SCME0004
}