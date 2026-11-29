# ConverterExtensions

[![NuGet](https://img.shields.io/nuget/v/budul.ConverterExtensions.svg)](https://www.nuget.org/packages/budul.ConverterExtensions) [![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

Extension methods to convert data, mainly to extract numbers from messy strings and to parse enums.

## Installation

```powershell
dotnet add package budul.ConverterExtensions
```

Targets `net10.0`.

## Usage

All methods live in the namespace `ConverterExtensions`.

### Numbers from strings

The first number found in the string is extracted and parsed, surrounding text is ignored.

```csharp
using System.Globalization;
using ConverterExtensions;

var de = CultureInfo.GetCultureInfo("de-DE");
var en = CultureInfo.GetCultureInfo("en-GB");

"AAa-9.999,99bb".ToDouble(provider: de);   // -9999.99
"AAa9,999.99bb".ToDecimal(provider: en);   // 9999.99
"Gleis 12b".ToInt();                       // 12
"abc".ToNullableInt();                     // null
"abc".ToInt();                             // 0
```

| Method | Returns | If nothing is parsed |
|---|---|---|
| `ToInt`, `ToLong`, `ToDouble`, `ToDecimal` | value type | `0` |
| `ToNullableInt`, `ToNullableLong`, `ToNullableDouble`, `ToNullableDecimal` | nullable value type | `null` |

All methods take optional `NumberStyles style` (default `NumberStyles.Number`) and `IFormatProvider provider` parameters.

Things to be aware of:

- Without a `provider`, `CultureInfo.InvariantCulture` is used, not the current culture.
- The non-nullable methods (`ToInt`, `ToLong`, `ToDouble`, `ToDecimal`) return `0` if parsing fails. A failed parse cannot be distinguished from a real `0`, use the `ToNullable...` methods if you need that.
- Integer methods stop at the first separator: `"1.234".ToInt(provider: de)` is `1`, not `1234`. Use `ToDecimal` or `ToLong` after removing separators if you need the latter.
- A leading `-` directly before the digits is taken as sign (`"Gleis-5"` gives `-5`).
- Only ASCII digits (`0-9`) are recognized. Exponents (`1e5`) are not supported.
- Out-of-range values (for example `"99999999999".ToInt()`) count as "nothing parsed".

### Generic conversion

```csharp
"42".Convert<string, int>();     // 42
"5".Convert<string, int?>();     // 5
"  ".Convert<string, int>();     // 0 (blank string)
0.Convert<int, string>();        // "0"
```

`Convert<T, U>` wraps `System.Convert.ChangeType` and uses the invariant culture. `null` and blank strings result in `default(U)`.

### Enums

```csharp
public enum State { None, Active }

"active".ToEnum<State>();        // State.Active (case-insensitive)
"unknown".ToEnum<State>();       // State.None (default value)
```

## Migration to 2.0

- Target framework is `net10.0` only, all `netstandard` and `netcoreapp` targets were dropped. Use 1.x if you need them.
- `ToEnum<T>` is constrained to `struct, Enum` instead of `struct, IConvertible`, the runtime check was removed.
- `Convert<T, U>` no longer short-circuits on `default(T)` for value types, so `0.Convert<int, string>()` returns `"0"` instead of `null`.
- `Convert<T, U>` uses `CultureInfo.InvariantCulture` instead of the current culture, consistent with the number extensions.
- Number extraction uses source-generated regexes and does not allocate substrings.

## Build and test

```powershell
dotnet build
dotnet test
```

The tests use xUnit.net v3 on Microsoft.Testing.Platform, the runner is configured in `global.json`. The culture-specific tests need ICU culture data, so `InvariantGlobalization` must not be enabled (relevant for minimal Linux containers).

## License

MIT, see [LICENSE](LICENSE).
