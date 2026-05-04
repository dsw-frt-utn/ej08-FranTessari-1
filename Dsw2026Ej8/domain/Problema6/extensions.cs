public static class Extensions
{
    public static string ToProductCode(this string code)
    {
        if (code == null)
            return "SIN-CODIGO";

        return code
            .Trim()                // elimina espacios inicio/fin
            .ToUpper()            // mayúsculas
            .Replace(" ", "-");   // espacios → guiones
    }
}