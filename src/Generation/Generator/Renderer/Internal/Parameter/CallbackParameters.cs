using System.Collections.Generic;
using GirModel;

namespace Generator.Renderer.Internal;

internal static class CallbackParameters
{
    private static readonly List<Parameter.ParameterConverter> converters =
    [
        new Parameter.Bitfield(),
        new Parameter.Callback(),
        new Parameter.Class(),
        new Parameter.ClassArray(),
        new Parameter.Enumeration(),
        new Parameter.EnumerationArray(),
        new Parameter.ForeignTypedRecordCallback(),
        new Parameter.GLibByteArray(),
        new Parameter.GLibPointerArrayCallback(),
        new Parameter.Interface(),
        new Parameter.InterfaceArray(),
        new Parameter.OpaqueTypedRecordCallback(),
        new Parameter.OpaqueUntypedRecordCallback(),
        new Parameter.PlatformStringArrayCallback(),
        new Parameter.Pointer(),
        new Parameter.PointerAlias(),
        new Parameter.PointerArray(),
        new Parameter.PointerGLibArray(),
        new Parameter.Long(), //Must be before primitive value type
        new Parameter.UnsignedLong(), //Must be before primitive value type
        new Parameter.CLong(), //Must be before primitive value type
        new Parameter.UnsignedCLong(), //Must be before primitive value type
        new Parameter.PrimitiveValueType(),
        new Parameter.PrimitiveValueTypeAlias(),
        new Parameter.PrimitiveValueTypeArray(),
        new Parameter.PrimitiveValueTypeArrayAlias(),
        new Parameter.PrimitiveValueTypeGLibArray(),
        new Parameter.PrimitiveValueTypeGLibArrayAlias(),
        new Parameter.String(),
        new Parameter.TypedRecordCallback(),
        new Parameter.TypedRecordCallbackAlias(),
        new Parameter.TypedRecordCallbackArray(),
        new Parameter.Union(),
        new Parameter.UnionArray(),
        new Parameter.UnsignedPointer(),
        new Parameter.UntypedRecordCallback(),
        new Parameter.UntypedRecordCallbackArray(),
        new Parameter.Utf8StringArrayCallback(),
        new Parameter.Void()
    ];

    public static string GetDirection(GirModel.Parameter parameter)
    {
        if (parameter.AnyTypeReferenceOrVarArgs is VarArgs)
            throw new System.Exception($"Callback parameter direction \"{parameter.Name}\" of type {parameter.AnyTypeReferenceOrVarArgs} can not be rendered as variadic parameters are not supported");

        foreach (var converter in converters)
            if (converter.Supports(parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference))
                return converter.Convert(parameter).Direction;

        throw new System.Exception($"Internal callback parameter direction \"{parameter.Name}\" of type {parameter.AnyTypeReferenceOrVarArgs} can not be rendered");
    }

    public static string GetNullableTypeName(GirModel.Parameter parameter)
    {
        if (parameter.AnyTypeReferenceOrVarArgs is VarArgs)
            throw new System.Exception($"Callback parameter \"{parameter.Name}\" of type {parameter.AnyTypeReferenceOrVarArgs} can not be rendered as variadic parameters are not supported");

        foreach (var converter in converters)
            if (converter.Supports(parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference))
                return converter.Convert(parameter).NullableTypeName;

        throw new System.Exception($"Internal callback parameter \"{parameter.Name}\" of type {parameter.AnyTypeReferenceOrVarArgs} can not be rendered");
    }

    public static string Render(IEnumerable<GirModel.Parameter> parameters)
    {
        var parameterList = new List<string>();

        foreach (var parameter in parameters)
            parameterList.Add(Render(parameter));

        return parameterList.Join(", ");
    }

    private static string Render(GirModel.Parameter parameter)
    {
        if (parameter.AnyTypeReferenceOrVarArgs is VarArgs)
            throw new System.Exception($"Parameter \"{parameter.Name}\" of type {parameter.AnyTypeReferenceOrVarArgs} can not be rendered as variadic parameters are not supported");

        foreach (var converter in converters)
            if (converter.Supports(parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference))
                return Render(converter.Convert(parameter));

        throw new System.Exception($"Internal parameter \"{parameter.Name}\" of type {parameter.AnyTypeReferenceOrVarArgs} can not be rendered");
    }

    private static string Render(Parameter.RenderableParameter parameter)
        => $@"{parameter.Attribute}{parameter.Direction}{parameter.NullableTypeName} {parameter.Name}";
}
