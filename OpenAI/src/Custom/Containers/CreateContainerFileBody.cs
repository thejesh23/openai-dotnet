using Microsoft.TypeSpec.Generator.Customizations;
using System.Collections.Generic;

namespace OpenAI.Containers;

// CUSTOM: Renamed.
[CodeGenType("CreateContainerFileBody")]
public partial class CreateContainerFileBody
{
	private protected IDictionary<string, global::System.BinaryData> _additionalBinaryDataProperties;

	internal IDictionary<string, global::System.BinaryData> SerializedAdditionalRawData
	{
		get => _additionalBinaryDataProperties;
		set => _additionalBinaryDataProperties = value;
	}
}
