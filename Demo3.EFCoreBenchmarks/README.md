# EF Core 10: Benchmarks

## Commands

```shell
dotnet run -c Release -f net10.0 --filter "*"
```

## Results

```shell
| Method                               | Mean        | Ratio | Allocated | Alloc Ratio |
|------------------------------------- |------------:|------:|----------:|------------:|
| Json_Lookup_ByTag                    | 14,194.4 us |  1.00 |  79.67 KB |        1.00 |
| Relational_Lookup_ByTag_Navigation   |    683.5 us |  0.05 |  78.54 KB |        0.99 |
| Relational_Lookup_ByTag_ExplicitJoin |    684.0 us |  0.05 |  82.71 KB |        1.04 |
```
