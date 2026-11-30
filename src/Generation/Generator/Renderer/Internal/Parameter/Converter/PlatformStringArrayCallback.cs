namespace Generator.Renderer.Internal.Parameter;

internal class PlatformStringArrayCallback : ParameterConverter
{
    public bool Supports(GirModel.AnyTypeReference anyTypeReference)
    {
        return anyTypeReference.ReferencesArray<GirModel.PlatformString>();
    }

    public RenderableParameter Convert(GirModel.Parameter parameter)
    {
        return new RenderableParameter(
            Attribute: GetAttribute(parameter),
            Direction: string.Empty,
            NullableTypeName: GetNullableTypeName(parameter),
            Name: Model.Parameter.GetName(parameter)
        );
    }

    private static string GetNullableTypeName(GirModel.Parameter parameter)
    {
        return parameter switch
        {
            // Arrays of string which do not transfer ownership and have no length index can not be marshalled automatically
            { Transfer: GirModel.Transfer.None, AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsArrayTypeReference.Length: null } => Model.Type.Pointer,
            _ => Model.ArrayType.GetName(parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsArrayTypeReference)
        };
    }

    private static string GetAttribute(GirModel.Parameter parameter)
    {
        return parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsArrayTypeReference.Length switch
        {
            null => string.Empty,
            { } l => MarshalAs.UnmanagedLpArray(sizeParamIndex: l)
        };
    }
}
