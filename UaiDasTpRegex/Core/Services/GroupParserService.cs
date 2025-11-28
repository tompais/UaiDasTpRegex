using System.Text.RegularExpressions;
using UaiDasTpRegex.Core.Models;

namespace UaiDasTpRegex.Core.Services;

public interface IGroupParserService
{
    NameValidationResult ValidateNameAndLastName(string pattern, string input);
    IEnumerable<ShoppingItem> ParseShoppingList(string pattern, string input);
}

public sealed class GroupParserService : IGroupParserService
{
    public NameValidationResult ValidateNameAndLastName(string pattern, string input)
    {
        NameValidationResult result;

        if (string.IsNullOrWhiteSpace(input) || string.IsNullOrWhiteSpace(pattern))
        {
            result = new NameValidationResult(false, string.Empty, string.Empty);
        }
        else
        {
            var match = Regex.Match(input, pattern);

            if (match.Success)
            {
                var firstName = match.Groups["nombre"].Value;
                var lastName = match.Groups["apellido"].Value;
                result = new NameValidationResult(true, firstName, lastName);
            }
            else
            {
                result = new NameValidationResult(false, string.Empty, string.Empty);
            }
        }

        return result;
    }

    public IEnumerable<ShoppingItem> ParseShoppingList(string pattern, string input)
    {
        IEnumerable<ShoppingItem> result;

        if (string.IsNullOrWhiteSpace(input) || string.IsNullOrWhiteSpace(pattern))
        {
            result = [];
        }
        else
        {
            var matches = Regex.Matches(input, pattern, RegexOptions.Multiline);

            result = [.. matches
                .Select(match => new ShoppingItem(
                    match.Groups["Producto"].Value,
                    int.Parse(match.Groups["Cantidad"].Value)
                ))];
        }

        return result;
    }
}
