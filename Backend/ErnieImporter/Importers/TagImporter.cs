using ErnieImporter.Core;

namespace ErnieImporter.Importers;

internal static class TagImporter
{
    public static DatabaseWork Prepare(ImportOptions options) =>
        LabelImport.Prepare(options, LabelKind.Tag);
}
