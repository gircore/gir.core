namespace GirLoader.Output;

public partial class SingleParameter : GirModel.Parameter
{
    string GirModel.Parameter.Name => Name;
    int? GirModel.Parameter.Closure => ClosureIndex;
    int? GirModel.Parameter.Destroy => DestroyIndex;
    bool GirModel.Parameter.IsPointer => AnyTypeReferenceOrVarArgs switch
    {
        AnyTypeReference anyTypeReference => anyTypeReference.CTypeReference?.IsPointer ?? false,
        _ => false
    };
    bool GirModel.Parameter.IsConst => AnyTypeReferenceOrVarArgs switch
    {
        AnyTypeReference anyTypeReference => anyTypeReference.CTypeReference?.IsConst ?? false,
        _ => false
    };
    bool GirModel.Parameter.IsVolatile => AnyTypeReferenceOrVarArgs switch
    {
        AnyTypeReference anyTypeReference => anyTypeReference.CTypeReference?.IsVolatile ?? false,
        _ => false
    };

    GirModel.AnyTypeReferenceOrVarArgs GirModel.Parameter.AnyTypeReferenceOrVarArgs => AnyTypeReferenceOrVarArgs.ToGirModel();
    GirModel.Direction GirModel.Parameter.Direction => Direction.ToGirModel();
    GirModel.Transfer GirModel.Parameter.Transfer => Transfer.ToGirModel();
    GirModel.Scope? GirModel.Parameter.Scope => CallbackScope.ToGirModel();
}
