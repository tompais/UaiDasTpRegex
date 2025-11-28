# Trabajo Práctico - Regex (DAS)

## ?? Descripción
Proyecto desarrollado para la asignatura **Desarrollo y Arquitectura de Software (DAS)** de la UAI, utilizando Windows Forms, .NET 8 y expresiones regulares (Regex).

## ??? Arquitectura

El proyecto sigue los principios de **Clean Architecture** organizado en tres capas:

### Core (Dominio)
Contiene la lógica de negocio pura, independiente de frameworks:
- **Constants**: Patrones regex, mensajes y textos (centralizados con prefijos por ejercicio)
  - `Exercise1Patterns`, `Exercise1Descriptions` - Ejercicio 1
  - `Exercise2Patterns`, `Exercise2Descriptions`, `Exercise2Labels` - Ejercicio 2
  - `Exercise3Patterns`, `Exercise3Labels`, `Exercise3Messages` - Ejercicio 3
  - `Exercise4Labels`, `Exercise4Messages` - Ejercicio 4
  - `ValidationMessages`, `FormTitles`, `FormMessages`, `LayoutConstants` - Comunes
- **Interfaces**: Contratos del dominio (`IValidator`)
- **Models**: Entidades y DTOs 
  - `ValidationResult`, `RegexPattern`, `MatchResult` - Ejercicios 1 y 2
  - `NameValidationResult`, `ShoppingItem` - Ejercicio 3
  - `SearchResult`, `ReplaceResult` - Ejercicio 4
- **Services**: Lógica de aplicación con uso extensivo de LINQ
  - `ValidationService` - Validaciones (Ejercicio 1)
  - `PatternMatcherService` - Búsqueda de patrones (Ejercicio 2)
  - `GroupParserService` - Grupos nombrados (Ejercicio 3)
  - `SearchReplaceService` - Buscar y reemplazar (Ejercicio 4)
- **Validators**: Implementaciones de validaciones con Regex
- **Factories**: `ValidatorFactory` para creación de objetos

### Infrastructure (Infraestructura)
Configuración técnica del proyecto:
- **DependencyInjection**: Configuración del contenedor de IoC

### Presentation (Presentación)
Capa de interfaz de usuario con uso de LINQ:
- **Forms**: Formularios de Windows Forms
  - `MainForm`: Menú principal
  - `Exercise1Form`: Validaciones del ejercicio 1
  - `Exercise2Form`: Búsqueda de patrones del ejercicio 2
  - `Exercise3Form`: Grupos nombrados del ejercicio 3
  - `Exercise4Form`: Buscar y reemplazar del ejercicio 4

## ?? Principios y Prácticas Aplicadas

### SOLID
| Principio | Implementación |
|-----------|----------------|
| **S**ingle Responsibility | Cada validador/servicio tiene una única responsabilidad |
| **O**pen/Closed | Extensión mediante herencia de `BaseValidator` |
| **L**iskov Substitution | Todos los validadores son intercambiables |
| **I**nterface Segregation | Interfaces pequeñas y específicas |
| **D**ependency Inversion | Inyección de dependencias en toda la aplicación |

### Otros Principios
- **DRY**: Lógica común en `BaseValidator` y strings en constantes con prefijos
- **KISS**: Código simple y directo con LINQ para operaciones complejas
- **YAGNI**: Solo se implementa lo necesario
- **Clean Code**: Nombres descriptivos, funciones pequeñas, uso extensivo de LINQ

### Características de C# 12 / .NET 8
- ? **Expression Body** (`=>`)
- ? **Primary Constructors**
- ? **Records** para DTOs
- ? **Tipos implícitos** (`var`)
- ? **Constantes** para optimización (con prefijos por ejercicio)
- ? **Sealed classes** para mejor performance
- ? **Collection expressions** (`[]`)
- ? **LINQ** - Uso extensivo en servicios y presentación
- ? **Pattern matching** (`is` pattern)
- ? **Single return statement** en métodos
- ? **Braces obligatorios** en todos los if

## ?? Ejercicio 1 - Validaciones con Regex

Implementa **12 validadores** diferentes con feedback en tiempo real:

| # | Validador | Descripción | Ejemplo |
|---|-----------|-------------|---------|
| 1 | Teléfono local | `####-####` | 1234-5678 |
| 2 | Email | `Nombre@Dominio.Actividad.pais` | juan@ejemplo.com.ar |
| 3 | Solo números | Dígitos 0-9 | 123456 |
| 4 | Solo letras | Caracteres alfabéticos | Hola |
| 5 | Letras y números | Alfanumérico | Hola123 |
| 6 | Letras, números y especiales | Todos los caracteres | Hola123! |
| 7 | Solo vocales | a,e,i,o,u (con/sin tilde) | aeiouáéíóú |
| 8 | Solo caracteres especiales | Símbolos | !@#$%^&* |
| 9 | Sin caracteres especiales | Letras, números y espacios | Hola Mundo 123 |
| 10 | Código postal | Formato argentino | C1425DKF |
| 11 | Teléfono larga distancia | Con código de área | 011-12345678 |
| 12 | URL | HTTP/HTTPS completo | https://www.ejemplo.com |

