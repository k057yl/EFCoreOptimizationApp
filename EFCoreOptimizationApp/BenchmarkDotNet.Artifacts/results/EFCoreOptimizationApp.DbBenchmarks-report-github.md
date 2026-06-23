```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.6466/22H2/2022Update)
AMD FX(tm)-8320 3.50GHz, 1 CPU, 8 logical and 4 physical cores
.NET SDK 10.0.301
  [Host]     : .NET 10.0.9 (10.0.9, 10.0.926.27113), X64 RyuJIT x86-64-v2
  DefaultJob : .NET 10.0.9 (10.0.9, 10.0.926.27113), X64 RyuJIT x86-64-v2


```
| Method                   | Mean     | Error    | StdDev   | Allocated |
|------------------------- |---------:|---------:|---------:|----------:|
| EfCore_Select_Projection | 11.18 ms | 0.223 ms | 0.239 ms |  23.04 KB |
| Dapper_Raw_Sql           | 10.41 ms | 0.190 ms | 0.233 ms |   4.67 KB |
