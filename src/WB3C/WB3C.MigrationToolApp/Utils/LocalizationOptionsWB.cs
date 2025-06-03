using System.Globalization;

namespace WB3C.MigrationToolApp.Utils
{
    public class LocalizationOptionsWB
    {
        public LocalizationOptionsWB()
        {
            SupportedCultures = new List<CultureInfo>();
        }
        public required List<CultureInfo> SupportedCultures { get; set; }
    }
}
