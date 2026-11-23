namespace GirLoader.Output;

public union AnyTypeReferenceOrVarArgs(AnyTypeReference, VarArgs)
{
    public AnyTypeReference AsAnyTypeReference()
    {
        return (AnyTypeReference) Value;
    }

    public GirModel.AnyTypeReferenceOrVarArgs ToGirModel()
    {
        return this switch
        {
            AnyTypeReference anyTypeReference => anyTypeReference.ToGirModel(),
            VarArgs varArgs => varArgs,
        };
    }
}