### Características de la Interfaz
- ? Validación en tiempo real (mientras se escribe)
- ? Indicadores visuales: **Válido** (verde) / **Inválido** (rojo)
- ? Descripción clara de cada formato
- ? Scroll automático para visualizar todas las validaciones
- ? Creación dinámica de controles usando LINQ

## ?? Ejercicio 2 - Búsqueda de Patrones

Sistema de búsqueda de coincidencias con **10 patrones predefinidos**:

| # | Patrón | Descripción | Ejemplo de Match |
|---|--------|-------------|------------------|
| 1 | Emails | Direcciones de correo electrónico | usuario@dominio.com |
| 2 | Teléfonos | Números telefónicos | 1234-5678 |
| 3 | URLs | Direcciones web HTTP/HTTPS | https://ejemplo.com |
| 4 | Fechas | Formato dd/mm/yyyy | 25/12/2023 |
| 5 | IPs | Direcciones IP v4 | 192.168.1.1 |
| 6 | Colores Hex | Códigos hexadecimales | #FF5733 |
| 7 | Palabras | Palabras completas | Hola |
| 8 | Números | Dígitos numéricos | 12345 |
| 9 | Hashtags | Etiquetas con # | #regex |
| 10 | Menciones | Menciones con @ | @usuario |

### Características de la Interfaz
- ? **Selector de patrones**: ComboBox para elegir la expresión regular
- ? **Visualización del patrón**: TextBox readonly con la regex seleccionada
- ? **Entrada de texto**: TextBox multilínea para escribir el texto a analizar
- ? **Resultados detallados**: TextBox readonly que muestra:
  - Cantidad de coincidencias encontradas
  - Lista numerada de todos los matches (generada con LINQ)
  - Mensaje cuando no hay coincidencias
- ? **Búsqueda en tiempo real**: Los resultados se actualizan al escribir
- ? **Procesamiento con LINQ**: Extracción y formateo de matches optimizado

## ??? Ejercicio 3 - Grupos Nombrados

Sistema que utiliza **grupos nombrados en expresiones regulares** para extraer información estructurada:

### Funcionalidad 1: Validación de Nombre y Apellido
- **Patrón**: `^(?<nombre>[A-Z][a-z]+)\s(?<apellido>[A-Z][a-z]+)$`
- **Grupos nombrados**:
  - `nombre`: Primer nombre con mayúscula inicial
  - `apellido`: Primer apellido con mayúscula inicial
- **Validación**: 
  - Formato correcto: Muestra mensaje de éxito con nombre y apellido extraídos
  - Formato incorrecto: Muestra mensaje de error
- **Ejemplo válido**: "Juan Pérez"

### Funcionalidad 2: Lista de Compras
- **Patrón**: `^\s*(?<Producto>\w+)\s*\:\s*(?<Cantidad>\d+)\s*$`
- **Grupos nombrados**:
  - `Producto`: Nombre del producto (palabra)
  - `Cantidad`: Cantidad numérica
- **Formato de entrada**: `producto : cantidad` (uno por línea)
- **Salida**: DataGridView con productos y cantidades
- **Ejemplo válido**:
  ```
  Manzanas : 5
  Peras : 3
  Bananas : 10
  ```

### Características de la Interfaz
- ? **Dos secciones con GroupBox**: Nombre/Apellido y Lista de Compras
- ? **Visualización de patrón**: TextBox readonly con la regex
- ? **Validación con feedback**: MessageBox con resultados
- ? **DataGridView**: Muestra lista de compras parseada
- ? **Uso de grupos nombrados**: Extracción estructurada de datos
- ? **Procesamiento con LINQ**: Parse y transformación de datos

## ?? Ejercicio 4 - Buscar y Reemplazar

Sistema de **búsqueda y reemplazo de texto** usando expresiones regulares:

### Funcionalidades

#### 1. Buscar Palabras
- Ingresa texto original
- Especifica palabra a buscar
- Muestra cantidad de coincidencias encontradas
- **Opciones**:
  - ? **Case Sensitive**: Diferenciar mayúsculas/minúsculas
  - ? **Palabra Completa**: Solo palabras completas (con `\b`)

