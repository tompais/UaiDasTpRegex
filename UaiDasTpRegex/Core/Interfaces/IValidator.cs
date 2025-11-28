namespace UaiDasTpRegex.Core.Interfaces;

public interface IValidator
{
    bool Validate(string input);
    string GetPattern();
    string GetDescription();
}
