using System;
using System.Collections.Generic;
using System.Linq;

namespace Generator.Renderer.Public.Signals;

public class InterfaceArray : SignalArgsParameterConverter
{
    public bool Supports(GirModel.AnyTypeReference anyTypeReference)
    {
        return anyTypeReference.ReferencesArray<GirModel.Interface>();
    }

    public void Initialize(SignalArgsParameterData parameter, int index, IEnumerable<SignalArgsParameterData> parameters)
    {
        if (parameter.Parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsArrayTypeReference.Length is not null)
            LengthBased(parameter, index, parameters);
        else
            throw new NotImplementedException("Class Arrays without a length are not supported as SignalArgs");
    }

    private static void LengthBased(SignalArgsParameterData parameter, int index, IEnumerable<SignalArgsParameterData> parameters)
    {
        var arrayTypeReference = parameter.Parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsArrayTypeReference;

        if (arrayTypeReference.IsPointer)
            throw new NotImplementedException($"{parameter.Parameter.AnyTypeReferenceOrVarArgs}: Pointed class array can not yet be converted to signal args.");

        var parameterName = Model.Parameter.GetName(parameter.Parameter).ToPascalCase();
        var parameterInterface = (GirModel.Interface) arrayTypeReference.AnyTypeReference.AsTypeReference.Type;
        var parameterTypeName = Model.Interface.GetFullyQualifiedPublicName(parameterInterface);
        var parameterTypeFallbackName = Model.Interface.GetFullyQualifiedImplementationName(parameterInterface);
        var parameterHelperVariable = $"_{parameterName.ToCamelCase()}";

        var lengthParameter = parameters.ElementAt(arrayTypeReference.Length ?? throw new Exception("Length missing)"));
        lengthParameter.IsArrayLengthParameter = true;

        var lengthParameterTypeData = ParameterRenderer.Render(lengthParameter.Parameter);
        var getLength = $"Extract<{lengthParameterTypeData.NullableTypeName}>(Args[{arrayTypeReference.Length + 1}])";

        parameter.SetExpression(() => $"""
                                       private {parameterTypeName}[]? {parameterHelperVariable};
                                       public {parameterTypeName}[] {parameterName} => {parameterHelperVariable} ??= ExtractArray<{parameterTypeFallbackName}>(Args[{index}], {getLength});
                                       """);
    }
}