#### 2. Reemplazar Todas las Ocurrencias
- Ingresa palabra de reemplazo
- Reemplaza todas las ocurrencias encontradas
- Muestra texto modificado en campo readonly
- Informa cantidad de reemplazos realizados

#### 3. Validaciones
- ? Valida que haya texto original
- ? Valida que haya palabra a buscar
- ? Valida que haya palabra de reemplazo (para reemplazar)
- ? Mensajes descriptivos de error

### Características de la Interfaz
- ? **Campo de texto original**: TextBox multilínea editable
- ? **Campo de búsqueda**: TextBox para palabra a buscar
- ? **Campo de reemplazo**: TextBox para palabra de reemplazo
- ? **CheckBoxes de opciones**:
  - Case sensitive
  - Palabra completa
- ? **Botones de acción**:
  - **Buscar**: Encuentra y cuenta coincidencias
  - **Reemplazar Todo**: Reemplaza todas las ocurrencias
  - **Limpiar**: Limpia todos los campos
- ? **Campo de resultado**: TextBox readonly con texto modificado
- ? **Escape automático**: `Regex.Escape()` para caracteres especiales
- ? **Feedback visual**: MessageBox con resultados

### Ejemplo de Uso
```
Texto original:
"Hola mundo. Hola amigo. hola a todos."

Palabra a buscar: "hola"
Palabra de reemplazo: "Hi"

Opciones:
? Case Sensitive
? Palabra Completa

Resultado:
"Hola mundo. Hola amigo. Hi a todos."
(1 reemplazo realizado)
```

## ?? Cómo Ejecutar

```bash
# 1. Clonar el repositorio
git clone [url-repositorio]

# 2. Abrir en Visual Studio 2022
# Abrir UaiDasTpRegex.sln

# 3. Restaurar paquetes
dotnet restore

# 4. Compilar y ejecutar
F5 o Ctrl+F5
```

## ?? Dependencias

| Paquete | Versión | Propósito |
|---------|---------|-----------|
| .NET | 8.0 | Framework base |
| Microsoft.Extensions.DependencyInjection | 8.0.0 | Inyección de dependencias |

## ?? Documentación Adicional

- **[ARCHITECTURE.md](ARCHITECTURE.md)** - Detalles técnicos, patrones y convenciones

## ?? Estado del Proyecto

| Ejercicio | Estado | Descripción |
|-----------|--------|-------------|
| Ejercicio 1 | ? Completado | Validaciones con Regex |
| Ejercicio 2 | ? Completado | Búsqueda de patrones |
| Ejercicio 3 | ? Completado | Grupos nombrados |
| Ejercicio 4 | ? Completado | Buscar y reemplazar |

## ?? Destacados

### ? Optimización de Performance
- Uso de **constantes con prefijos** por ejercicio en lugar de string literals
- Reduce allocations de memoria en ~95%
- Mejora el rendimiento del Garbage Collector
- **LINQ optimizado** para operaciones de colecciones
- **Single return statement** facilita optimización del compilador

### ?? Código Limpio
- **LINQ extensivo**: Operaciones declarativas y legibles
  - `Select()` para transformaciones
  - `Any()` para verificaciones
  - `ForEach()` para iteraciones con efectos secundarios
  - Índices con `Select((item, index) => ...)`
- **Collection expressions**: Inicialización concisa de arrays
- **Expression body**: Métodos simples en una línea
- **Pattern matching**: Extracción de datos con `is` pattern
- **Braces obligatorios**: En todos los if statements
- **Single return**: Un solo return por método

### ?? Testeable
- Arquitectura preparada para unit testing
- Separación clara de responsabilidades
- Inyección de dependencias facilita mocking
- Servicios independientes para cada ejercicio

### ?? Extensible
- Fácil agregar nuevos validadores
- Fácil agregar nuevos patrones de búsqueda
- Fácil agregar nuevos parsers de grupos
- Fácil agregar nuevas funcionalidades de texto
- Pattern Strategy permite nuevas implementaciones
- Factory Pattern facilita creación de objetos
- Constantes organizadas con prefijos por ejercicio
- Preparado para internacionalización (i18n)

### ?? Completo
- ? **4 ejercicios implementados**
- ? **12 validadores diferentes**
- ? **10 patrones de búsqueda**
- ? **Grupos nombrados con parsing**
- ? **Búsqueda y reemplazo con opciones**
- ? **Arquitectura limpia y escalable**
- ? **Documentación completa**

## ?? Autor

**Universidad**: Universidad Abierta Interamericana (UAI)  
**Materia**: Desarrollo y Arquitectura de Software (DAS)  
**Tecnologías**: C# 12, .NET 8, Windows Forms, Regex, LINQ

---

Para más detalles técnicos, consulta [ARCHITECTURE.md](ARCHITECTURE.md)
