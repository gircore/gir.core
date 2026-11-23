using System.Collections.Generic;
using GirModel;

namespace Generator.Renderer.Public;

internal static class ParameterRenderer
{
    private static readonly List<Parameter.ParameterConverter> converters =
    [
        new Parameter.Bitfield(),
        new Parameter.Callback(),
        new Parameter.Class(),
        new Parameter.ClassArray(),
        new Parameter.Enumeration(),
        new Parameter.ForeignTypedRecord(),
        new Parameter.ForeignTypedRecordArray(),
        new Parameter.GLibPointerArray(),
        new Parameter.Interface(),
        new Parameter.InterfaceArray(),
        new Parameter.OpaqueTypedRecord(),
        new Parameter.OpaqueTypedRecordArray(),
        new Parameter.OpaqueUntypedRecord(),
        new Parameter.OpaqueUntypedRecordArray(),
        new Parameter.Pointer(),
        new Parameter.PointerAlias(),
        new Parameter.PrimitiveValueType(),
        new Parameter.PrimitiveValueTypeAlias(),
        new Parameter.PrimitiveValueTypeArray(),
        new Parameter.PrimitiveValueTypeArrayAlias(),
        new Parameter.PrimitiveValueTypeGLibArrayAlias(),
        new Parameter.String(),
        new Parameter.StringArray(),
        new Parameter.TypedRecord(),
        new Parameter.TypedRecordArray(),
        new Parameter.Union(),
        new Parameter.UntypedRecord(),
        new Parameter.UntypedRecordArray(),
        new Parameter.Void()
    ];

    public static ParameterTypeData Render(GirModel.Parameter parameter)
    {
        if (parameter.AnyTypeReferenceOrVarArgs is VarArgs)
            throw new System.Exception($"Public parameter \"{parameter.Name}\" of type {parameter.AnyTypeReferenceOrVarArgs} can not be rendered as variadic parameters are not supported");

        foreach (var converter in converters)
            if (converter.Supports(parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference))
                return converter.Create(parameter);

        throw new System.Exception($"Public parameter \"{parameter.Name}\" of type {parameter.AnyTypeReferenceOrVarArgs} can not be rendered");
    }
}
