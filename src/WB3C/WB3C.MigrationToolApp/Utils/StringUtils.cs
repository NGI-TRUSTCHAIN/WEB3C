namespace WB3C.MigrationToolApp.Utils
{
    public static class StringUtils
    {
        public static string ToCapitalized(this string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            return char.ToUpper(input[0]) + input[1..].ToLower();
        }
    }
}
