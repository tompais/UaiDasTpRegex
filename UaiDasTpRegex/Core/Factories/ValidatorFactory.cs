using UaiDasTpRegex.Core.Constants;
using UaiDasTpRegex.Core.Interfaces;
using UaiDasTpRegex.Core.Models;
using UaiDasTpRegex.Core.Validators.Exercise1;

namespace UaiDasTpRegex.Core.Factories;

public interface IValidatorFactory
{
    IEnumerable<IValidator> CreateExercise1Validators();
    IEnumerable<RegexPattern> CreateExercise2Patterns();
}

public sealed class ValidatorFactory : IValidatorFactory
{
    public IEnumerable<IValidator> CreateExercise1Validators() =>
    [
        new PhoneNumberValidator(),
        new EmailValidator(),
        new OnlyNumbersValidator(),
        new OnlyLettersValidator(),
        new LettersAndNumbersValidator(),
        new LettersNumbersAndSpecialCharsValidator(),
        new OnlyVowelsValidator(),
        new OnlySpecialCharsValidator(),
        new NoSpecialCharsValidator(),
        new PostalCodeValidator(),
        new LongDistancePhoneValidator(),
        new UrlValidator()
    ];

    public IEnumerable<RegexPattern> CreateExercise2Patterns() =>
    [
        new RegexPattern(Exercise2Descriptions.EmailAddresses, Exercise2Patterns.EmailAddresses, Exercise2Descriptions.EmailAddresses),
        new RegexPattern(Exercise2Descriptions.PhoneNumbers, Exercise2Patterns.PhoneNumbers, Exercise2Descriptions.PhoneNumbers),
        new RegexPattern(Exercise2Descriptions.Urls, Exercise2Patterns.Urls, Exercise2Descriptions.Urls),
        new RegexPattern(Exercise2Descriptions.Dates, Exercise2Patterns.Dates, Exercise2Descriptions.Dates),
        new RegexPattern(Exercise2Descriptions.IpAddresses, Exercise2Patterns.IpAddresses, Exercise2Descriptions.IpAddresses),
        new RegexPattern(Exercise2Descriptions.HexColors, Exercise2Patterns.HexColors, Exercise2Descriptions.HexColors),
        new RegexPattern(Exercise2Descriptions.Words, Exercise2Patterns.Words, Exercise2Descriptions.Words),
        new RegexPattern(Exercise2Descriptions.Numbers, Exercise2Patterns.Numbers, Exercise2Descriptions.Numbers),
        new RegexPattern(Exercise2Descriptions.Hashtags, Exercise2Patterns.Hashtags, Exercise2Descriptions.Hashtags),
        new RegexPattern(Exercise2Descriptions.Mentions, Exercise2Patterns.Mentions, Exercise2Descriptions.Mentions)
    ];
}
