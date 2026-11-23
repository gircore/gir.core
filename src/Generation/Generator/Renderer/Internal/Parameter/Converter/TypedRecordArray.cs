using System;

namespace Generator.Renderer.Internal.Parameter;

internal class TypedRecordArray : ParameterConverter
{
    public bool Supports(GirModel.AnyTypeReference anyTypeReference)
    {
        return anyTypeReference.ReferencesArray<GirModel.Record>(out var record) && Model.Record.IsTyped(record);
    }

    public RenderableParameter Convert(GirModel.Parameter parameter)
    {
        if (parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsArrayTypeReference.IsPointer)
            return PointerArray(parameter);

        return StructArray(parameter);
    }

    private static RenderableParameter PointerArray(GirModel.Parameter parameter)
    {
        return new RenderableParameter(
            Attribute: string.Empty,
            Direction: string.Empty,
            NullableTypeName: $"ref {Model.Type.Pointer}",
            Name: Model.Parameter.GetName(parameter)
        );
    }

    private static RenderableParameter StructArray(GirModel.Parameter parameter)
    {
        var record = (GirModel.Record) parameter.AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsArrayTypeReference.AnyTypeReference.AsTypeReference.Type;

        return new RenderableParameter(
            Attribute: string.Empty,
            Direction: string.Empty,
            NullableTypeName: Model.TypedRecord.GetFullyQuallifiedArrayHandle(record),
            Name: Model.Parameter.GetName(parameter)
        );
    }
}
