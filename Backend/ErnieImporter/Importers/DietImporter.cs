using ErnieImporter.Core;

namespace ErnieImporter.Importers;

internal static class DietImporter
{
    public static DatabaseWork Prepare(ImportOptions options) =>
        LabelImport.Prepare(options, LabelKind.Diet);
}
