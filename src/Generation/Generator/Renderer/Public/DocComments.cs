using System;
using System.Collections.Generic;
using System.Linq;

namespace Generator.Renderer.Public;

internal static class DocComments
{
    public static string Render(IEnumerable<ParameterToNativeData> parameters)
    {
        return parameters
            .Where(x => !x.IsDestroyNotify)
            .Select(x => x.Parameter)
            .Select(Render)
            .OfType<string>()
            .Join(Environment.NewLine);
    }

    public static string? RenderThrows(GirModel.Callable callable)
    {
        return callable.Throws
            ? "/// <exception cref=\"GLib.GException\">Throws a GException in case of an error.</exception>"
            : null;
    }

    private static string? Render(GirModel.Parameter parameter)
    {
        return parameter switch
        {
            { AnyTypeReferenceOrVarArgs: GirModel.VarArgs } => null, //varargs
            { AnyTypeReferenceOrVarArgs.AsAnyTypeReference.IsArrayTypeReference: true } => null, //array
            { AnyTypeReferenceOrVarArgs.AsAnyTypeReference.AsTypeReference.Type: GirModel.Callback }
                => $"""/// <param name="{Model.Parameter.GetName(parameter)}">A callback. If it raises an exception the application will terminate. To receive this unhandled exception see <see cref="GLib.UnhandledException.SetHandler"/>.</param>""",
            _ => null
        };
    }
}
