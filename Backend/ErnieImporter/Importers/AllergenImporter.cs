using ErnieImporter.Core;

namespace ErnieImporter.Importers;

internal static class AllergenImporter
{
    public static DatabaseWork Prepare(ImportOptions options) =>
        LabelImport.Prepare(options, LabelKind.Allergen);
}
