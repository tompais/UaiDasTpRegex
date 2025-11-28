# Estructura del Proyecto

## 📁 Organización de Carpetas

```
UaiDasTpRegex/
├── Core/                           # Capa de Dominio (Lógica de Negocio)
│   ├── Constants/                  # Constantes del proyecto
│   │   ├── Exercise1Patterns.cs   # Patrones de regex (Ejercicio 1)
│   │   ├── Exercise1Descriptions.cs # Descripciones de validaciones (Ejercicio 1)
│   │   ├── ValidationMessages.cs  # Mensajes de validación
│   │   ├── Exercise2Patterns.cs   # Patrones de búsqueda (Ejercicio 2)
│   │   ├── Exercise2Descriptions.cs # Descripciones de patrones (Ejercicio 2)
│   │   ├── Exercise2Labels.cs     # Etiquetas UI (Ejercicio 2)
│   │   ├── Exercise3Patterns.cs   # Patrones con grupos (Ejercicio 3)
│   │   ├── Exercise3Labels.cs     # Etiquetas UI (Ejercicio 3)
│   │   ├── Exercise3Messages.cs   # Mensajes (Ejercicio 3)
│   │   ├── LayoutConstants.cs     # Constantes de layout UI
│   │   ├── FormTitles.cs         # Títulos de formularios
│   │   └── FormMessages.cs       # Mensajes de formularios
│   ├── Factories/                  # Factories para creación de objetos
│   │   └── ValidatorFactory.cs    # Factory para validadores y patrones
│   ├── Interfaces/
│   │   └── IValidator.cs          # Contrato para validadores
│   ├── Models/
│   │   ├── ValidationResult.cs    # Record para resultados de validación
│   │   ├── RegexPattern.cs       # Record para patrones regex
│   │   ├── MatchResult.cs        # Record para resultados de búsqueda
│   │   ├── NameValidationResult.cs # Record para validación de nombres
│   │   └── ShoppingItem.cs       # Record para items de compras
│   ├── Services/
│   │   ├── ValidationService.cs   # Servicio de validación (Ejercicio 1)
│   │   ├── PatternMatcherService.cs # Servicio de búsqueda (Ejercicio 2)
│   │   └── GroupParserService.cs # Servicio de grupos (Ejercicio 3)
│   └── Validators/
│       ├── BaseValidator.cs       # Clase base abstracta
│       └── Exercise1/             # Validadores del ejercicio 1
│           ├── PhoneNumberValidator.cs
│           ├── EmailValidator.cs
│           ├── OnlyNumbersValidator.cs
│           ├── OnlyLettersValidator.cs
│           ├── LettersAndNumbersValidator.cs
│           ├── LettersNumbersAndSpecialCharsValidator.cs
│           ├── OnlyVowelsValidator.cs
│           ├── OnlySpecialCharsValidator.cs
│           ├── NoSpecialCharsValidator.cs
│           ├── PostalCodeValidator.cs
│           ├── LongDistancePhoneValidator.cs
│           └── UrlValidator.cs
├── Infrastructure/                 # Capa de Infraestructura
│   └── DependencyInjection.cs     # Configuración de IoC
├── Presentation/                   # Capa de Presentación
│   ├── MainForm.cs                # Formulario principal
│   ├── MainForm.Designer.cs
│   ├── Exercise1Form.cs           # Formulario ejercicio 1
│   ├── Exercise1Form.Designer.cs
│   ├── Exercise2Form.cs           # Formulario ejercicio 2
│   ├── Exercise2Form.Designer.cs
│   ├── Exercise3Form.cs           # Formulario ejercicio 3
│   └── Exercise3Form.Designer.cs
├── Program.cs                      # Punto de entrada
├── README.md                       # Documentación principal
└── ARCHITECTURE.md                 # Este archivo
```

## 🎨 Patrones de Diseño Utilizados

### 1. Dependency Injection (DI)
- **Ubicación**: `Infrastructure/DependencyInjection.cs`
- **Propósito**: Gestionar la creación y lifecycle de las dependencias
- **Beneficio**: Bajo acoplamiento, fácil testeo

