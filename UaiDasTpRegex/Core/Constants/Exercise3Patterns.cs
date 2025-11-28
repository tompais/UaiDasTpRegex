namespace UaiDasTpRegex.Core.Constants;

public static class Exercise3Patterns
{
    public const string NameAndLastName = @"^(?<nombre>[A-Z][a-z]+)\s(?<apellido>[A-Z][a-z]+)$";
    public const string ShoppingList = @"^\s*(?<Producto>\w+)\s*\:\s*(?<Cantidad>\d+)\s*$";
}
