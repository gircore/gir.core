using System;
using System.Collections.Generic;
using System.Linq;
using GirModel;

namespace Generator.Renderer.Internal;

internal static class ParameterToManagedExpression
{
    private static readonly List<ParameterToManagedExpressions.ToManagedParameterConverter> Converter =
    [
        new ParameterToManagedExpressions.Bitfield(),
        new ParameterToManagedExpressions.Callback(),
        new ParameterToManagedExpressions.Class(),
        new ParameterToManagedExpressions.Enumeration(),
        new ParameterToManagedExpressions.ForeignTypedRecord(),
        new ParameterToManagedExpressions.Interface(),
        new ParameterToManagedExpressions.OpaqueTypedRecord(),
        new ParameterToManagedExpressions.OpaqueUntypedRecord(),
        new ParameterToManagedExpressions.PlatformStringArray(),
        new ParameterToManagedExpressions.Pointer(),
        new ParameterToManagedExpressions.PointerAlias(),
        new ParameterToManagedExpressions.Long(), //Must be before primitive value type
        new ParameterToManagedExpressions.UnsignedLong(), //Must be before primitive value type
        new ParameterToManagedExpressions.CLong(), //Must be before primitive value type
        new ParameterToManagedExpressions.UnsignedCLong(), //Must be before primitive value type
        new ParameterToManagedExpressions.PrimitiveValueType(),
        new ParameterToManagedExpressions.PrimitiveValueTypeAlias(),
        new ParameterToManagedExpressions.PrimitiveValueTypeArray(),
        new ParameterToManagedExpressions.PrimitiveValueTypeArrayAlias(),
        new ParameterToManagedExpressions.String(),
        new ParameterToManagedExpressions.TypedRecord(),
        new ParameterToManagedExpressions.TypedRecordArray(),
        new ParameterToManagedExpressions.UntypedRecord(),
        new ParameterToManagedExpressions.UntypedRecordArray(),
        new ParameterToManagedExpressions.Utf8StringArray()
    ];

    public static IReadOnlyList<ParameterToManagedData> Initialize(IEnumerable<GirModel.Parameter> parameters)
    {
        var parameterToManagedDatas = new List<ParameterToManagedData>(parameters.Select(x => new ParameterToManagedData(x)));

        foreach (var parameter in parameterToManagedDatas)
        {
            var converterFound = false;

            foreach (var converter in Converter)
            {
                if (parameter.Parameter.AnyTypeReferenceOrVarArgs is VarArgs)
                    throw new Exception("Can't convert to managed: Variadic parameters are not yet supported");

                if (converter.Supports(parameter.Parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference))
                {
                    converter.Initialize(parameter, parameterToManagedDatas);
                    converterFound = true;
                    break;
                }
            }

            if (!converterFound)
                throw new NotImplementedException($"Missing converter to convert from parameter {parameter.Parameter} ({parameter.Parameter.AnyTypeReferenceOrVarArgs}) to managed");
        }

        return parameterToManagedDatas;
    }
}
