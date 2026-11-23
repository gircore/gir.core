using System;
using System.Collections.Generic;
using System.Linq;

namespace Generator.Renderer.Public.ParameterToNativeExpressions;

internal class PlatformStringArray : ToNativeParameterConverter
{
    public bool Supports(GirModel.AnyTypeReference anyTypeReference)
        => anyTypeReference.ReferencesArray<GirModel.PlatformString>();

    public void Initialize(ParameterToNativeData parameter, IEnumerable<ParameterToNativeData> allParameters)
    {
        var arrayTypeReference = parameter.Parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsArrayTypeReference;

        if (arrayTypeReference.IsZeroTerminated)
            NullTerminatedArray(parameter);
        else if (arrayTypeReference.Length is not null)
            SizeBasedArray(parameter, allParameters);
        else
            throw new Exception("Unknown kind of array");
    }

    private static void NullTerminatedArray(ParameterToNativeData parameter)
    {
        switch (parameter.Parameter.Direction)
        {
            case GirModel.Direction.In:
                NullTerminatedArrayIn(parameter);
                break;
            case GirModel.Direction.Out:
                NullTerminatedArrayOut(parameter);
                break;
            default:
                throw new Exception($"Unsupported direction {parameter.Parameter.Direction} for platform string array.");
        }
    }

    private static void NullTerminatedArrayIn(ParameterToNativeData parameter)
    {
        var signatureName = Model.Parameter.GetName(parameter.Parameter);
        var nativeVariableName = signatureName + "Native";

        var createExpression = parameter.Parameter switch
        {
            { Transfer: GirModel.Transfer.Full } => $"{Model.PlatformStringArray.NullTerminated.GetInternalUnownedHandleName()}.Create({signatureName})",
            { Transfer: GirModel.Transfer.None } => $"{Model.PlatformStringArray.NullTerminated.GetInternalOwnedHandleName()}.Create({signatureName})",
            _ => throw new Exception("Unknown transfer type for parameter with a null terminated platform string array")
        };

        if (parameter.Parameter.Nullable)
            createExpression = $"{signatureName}  is null ? {Model.PlatformStringArray.NullTerminated.GetInternalUnownedHandleName()}.NullHandle : {createExpression}";

        var expressionType = parameter.Parameter switch
        {
            { Transfer: GirModel.Transfer.Full } => Model.PlatformStringArray.NullTerminated.GetInternalUnownedHandleName(),
            { Transfer: GirModel.Transfer.None } => Model.PlatformStringArray.NullTerminated.GetInternalHandleName(),
            _ => throw new Exception("Unknown transfer type for parameter with a null terminated input platform string array")
        };

        parameter.SetSignatureName(() => signatureName);
        parameter.SetCallName(() => nativeVariableName);
        parameter.SetExpression(() => $"{expressionType} {nativeVariableName} = {createExpression};");
    }

    private static void NullTerminatedArrayOut(ParameterToNativeData parameter)
    {
        var signatureName = Model.Parameter.GetName(parameter.Parameter);
        var nativeVariableName = signatureName + "Native";

        var createExpression = parameter.Parameter switch
        {
            { Transfer: GirModel.Transfer.Full } => $"{nativeVariableName}.ConvertToStringArray()",
            { Transfer: GirModel.Transfer.None } => $"{nativeVariableName}.ConvertToStringArray()",
            { Transfer: GirModel.Transfer.Container } => $"{nativeVariableName}.ConvertToStringArray()",
            _ => throw new Exception("Unknown transfer type for parameter with a null terminated output platform string array")
        };

        if (!parameter.Parameter.Nullable)
            createExpression += " ?? throw new System.Exception(\"Unexpected null value\")";

        parameter.SetSignatureName(() => signatureName);
        parameter.SetCallName(() => $"out var {nativeVariableName}");
        parameter.SetPostCallExpression(() => $"{signatureName} = {createExpression};");
    }

    private static void SizeBasedArray(ParameterToNativeData parameter, IEnumerable<ParameterToNativeData> allParameters)
    {
        switch (parameter.Parameter.Direction)
        {
            case GirModel.Direction.In:
                SizeBasedArrayIn(parameter, allParameters);
                break;
            case GirModel.Direction.Out:
                SizeBasedArrayOut(parameter, allParameters);
                break;
            case GirModel.Direction.InOut:
                SizeBasedArrayInOut(parameter, allParameters);
                break;
            default:
                throw new Exception($"Unsupported direction {parameter.Parameter.Direction} for platform string array.");
        }
    }