### 2. Factory Pattern
- **Ubicación**: `Core/Factories/ValidatorFactory.cs`
- **Propósito**: Encapsular la creación de validadores y patrones
- **Implementaciones**:
  - `CreateExercise1Validators()`: Crea validadores del ejercicio 1
  - `CreateExercise2Patterns()`: Crea patrones del ejercicio 2
- **Beneficio**: 
  - Separación de responsabilidades (SRP)
  - Formularios no conocen cómo crear validadores/patrones
  - Fácil cambiar la lógica de creación
  - Testeable independientemente
  - Consistencia en todos los ejercicios

### 3. Strategy Pattern
- **Ubicación**: `Core/Validators/`
- **Propósito**: Encapsular diferentes algoritmos de validación
- **Beneficio**: Fácil agregar nuevos validadores sin modificar código existente

### 4. Template Method
- **Ubicación**: `Core/Validators/BaseValidator.cs`
- **Propósito**: Definir esqueleto del algoritmo de validación
- **Beneficio**: Reutilización de código común

### 5. Service Layer
- **Ubicación**: `Core/Services/`
- **Propósito**: Coordinar operaciones de validación, búsqueda y parsing
- **Beneficio**: Separación de responsabilidades

### 6. Constants Pattern
- **Ubicación**: `Core/Constants/`
- **Propósito**: Centralizar strings literales y valores constantes
- **Convención**: Prefijo `Exercise{N}` para constantes específicas de cada ejercicio
- **Beneficios**: 
  - Evita strings mágicos en el código
  - Mejora el rendimiento (sin creación repetida de strings)
  - Facilita mantenimiento e internacionalización
  - Single source of truth para textos
  - Las constantes `const` se almacenan en la metadata del assembly
  - Reduce la presión en el Garbage Collector
  - Mejor uso de la cache de CPU
  - Organización clara por ejercicio
  - **LayoutConstants**: Valores de UI reutilizables, consistentes y usados directamente

### 7. Data Transfer Object (DTO)
- **Ubicación**: `Core/Models/`
- **Propósito**: Transferir datos entre capas usando records inmutables
- **Beneficio**: Seguridad de tipos, inmutabilidad, mejor performance

## 📝 Convenciones de Código

### Naming
- **Clases**: PascalCase
- **Métodos**: PascalCase
- **Parámetros**: camelCase
- **Campos privados**: _camelCase (con underscore)
- **Constantes**: PascalCase
- **Constantes por ejercicio**: Prefijo `Exercise{N}` (ej: `Exercise1Patterns`, `Exercise2Labels`)

### Braces Obligatorios en If Statements
```csharp
// ✅ Correcto - Siempre usar braces
if (condition)
{
    DoSomething();
}

if (_patterns.Any())
{
    cboPatterns.SelectedIndex = 0;
}

if (result.IsValid)
{
    ShowSuccess();
}
else
{
    ShowError();
}

// ❌ Evitar - If sin braces (incluso en una línea)
if (condition)
    DoSomething(); // ❌ Sin braces

if (_patterns.Any())
    cboPatterns.SelectedIndex = 0; // ❌ Sin braces
```

**Razones para siempre usar braces:**
- ✅ **Consistencia**: Todo el código se ve igual
- ✅ **Mantenibilidad**: Fácil agregar más líneas sin introducir bugs
- ✅ **Legibilidad**: Estructura clara del bloque
- ✅ **Previene errores**: Evita el famoso "goto fail" bug
- ✅ **Merge conflicts**: Menos probabilidad de conflictos en control de versiones

**Excepción: Expression Body**
```csharp
// ✅ Permitido - Expression body para métodos simples
public string GetPattern() => Pattern;
private void OnInputChanged(object? sender, EventArgs e) => ProcessMatches();
```

### Single Return Statement
```csharp
// ✅ Correcto - Un solo return al final
public MatchResult FindMatches(string pattern, string input)
{
    MatchResult result;

    if (string.IsNullOrWhiteSpace(input) || string.IsNullOrWhiteSpace(pattern))
    {
        result = new MatchResult(0, Array.Empty<string>());
    }
    else
    {
        var matchList = Regex.Matches(input, pattern)
            .Select(m => m.Value)
            .ToList();
        
        result = new MatchResult(matchList.Count, matchList);
    }
    
    return result; // ✅ Único return
}

// ✅ Correcto - Método más complejo con single return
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
    
    return result; // ✅ Único return
}

// ❌ Evitar - Múltiples returns
public MatchResult FindMatches(string pattern, string input)
{
    if (string.IsNullOrWhiteSpace(input) || string.IsNullOrWhiteSpace(pattern))
        return new MatchResult(0, Array.Empty<string>()); // ❌ Early return

    var matchList = Regex.Matches(input, pattern)
        .Select(m => m.Value)
        .ToList();
    
    return new MatchResult(matchList.Count, matchList); // ❌ Segundo return
}
```

