using Microsoft.Extensions.DependencyInjection;
using UaiDasTpRegex.Core.Factories;
using UaiDasTpRegex.Core.Interfaces;
using UaiDasTpRegex.Core.Services;
using UaiDasTpRegex.Core.Validators.Exercise1;
using UaiDasTpRegex.Presentation;

namespace UaiDasTpRegex.Infrastructure;

public static class DependencyInjection
{
    public static IServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();

        services.AddSingleton<IValidationService, ValidationService>();
        services.AddSingleton<IPatternMatcherService, PatternMatcherService>();
        services.AddSingleton<IGroupParserService, GroupParserService>();
        services.AddSingleton<ISearchReplaceService, SearchReplaceService>();
        services.AddSingleton<IValidatorFactory, ValidatorFactory>();
        
        services.AddTransient<IValidator, PhoneNumberValidator>();
        services.AddTransient<IValidator, EmailValidator>();
        services.AddTransient<IValidator, OnlyNumbersValidator>();
        services.AddTransient<IValidator, OnlyLettersValidator>();
        services.AddTransient<IValidator, LettersAndNumbersValidator>();
        services.AddTransient<IValidator, LettersNumbersAndSpecialCharsValidator>();
        services.AddTransient<IValidator, OnlyVowelsValidator>();
        services.AddTransient<IValidator, OnlySpecialCharsValidator>();
        services.AddTransient<IValidator, NoSpecialCharsValidator>();
        services.AddTransient<IValidator, PostalCodeValidator>();
        services.AddTransient<IValidator, LongDistancePhoneValidator>();
        services.AddTransient<IValidator, UrlValidator>();

        services.AddTransient<MainForm>();
        services.AddTransient<Exercise1Form>();
        services.AddTransient<Exercise2Form>();
        services.AddTransient<Exercise3Form>();
        services.AddTransient<Exercise4Form>();

        return services.BuildServiceProvider();
    }
}
