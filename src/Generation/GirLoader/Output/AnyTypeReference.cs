namespace GirLoader.Output;

public union AnyTypeReference(TypeReference, ArrayTypeReference)
{
    public static AnyTypeReference From(TypeReference typeReference) => typeReference;
    public CTypeReference? CTypeReference => ((TypeIdentifier) Value).CTypeReference;
    public SymbolNameReference? SymbolNameReference => ((TypeIdentifier) Value).SymbolNameReference;

    public TypeReference AsTypeReference => (TypeReference) Value;
    public ArrayTypeReference AsArrayTypeReference => (ArrayTypeReference) Value;

    public GirModel.AnyTypeReference ToGirModel()
    {
        return this switch
        {
            TypeReference a => (GirModel.AnyTypeReference) a,
            ArrayTypeReference a => (GirModel.AnyTypeReference) a,
        };
    }
}
