namespace UaiDasTpRegex.Core.Constants;

public static class Exercise2Patterns
{
    public const string EmailAddresses = @"\b[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Z|a-z]{2,}\b";
    public const string PhoneNumbers = @"\b\d{3,4}-?\d{4}\b";
    public const string Urls = @"https?://[^\s]+";
    public const string Dates = @"\b\d{1,2}/\d{1,2}/\d{2,4}\b";
    public const string IpAddresses = @"\b(?:\d{1,3}\.){3}\d{1,3}\b";
    public const string HexColors = @"#[0-9A-Fa-f]{6}\b";
    public const string Words = @"\b\w+\b";
    public const string Numbers = @"\b\d+\b";
    public const string Hashtags = @"#\w+";
    public const string Mentions = @"@\w+";
}