**Ventajas del Single Return:**
- ✅ **Debuggeo más fácil**: Un solo punto para poner breakpoint
- ✅ **Cleanup garantizado**: Si hay recursos, se limpian siempre en un lugar
- ✅ **Flujo claro**: Se lee de arriba abajo sin saltos
- ✅ **Refactoring más seguro**: Fácil agregar lógica antes del return
- ✅ **Testing más simple**: Un solo punto de salida para verificar

**Excepción: Expression Body**
```csharp
// ✅ Permitido - Expression body es implícitamente single return
public string GetPattern() => Pattern;
public ValidationResult ValidateInput(IValidator validator, string input) =>
    new ValidationResult(validator.Validate(input), GetMessage(input));
```

### Uso Directo de LayoutConstants
```csharp
// ✅ Correcto - Usar directamente LayoutConstants
public partial class Exercise1Form : Form
{
    private readonly IValidationService _validationService;
    // No hay constantes intermedias
    
    private void InitializeValidators()
    {
        validators
            .Select((validator, index) => (
                Validator: validator, 
                YPosition: LayoutConstants.Exercise1InitialY + (index * LayoutConstants.Exercise1Spacing)
            ))
            .ToList()
            .ForEach(item => CreateValidationRow(item.Validator, item.YPosition));
    }
}

// ❌ Evitar - Constantes intermedias innecesarias
public partial class Exercise1Form : Form
{
    private const int InitialY = LayoutConstants.Exercise1InitialY; // ❌ Redundante
}
```

### Control Flow sin Return Innecesario (Void Methods)
```csharp
// ✅ Correcto - if-else sin return en medio
private void OnTextBoxChanged(TextBox textBox, Label resultLabel, IValidator validator)
{
    if (string.IsNullOrEmpty(textBox.Text))
    {
        resultLabel.Text = ValidationMessages.Empty;
        resultLabel.ForeColor = Color.Black;
    }
    else
    {
        var result = _validationService.ValidateInput(validator, textBox.Text);
        resultLabel.Text = result.Message;
        resultLabel.ForeColor = result.IsValid ? Color.Green : Color.Red;
    }
}

// ❌ Evitar - return innecesario en método void
private void OnTextBoxChanged(TextBox textBox, Label resultLabel, IValidator validator)
{
    if (string.IsNullOrEmpty(textBox.Text))
    {
        resultLabel.Text = ValidationMessages.Empty;
        resultLabel.ForeColor = Color.Black;
        return; // ❌ Return innecesario en void
    }

    var result = _validationService.ValidateInput(validator, textBox.Text);
    // ...
}
```

### Factory Pattern para Inyección
```csharp
// ✅ Correcto - Factory inyectado
public Exercise1Form(IValidationService validationService, IValidatorFactory validatorFactory)
{
    _validationService = validationService;
    _validatorFactory = validatorFactory;
    InitializeComponent();
    InitializeValidators();
}

private void InitializeValidators()
{
    var validators = _validatorFactory.CreateExercise1Validators();
    // ...
}

// ❌ Evitar - Creación directa en el formulario
private void InitializeValidators()
{
    IValidator[] validators =
    [
        new PhoneNumberValidator(),
        new EmailValidator(),
        // ... violación de DIP
    ];
}
```

### Expression Body
```csharp
// ✅ Correcto - Para métodos/propiedades simples
public string GetPattern() => Pattern;
public string GetDescription() => Description;
private void OnInputChanged(object? sender, EventArgs e) => ProcessMatches();

// ❌ Evitar cuando hay múltiples operaciones
public string GetMessage() => 
    validator.Validate(input) ? 
    ValidationMessages.Valid : 
    ValidationMessages.Invalid; // ❌ Muy complejo para expression body
```

