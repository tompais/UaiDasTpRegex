namespace UaiDasTpRegex.Core.Constants;

public static class Exercise1Patterns
{
    public const string PhoneNumber = @"^\d{4}-\d{4}$";
    public const string Email = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}\.[a-zA-Z]{2,}$";
    public const string OnlyNumbers = @"^\d+$";
    public const string OnlyLetters = @"^[a-zA-Z]+$";
    public const string LettersAndNumbers = @"^[a-zA-Z0-9]+$";
    public const string LettersNumbersAndSpecialChars = @"^[a-zA-Z0-9!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]+$";
    public const string OnlyVowels = @"^[aeiouAEIOUáéíóúÁÉÍÓÚ]+$";
    public const string OnlySpecialChars = @"^[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]+$";
    public const string NoSpecialChars = @"^[a-zA-Z0-9\s]+$";
    public const string PostalCode = @"^[A-Z]\d{4}[A-Z]{3}$";
    public const string LongDistancePhone = @"^0\d{2,4}-\d{6,8}$";
    public const string Url = @"^https?://(www\.)?[-a-zA-Z0-9@:%._\+~#=]{1,256}\.[a-zA-Z0-9()]{1,6}\b([-a-zA-Z0-9()@:%_\+.~#?&//=]*)$";
}