    private static void SizeBasedArrayIn(ParameterToNativeData parameter, IEnumerable<ParameterToNativeData> allParameters)
    {
        var signatureName = Model.Parameter.GetName(parameter.Parameter);
        var nativeVariableName = signatureName + "Native";

        var createExpression = parameter.Parameter switch
        {
            { Transfer: GirModel.Transfer.Full } => $"{Model.PlatformStringArray.Sized.GetInternalUnownedHandleName()}.Create({signatureName})",
            { Transfer: GirModel.Transfer.None } => $"{Model.PlatformStringArray.Sized.GetInternalOwnedHandleName()}.Create({signatureName})",
            _ => throw new Exception("Unknown transfer type for parameter with sized in platform string array")
        };

        if (parameter.Parameter.Nullable)
            createExpression = $"{signatureName}  is null ? (({Model.PlatformStringArray.Sized.GetInternalHandleName()}){Model.PlatformStringArray.Sized.GetInternalUnownedHandleName()}.NullHandle) : {createExpression}";

        parameter.SetSignatureName(() => signatureName);
        parameter.SetCallName(() => nativeVariableName);
        parameter.SetExpression(() => $"var {nativeVariableName} = {createExpression};");

        var lengthIndex = parameter.Parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsArrayTypeReference.Length ?? throw new Exception("Length missing");
        var lengthParameter = allParameters.ElementAt(lengthIndex);
        var lengthParameterType = Model.Type.GetName(lengthParameter.Parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsTypeReference.Type);
        lengthParameter.IsArrayLengthParameter = true;
        lengthParameter.SetCallName(() => $"({lengthParameterType}) {nativeVariableName}.Size");
    }

    private static void SizeBasedArrayOut(ParameterToNativeData parameter, IEnumerable<ParameterToNativeData> allParameters)
    {
        var signatureName = Model.Parameter.GetName(parameter.Parameter);
        var nativeVariableName = signatureName + "Native";

        parameter.SetSignatureName(() => signatureName);
        parameter.SetCallName(() => $"out var {nativeVariableName}");
        parameter.SetPostCallExpression(() => parameter.Parameter.Nullable switch
        {
            true => $"{signatureName} = {nativeVariableName}.ConvertToStringArray();",
            false => $"""{signatureName} = {nativeVariableName}.ConvertToStringArray() ?? throw new NullReferenceException("Unexpected null value");"""
        });

        var lengthIndex = parameter.Parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsArrayTypeReference.Length ?? throw new Exception("Length missing");
        var lengthParameter = allParameters.ElementAt(lengthIndex);

        lengthParameter.IsArrayLengthParameter = true;
        lengthParameter.SetCallName(() => $"out var {lengthParameter.Parameter.Name}");
        lengthParameter.SetPostCallExpression(() => $"{nativeVariableName}.Size = (int) {lengthParameter.Parameter.Name};");
    }

    private static void SizeBasedArrayInOut(ParameterToNativeData parameter, IEnumerable<ParameterToNativeData> allParameters)
    {
        if (parameter.Parameter.Transfer != GirModel.Transfer.Full)
            throw new Exception("Only full transfer supported for inout sized platform string arrays");

        var signatureName = Model.Parameter.GetName(parameter.Parameter);
        var nativeVariableName = signatureName + "Native";

        parameter.SetSignatureName(() => signatureName);
        parameter.SetCallName(() => $"ref {nativeVariableName}");
        parameter.SetExpression(() => parameter.Parameter.Nullable switch
        {
            false => $"var {nativeVariableName} = {Model.PlatformStringArray.Sized.GetInternalOwnedHandleName()}.Create({signatureName});",
            true => $"var {nativeVariableName} = {Model.PlatformStringArray.Sized.GetInternalOwnedHandleName()}.Create({signatureName} ?? Array.Empty<string>());"
        });
        parameter.SetPostCallExpression(() => parameter.Parameter.Nullable switch
        {
            false => $"{signatureName} = {nativeVariableName}.ConvertToStringArray() ?? global::System.Array.Empty<string>();",
            true => $"{signatureName} = {nativeVariableName}.ConvertToStringArray();"
        });

        var lengthIndex = parameter.Parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsArrayTypeReference.Length ?? throw new Exception("Length missing");
        var lengthParameter = allParameters.ElementAt(lengthIndex);

        lengthParameter.IsArrayLengthParameter = true;
        var lengthParameterType = Model.Type.GetName(lengthParameter.Parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsTypeReference.Type);
        lengthParameter.SetExpression(() => parameter.Parameter.Nullable switch
        {
            false => $"{lengthParameterType} counterNative = ({lengthParameterType}){signatureName}.Length;",
            true => $"{lengthParameterType} counterNative = ({lengthParameterType}?){signatureName}?.Length ?? 0;"
        });
        lengthParameter.SetCallName(() => "ref counterNative");
        lengthParameter.SetPostCallExpression(() => $"{nativeVariableName}.Size = counterNative;");
    }
}