### Primary Constructors
```csharp
// ✅ Correcto
public sealed class MyValidator() 
    : BaseValidator(Exercise1Patterns.Pattern, Exercise1Descriptions.Description);

// ❌ Evitar cuando se puede usar primary constructor
public sealed class MyValidator : BaseValidator
{
    public MyValidator() : base("pattern", "Description")
    {
    }
}
```

### Records para DTOs
```csharp
// ✅ Correcto
public record ValidationResult(bool IsValid, string Message);
public record RegexPattern(string Name, string Pattern, string Description);
public record MatchResult(int Count, IReadOnlyList<string> Matches);
public record NameValidationResult(bool IsValid, string FirstName, string LastName);
public record ShoppingItem(string Product, int Quantity);

// ❌ Evitar para DTOs simples
public class ValidationResult
{
    public bool IsValid { get; set; }
    public string Message { get; set; }
}
```

### Collection Expressions (C# 12)
```csharp
// ✅ Correcto
IValidator[] validators =
[
    new EmailValidator(),
    new PhoneValidator()
];

// ❌ Antiguo
var validators = new IValidator[]
{
    new EmailValidator(),
    new PhoneValidator()
};
```

### LINQ - Uso Extensivo
```csharp
// ✅ Correcto - Uso de LINQ
var matchList = Regex.Matches(input, pattern)
    .Select(m => m.Value)
    .ToList();

// ✅ Correcto - LINQ con Select e índice
var resultLines = result.Matches
    .Select((match, index) => $"{index + 1}. {match}");

// ✅ Correcto - LINQ para verificar colecciones
if (_patterns.Any())
{
    cboPatterns.SelectedIndex = 0;
}

// ❌ Evitar - Verificación verbosa
if (_patterns.Count != 0)
    cboPatterns.SelectedIndex = 0;

// ❌ Evitar - Loop manual cuando se puede usar LINQ
var matchList = new List<string>();
foreach (Match m in matches)
{
    matchList.Add(m.Value);
}
```

### Constantes vs String Literals
```csharp
// ✅ Correcto - Usar constantes con prefijo de ejercicio
resultLabel.Text = ValidationMessages.Valid;
Text = FormTitles.Exercise1;
var pattern = Exercise1Patterns.Email;
var yPosition = LayoutConstants.Exercise1InitialY;

// ❌ Evitar - String literals y magic numbers
resultLabel.Text = "Válido";
var yPosition = 20; // Magic number
```

## 🔐 Consideraciones de Seguridad

- Los patrones Regex están optimizados para evitar ReDoS (Regular Expression Denial of Service)
- Se valida que el input no sea null o vacío antes de aplicar Regex
- Los validadores son `sealed` para prevenir herencia no controlada
- Las constantes son `readonly` en tiempo de compilación
- Los DTOs son inmutables (records)
- Uso de `IReadOnlyList` para colecciones que no deben modificarse
- Factory Pattern previene instanciación incorrecta
- Single return facilita validación de resultados

## 🚀 Optimizaciones de Performance

### 1. Constantes de strings
```csharp
// ❌ String literal - crea nueva instancia
public string GetMessage() => "Válido";

// ✅ Constante - reutiliza referencia
public string GetMessage() => ValidationMessages.Valid;
```

### 2. Single Return
```csharp
// ✅ Single return - Optimización del compilador
public MatchResult FindMatches(string pattern, string input)
{
    MatchResult result;
    // ... lógica
    return result; // Único punto de salida
}

// El compilador puede optimizar mejor:
// - Menos saltos (jumps) en el código IL
// - Mejor predicción de branch
// - Facilita inlining
```

### 3. Braces Consistency
```csharp
// ✅ Con braces - Mejor para el compilador
if (condition)
{
    DoSomething();
}

// Performance idéntica, pero:
// - Más fácil de optimizar para JIT
// - Menos probabilidad de errores que afecten performance
```

### Benchmarks Estimados
- Validación individual (Ej 1): < 1ms
- Búsqueda de patrones (Ej 2): < 5ms para textos de hasta 1000 caracteres
- Parsing de grupos (Ej 3): < 3ms para 100 líneas
- Creación de formularios: < 50ms
- Single return vs múltiples returns: 0 diferencia en performance, mejor en mantenibilidad
- Braces vs sin braces: 0 diferencia en performance, mejor en seguridad del código
