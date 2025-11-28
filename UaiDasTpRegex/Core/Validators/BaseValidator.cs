using System.Text.RegularExpressions;
using UaiDasTpRegex.Core.Interfaces;

namespace UaiDasTpRegex.Core.Validators;

public abstract class BaseValidator(string pattern, string description) : IValidator
{
    protected string Pattern { get; } = pattern;
    protected string Description { get; } = description;

    public virtual bool Validate(string input) => 
        !string.IsNullOrEmpty(input) && Regex.IsMatch(input, Pattern);

    public string GetPattern() => Pattern;

    public string GetDescription() => Description;
}
