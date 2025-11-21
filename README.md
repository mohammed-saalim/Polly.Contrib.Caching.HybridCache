# PollyExtensions.HybridCache

[![NuGet](https://img.shields.io/nuget/v/PollyExtensions.HybridCache.svg)](https://www.nuget.org/packages/PollyExtensions.HybridCache/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/PollyExtensions.HybridCache.svg)](https://www.nuget.org/packages/PollyExtensions.HybridCache/)
[![Build Status](https://github.com/mohammed-saalim/Polly.Contrib.Caching.HybridCache/actions/workflows/ci.yml/badge.svg)](https://github.com/mohammed-saalim/Polly.Contrib.Caching.HybridCache/actions)
[![License](https://img.shields.io/badge/license-BSD--3-blue.svg)](LICENSE)

A community extension for [Polly](https://github.com/App-vNext/Polly) that provides **HybridCache**-based caching strategies for typed resilience pipelines.

## 📦 Installation

```bash
dotnet add package PollyExtensions.HybridCache
```

## 🚀 Quick Start

```csharp
using Microsoft.Extensions.DependencyInjection;
using Polly;
using PollyExtensions.HybridCache;

// 1. Setup HybridCache (requires .NET 9+)
var services = new ServiceCollection();
services.AddHybridCache();
var provider = services.BuildServiceProvider();

var cache = provider.GetRequiredService<HybridCache>();

// 2. Configure caching strategy
var options = new HybridCacheStrategyOptions<string>
{
    Cache = cache,
    Ttl = TimeSpan.FromMinutes(5),
    CacheKeyGenerator = ctx => ctx.OperationKey ?? "default-key"
};

// 3. Build a resilience pipeline with caching
var pipeline = new ResiliencePipelineBuilder<string>()
    .AddHybridCache(options)
    .Build();

// 4. Execute operations - first call caches, second retrieves
var result1 = await pipeline.ExecuteAsync(async _ => 
{
    // Expensive operation
    await Task.Delay(1000);
    return "expensive-result";
});

var result2 = await pipeline.ExecuteAsync(async _ => 
{
    // This won't execute - returns cached value
    await Task.Delay(1000);
    return "expensive-result";
});

Console.WriteLine(result1); // "expensive-result" (cached)
Console.WriteLine(result2); // "expensive-result" (from cache, instant!)
```

## ✨ Features

- ✅ **Type-Safe**: Works with **typed resilience pipelines** (`ResiliencePipelineBuilder<TResult>`)
- ✅ **HybridCache Integration**: Leverages Microsoft's modern caching library
- ✅ **Flexible Key Generation**: Custom key generators or use `OperationKey`
- ✅ **Configurable TTL**: Control time-to-live and sliding expiration
- ✅ **100% Test Coverage**: Thoroughly tested and production-ready

## 📖 Usage Examples

### Complex Types

```csharp
public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
}

var options = new HybridCacheStrategyOptions<User>
{
    Cache = cache,
    Ttl = TimeSpan.FromMinutes(10),
    CacheKeyGenerator = ctx => $"user:{ctx.Properties["userId"]}"
};

var pipeline = new ResiliencePipelineBuilder<User>()
    .AddHybridCache(options)
    .Build();

var user = await pipeline.ExecuteAsync(async ctx =>
{
    var userId = (int)ctx.Properties["userId"];
    return await FetchUserFromDatabase(userId);
}, 
new ResilienceContext { Properties = { ["userId"] = 123 } });
```

### Sliding Expiration

```csharp
var options = new HybridCacheStrategyOptions<string>
{
    Cache = cache,
    Ttl = TimeSpan.FromMinutes(5),
    UseSlidingExpiration = true // Reset TTL on each access
};
```

### Combining with Other Strategies

```csharp
var pipeline = new ResiliencePipelineBuilder<string>()
    .AddRetry(new RetryStrategyOptions<string>
    {
        MaxRetryAttempts = 3
    })
    .AddHybridCache(options) // Cache successful results
    .AddTimeout(TimeSpan.FromSeconds(30))
    .Build();
```

## ⚙️ Configuration

### `HybridCacheStrategyOptions<TResult>`

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Cache` | `HybridCache` | *(required)* | The HybridCache instance |
| `Ttl` | `TimeSpan` | 5 minutes | Time-to-live for cached entries |
| `UseSlidingExpiration` | `bool` | `false` | Enable sliding expiration |
| `CacheKeyGenerator` | `Func<ResilienceContext, string?>` | `ctx => ctx.OperationKey` | Custom key generator |

## 🔒 Type Safety

This package **only supports typed pipelines** (`ResiliencePipelineBuilder<TResult>`). Untyped pipelines (`object`) are not supported to ensure type safety and avoid serialization issues.

```csharp
// ✅ SUPPORTED
var typedPipeline = new ResiliencePipelineBuilder<string>()
    .AddHybridCache(options)
    .Build();

// ❌ NOT SUPPORTED
var untypedPipeline = new ResiliencePipelineBuilder()
    .AddHybridCache(options) // Compile error - no extension method
    .Build();
```

## 📋 Requirements

- .NET 9.0 or later
- `Polly.Core` 8.0+
- `Microsoft.Extensions.Caching.Hybrid` 9.3.0+

## 🤝 Contributing

Contributions are welcome! Please:

1. Fork the repo
2. Create a feature branch
3. Add tests for new features
4. Ensure all tests pass
5. Submit a PR

## 📜 License

This project is licensed under the [BSD-3-Clause License](LICENSE) - same as Polly.

## 🙏 Acknowledgments

- [Polly Project](https://github.com/App-vNext/Polly) - The resilience and transient-fault-handling library
- [Martin Costello](https://github.com/martincostello) - For valuable feedback and guidance

## 📝 Related Links

- [Polly Documentation](https://www.pollydocs.org/)
- [HybridCache Documentation](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/hybrid)
- [Polly Contrib](https://github.com/Polly-Contrib)

---

**Note**: This is a community-maintained package and not an official part of Polly.Core.
