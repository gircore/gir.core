using System;
using System.Collections.Generic;
using System.Linq;

namespace Generator.Renderer.Public.ParameterToNativeExpressions;

internal class UntypedRecordArray : ToNativeParameterConverter
{
    public bool Supports(GirModel.AnyTypeReference anyTypeReference)
        => anyTypeReference.ReferencesArray<GirModel.Record>(out var record) && Model.Record.IsUntyped(record);

    public void Initialize(ParameterToNativeData parameterData, IEnumerable<ParameterToNativeData> parameters)
    {
        switch (parameterData.Parameter)
        {
            case { Direction: GirModel.Direction.In }
                when parameterData.Parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsArrayTypeReference.Length is not null:
                Span(parameterData, parameters);
                break;
            case { Direction: GirModel.Direction.In }:
                Ref(parameterData);
                break;
            default:
                throw new Exception($"{parameterData.Parameter}: This kind of untyped record array is not yet supported");
        }
    }

    private static void Ref(ParameterToNativeData parameter)
    {
        var parameterName = Model.Parameter.GetName(parameter.Parameter);
        parameter.SetSignatureName(() => parameterName);
        parameter.SetCallName(() => $"ref {parameterName}");

        //TODO
        throw new Exception("Test missing for untyped record array passed in via a ref");
    }

    private static void Span(ParameterToNativeData parameter, IEnumerable<ParameterToNativeData> allParameters)
    {
        if (parameter.Parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsArrayTypeReference.IsPointer)
            PointerArray(parameter, allParameters);
        else
            StructArray(parameter, allParameters);
    }

    private static void PointerArray(ParameterToNativeData parameter, IEnumerable<ParameterToNativeData> allParameters)
    {
        var parameterName = Model.Parameter.GetName(parameter.Parameter);
        var nativeVariableName = parameterName + "Native";

        parameter.SetSignatureName(() => parameterName);
        parameter.SetCallName(() => $"ref MemoryMarshal.GetReference({nativeVariableName})");

        var nullable = parameter.Parameter.Nullable
            ? $"{parameterName} is null ? null : "
            : string.Empty;

        parameter.SetExpression(() => $"var {nativeVariableName} = new Span<IntPtr>({nullable}{parameterName}" +
                                      $".Select(record => record.Handle.DangerousGetHandle()).ToArray());");

        var lengthIndex = parameter.Parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsArrayTypeReference.Length ?? throw new Exception("Length missing");
        var lengthParameter = allParameters.ElementAt(lengthIndex);
        var lengthParameterType = Model.Type.GetName(lengthParameter.Parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsTypeReference.Type);

        switch (lengthParameter.Parameter.Direction)
        {
            case GirModel.Direction.In:
                lengthParameter.IsArrayLengthParameter = true;
                lengthParameter.SetCallName(() => parameter.Parameter.Nullable
                    ? $"({lengthParameterType}) ({parameterName}?.Length ?? 0)"
                    : $"({lengthParameterType}) {parameterName}.Length"
                );
                break;
            default:
                throw new Exception("Unknown direction for length parameter in untyped record array");
        }
    }

    private static void StructArray(ParameterToNativeData parameter, IEnumerable<ParameterToNativeData> allParameters)
    {
        if (parameter.Parameter.Transfer == GirModel.Transfer.Container || parameter.Parameter.Transfer == GirModel.Transfer.Full)
            throw new Exception("Can't transfer ownership to native code for typed record");

        var record = (GirModel.Record) parameter.Parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsArrayTypeReference.AnyTypeReference.AsTypeReference.Type;
        var parameterName = Model.Parameter.GetName(parameter.Parameter);
        var nativeVariableName = parameterName + "Native";

        parameter.SetSignatureName(() => parameterName);
        parameter.SetCallName(() => nativeVariableName);

        var nullable = parameter.Parameter.Nullable
            ? $"{parameterName} is null ? ({Model.UntypedRecord.GetFullyQuallifiedArrayHandle(record)}){Model.UntypedRecord.GetFullyQuallifiedArrayNullHandle(record)} : "
            : string.Empty;

        parameter.SetExpression(() => $"var {nativeVariableName} = {nullable} {Model.UntypedRecord.GetFullyQuallifiedArrayOwnedHandle(record)}.Create({parameterName});");

        var lengthIndex = parameter.Parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsArrayTypeReference.Length ?? throw new Exception("Length missing");
        var lengthParameter = allParameters.ElementAt(lengthIndex);
        var lengthParameterType = Model.Type.GetName(lengthParameter.Parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsTypeReference.Type);

        switch (lengthParameter.Parameter.Direction)
        {
            case GirModel.Direction.In:
                lengthParameter.IsArrayLengthParameter = true;
                lengthParameter.SetCallName(() => parameter.Parameter.Nullable
                    ? $"({lengthParameterType}) ({parameterName}?.Length ?? 0)"
                    : $"({lengthParameterType}) {parameterName}.Length"
                );
                break;
            default:
                throw new Exception("Unknown direction for length parameter in typed record array");
        }
    }
}
