# Benchmark for .NET 8, 9, and 10

Skamløst kopiert fra blogg innlegg fra Stephen Toub: https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-10/

Kun gjort om dette til å funke på Mac, og lagt inn alt i en fil, med forskjellige metoder, og forskjellige filter for å kunne kjøre ting separat.

## Resultater

### `Sum`

#### Kommando

```shell
dotnet run -c Release -f net10.0 --filter "*Tests.Sum*" --runtimes net8.0 net9.0 net10.0
```

#### Resultat

```shell
| Method | Runtime   | Mean     | Ratio | Allocated | Alloc Ratio |
|------- |---------- |---------:|------:|----------:|------------:|
| Sum    | .NET 10.0 | 1.820 ns |  0.28 |      24 B |        0.27 |
| Sum    | .NET 8.0  | 6.412 ns |  1.00 |      88 B |        1.00 |
| Sum    | .NET 9.0  | 7.446 ns |  1.16 |      88 B |        1.00 |
```

### `StringProccessing`

```shell
dotnet run -c Release -f net10.0 --filter "*Tests.StringProcessing*" --runtimes net8.0 net9.0 net10.0
```

#### Resultat

```shell
| Method           | Runtime   | Mean     | Ratio | Allocated | Alloc Ratio |
|----------------- |---------- |---------:|------:|----------:|------------:|
| StringProcessing | .NET 10.0 | 3.219 ns |  0.52 |         - |        0.00 |
| StringProcessing | .NET 8.0  | 6.230 ns |  1.00 |      48 B |        1.00 |
| StringProcessing | .NET 9.0  | 6.661 ns |  1.07 |      48 B |        1.00 |
```

### `CopyBytes`

#### Kommando

```shell
dotnet run -c Release -f net10.0 --filter "*Tests.CopyBytes*" --runtimes net8.0 net9.0 net10.0
```

#### Resultat

```shell
|---------- |---------- |----------:|------:|----------:|------------:|
| CopyBytes | .NET 10.0 | 0.9433 ns |  0.34 |         - |        0.00 |
| CopyBytes | .NET 8.0  | 2.8081 ns |  1.00 |      32 B |        1.00 |
| CopyBytes | .NET 9.0  | 3.7836 ns |  1.35 |      32 B |        1.00 |
```

### `ReadOnlyCollection``

#### Kommando

```shell
dotnet run -c Release -f net10.0 --filter "*Tests.ReadOnlyCollection*" --runtimes net8.0 net9.0 net10.0
```

#### Resultat

```shell
| Method                          | Runtime   | Mean       | Ratio | Allocated | Alloc Ratio |
|-------------------------------- |---------- |-----------:|------:|----------:|------------:|
| ReadOnlyCollectionSumEnumerable | .NET 10.0 |   573.8 ns |  0.86 |      32 B |        1.00 |
| ReadOnlyCollectionSumEnumerable | .NET 8.0  |   668.3 ns |  1.00 |      32 B |        1.00 |
| ReadOnlyCollectionSumEnumerable | .NET 9.0  |   736.2 ns |  1.10 |      32 B |        1.00 |
|                                 |           |            |       |           |             |
| ReadOnlyCollectionSumForLoop    | .NET 10.0 |   463.8 ns |  0.34 |         - |          NA |
| ReadOnlyCollectionSumForLoop    | .NET 8.0  | 1,363.7 ns |  1.00 |         - |          NA |
| ReadOnlyCollectionSumForLoop    | .NET 9.0  | 1,350.2 ns |  0.99 |         - |          NA |
```

### `SkipTakeSum`

#### Kommando

```shell
dotnet run -c Release -f net10.0 --filter "*Tests.SkipTakeSum*" --runtimes net8.0 net9.0 net10.0
```

#### Resultat

```shell
| Method      | Runtime   | Mean     | Ratio | Allocated | Alloc Ratio |
|------------ |---------- |---------:|------:|----------:|------------:|
| SkipTakeSum | .NET 10.0 | 1.312 us |  0.59 |      96 B |        1.00 |
| SkipTakeSum | .NET 8.0  | 2.208 us |  1.00 |      96 B |        1.00 |
| SkipTakeSum | .NET 9.0  | 2.257 us |  1.02 |      96 B |        1.00 |
```

### `Equals`

#### Kommando

```shell
dotnet run -c Release -f net10.0 --filter "*Tests.Equals*" --runtimes net8.0 net9.0 net10.0
```

#### Resultat

```shell
| Method | Runtime   | Mean      | Ratio | Allocated | Alloc Ratio |
|------- |---------- |----------:|------:|----------:|------------:|
| Equals | .NET 10.0 | 0.6849 ns |  0.37 |         - |          NA |
| Equals | .NET 8.0  | 1.8327 ns |  1.00 |         - |          NA |
| Equals | .NET 9.0  | 0.9265 ns |  0.51 |         - |          NA |
```

### `WithSpan` & `WithArray`

#### Kommando

```shell
dotnet run -c Release -f net10.0 --filter "*Tests.WithSpan*" "*Tests.WithArray*" --runtimes net8.0 net9.0 net10.0
```

#### Resultat

```shell
| Method    | Runtime   | Mean     | Ratio | Allocated | Alloc Ratio |
|---------- |---------- |---------:|------:|----------:|------------:|
| WithSpan  | .NET 10.0 | 2.418 ns |  0.99 |         - |          NA |
| WithSpan  | .NET 8.0  | 2.453 ns |  1.00 |         - |          NA |
| WithSpan  | .NET 9.0  | 2.391 ns |  0.98 |         - |          NA |
|           |           |          |       |           |             |
| WithArray | .NET 10.0 | 2.392 ns |  1.01 |         - |          NA |
| WithArray | .NET 8.0  | 2.380 ns |  1.00 |         - |          NA |
| WithArray | .NET 9.0  | 2.469 ns |  1.04 |         - |          NA |
```

## Konklusjon

.NET 10 har blitt veldig mye raskere på mange områder her,
men vi som i all hovedsak jobber med forretningsapplikasjoner,
og som regel er I/O bundet, vil ikke merke noe til dette,
men fint å dra fram disse resultatene når man skal argumentere for å oppgradere til .NET 10 i prosjektene våre!
