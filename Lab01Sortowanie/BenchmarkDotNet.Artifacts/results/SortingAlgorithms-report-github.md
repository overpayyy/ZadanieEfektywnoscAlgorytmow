```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.7840/25H2/2025Update/HudsonValley2)
11th Gen Intel Core i7-1185G7 3.00GHz, 1 CPU, 8 logical and 4 physical cores
.NET SDK 9.0.203
  [Host] : .NET 9.0.4 (9.0.4, 9.0.425.16305), X64 RyuJIT x86-64-v4


```
| Method        | CurrentCase       | Mean | Error | Ratio | RatioSD | Alloc Ratio |
|-------------- |------------------ |-----:|------:|------:|--------:|------------:|
| InsertionSort | 1000_AlmostSorted |   NA |    NA |     ? |       ? |           ? |

Benchmarks with issues:
  SortingAlgorithms.InsertionSort: DefaultJob [CurrentCase=1000_AlmostSorted]
