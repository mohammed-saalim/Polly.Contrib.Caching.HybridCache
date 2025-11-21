using Microsoft.Extensions.DependencyInjection;
using Polly;
using PollyExtensions.HybridCache;
using Shouldly;

namespace PollyExtensions.HybridCache.Tests;

public class HybridCacheResilienceStrategyTests
{
    [Fact]
    public async Task Miss_Caches_Then_Hit()
    {
        var services = new ServiceCollection();
        services.AddHybridCache();
        using var provider = services.BuildServiceProvider();

        var cache = provider.GetRequiredService<global::Microsoft.Extensions.Caching.Hybrid.HybridCache>();

        var options = new HybridCacheStrategyOptions<string>
        {
            Cache = cache,
            Ttl = TimeSpan.FromMinutes(5),
            CacheKeyGenerator = _ => "key-1"
        };

        var pipeline = new ResiliencePipelineBuilder<string>()
            .AddHybridCache(options)
            .Build();

        var r1 = await pipeline.ExecuteAsync(static _ => ValueTask.FromResult("value-1"), CancellationToken.None);
        var r2 = await pipeline.ExecuteAsync(static _ => ValueTask.FromResult("value-2"), CancellationToken.None);

        r1.ShouldBe("value-1");
        r2.ShouldBe("value-1");
    }

    [Fact]
    public async Task SlidingExpiration_True_Caches()
    {
        var services = new ServiceCollection();
        services.AddHybridCache();
        using var provider = services.BuildServiceProvider();

        var cache = provider.GetRequiredService<global::Microsoft.Extensions.Caching.Hybrid.HybridCache>();

        var options = new HybridCacheStrategyOptions<string>
        {
            Cache = cache,
            Ttl = TimeSpan.FromMinutes(5),
            UseSlidingExpiration = true,
            CacheKeyGenerator = _ => "sliding"
        };

        var pipeline = new ResiliencePipelineBuilder<string>()
            .AddHybridCache(options)
            .Build();

        var r1 = await pipeline.ExecuteAsync(static _ => ValueTask.FromResult("s1"), CancellationToken.None);
        var r2 = await pipeline.ExecuteAsync(static _ => ValueTask.FromResult("s2"), CancellationToken.None);

        r1.ShouldBe("s1");
        r2.ShouldBe("s1");
    }

    [Fact]
    public async Task KeyGenerator_Uses_Returned_Key_And_Caches()
    {
        var services = new ServiceCollection();
        services.AddHybridCache();
        using var provider = services.BuildServiceProvider();

        var cache = provider.GetRequiredService<global::Microsoft.Extensions.Caching.Hybrid.HybridCache>();

        var options = new HybridCacheStrategyOptions<string>
        {
            Cache = cache,
            CacheKeyGenerator = _ => "op-key"
        };

        var pipeline = new ResiliencePipelineBuilder<string>()
            .AddHybridCache(options)
            .Build();

        var r1 = await pipeline.ExecuteAsync(static _ => ValueTask.FromResult("v1"), CancellationToken.None);
        var r2 = await pipeline.ExecuteAsync(static _ => ValueTask.FromResult("v2"), CancellationToken.None);

        r1.ShouldBe("v1");
        r2.ShouldBe("v1");
    }

    [Fact]
    public async Task EmptyKey_BypassesCache()
    {
        var services = new ServiceCollection();
        services.AddHybridCache();
        using var provider = services.BuildServiceProvider();

        var cache = provider.GetRequiredService<global::Microsoft.Extensions.Caching.Hybrid.HybridCache>();

        var options = new HybridCacheStrategyOptions<string>
        {
            Cache = cache,
            Ttl = TimeSpan.FromMinutes(5),
            CacheKeyGenerator = _ => string.Empty
        };

        var pipeline = new ResiliencePipelineBuilder<string>()
            .AddHybridCache(options)
            .Build();

        var r1 = await pipeline.ExecuteAsync(static _ => ValueTask.FromResult("x"), CancellationToken.None);
        var r2 = await pipeline.ExecuteAsync(static _ => ValueTask.FromResult("y"), CancellationToken.None);

        r1.ShouldBe("x");

        // HybridCache bypasses caching for empty keys
        r2.ShouldBe("y");
    }

    [Fact]
    public void Options_Defaults_Are_Documented()
    {
        var options = new HybridCacheStrategyOptions<string>();
        options.Ttl.ShouldBe(TimeSpan.FromMinutes(5));
        options.UseSlidingExpiration.ShouldBeFalse();
    }

    [Fact]
    public async Task ValueFactory_Propagates_Callback_Exception()
    {
        var services = new ServiceCollection();
        services.AddHybridCache();
        using var provider = services.BuildServiceProvider();

        var cache = provider.GetRequiredService<global::Microsoft.Extensions.Caching.Hybrid.HybridCache>();

        var options = new HybridCacheStrategyOptions<string>
        {
            Cache = cache,
            CacheKeyGenerator = _ => "err-key"
        };

        var pipeline = new ResiliencePipelineBuilder<string>()
            .AddHybridCache(options)
            .Build();

        await Should.ThrowAsync<InvalidOperationException>(async () =>
        {
            _ = await pipeline.ExecuteAsync(
                static _ => new ValueTask<string>(Task.FromException<string>(new InvalidOperationException("boom"))),
                CancellationToken.None);
        });
    }

    [Fact]
    public async Task DefaultKeyGenerator_NullOperationKey_BypassesCache()
    {
        var services = new ServiceCollection();
        services.AddHybridCache();
        using var provider = services.BuildServiceProvider();
        var cache = provider.GetRequiredService<global::Microsoft.Extensions.Caching.Hybrid.HybridCache>();

        var options = new HybridCacheStrategyOptions<string>
        {
            Cache = cache,
            CacheKeyGenerator = null // default generator -> OperationKey (null)
        };

        var pipeline = new ResiliencePipelineBuilder<string>()
            .AddHybridCache(options)
            .Build();

        var r1 = await pipeline.ExecuteAsync(static _ => ValueTask.FromResult("v"), CancellationToken.None);
        var r2 = await pipeline.ExecuteAsync(static _ => ValueTask.FromResult("w"), CancellationToken.None);

        // Default generator returns null -> HybridCache bypasses caching
        r1.ShouldBe("v");
        r2.ShouldBe("w");
    }

    [Fact]
    public void NullCache_Throws_ValidationException()
    {
        var options = new HybridCacheStrategyOptions<string>
        {
            Cache = null
        };

        var builder = new ResiliencePipelineBuilder<string>();
        Should.Throw<System.ComponentModel.DataAnnotations.ValidationException>(() =>
            builder.AddHybridCache(options).Build());
    }

    [Fact]
    public async Task TypedPipeline_String_Caches_Correctly()
    {
        var services = new ServiceCollection();
        services.AddHybridCache();
        using var provider = services.BuildServiceProvider();

        var cache = provider.GetRequiredService<global::Microsoft.Extensions.Caching.Hybrid.HybridCache>();

        var options = new HybridCacheStrategyOptions<string>
        {
            Cache = cache,
            CacheKeyGenerator = _ => "typed-string"
        };

        var pipeline = new ResiliencePipelineBuilder<string>()
            .AddHybridCache(options)
            .Build();

        var result1 = await pipeline.ExecuteAsync(static _ => ValueTask.FromResult("typed-value-1"));
        var result2 = await pipeline.ExecuteAsync(static _ => ValueTask.FromResult("typed-value-2"));

        result1.ShouldBe("typed-value-1");
        result2.ShouldBe("typed-value-1");
        result1.ShouldBeOfType<string>();
        result2.ShouldBeOfType<string>();
    }

    [Fact]
    public async Task TypedPipeline_ComplexType_Caches_Correctly()
    {
        var services = new ServiceCollection();
        services.AddHybridCache();
        using var provider = services.BuildServiceProvider();

        var cache = provider.GetRequiredService<global::Microsoft.Extensions.Caching.Hybrid.HybridCache>();

        var options = new HybridCacheStrategyOptions<MyComplexType>
        {
            Cache = cache,
            CacheKeyGenerator = _ => "complex-type"
        };

        var pipeline = new ResiliencePipelineBuilder<MyComplexType>()
            .AddHybridCache(options)
            .Build();

        var obj1 = new MyComplexType { Id = 1, Name = "First" };
        var obj2 = new MyComplexType { Id = 2, Name = "Second" };

        var result1 = await pipeline.ExecuteAsync(_ => ValueTask.FromResult(obj1));
        var result2 = await pipeline.ExecuteAsync(_ => ValueTask.FromResult(obj2));

        // First result should be cached
        result1.Id.ShouldBe(1);
        result1.Name.ShouldBe("First");

        // Second execution should return cached value
        result2.Id.ShouldBe(1);
        result2.Name.ShouldBe("First");
    }

    [Fact]
    public async Task TypedPipeline_IntegerType_Caches_Correctly()
    {
        var services = new ServiceCollection();
        services.AddHybridCache();
        using var provider = services.BuildServiceProvider();

        var cache = provider.GetRequiredService<global::Microsoft.Extensions.Caching.Hybrid.HybridCache>();

        var options = new HybridCacheStrategyOptions<int>
        {
            Cache = cache,
            CacheKeyGenerator = _ => "int-key"
        };

        var pipeline = new ResiliencePipelineBuilder<int>()
            .AddHybridCache(options)
            .Build();

        var result1 = await pipeline.ExecuteAsync(static _ => ValueTask.FromResult(42));
        var result2 = await pipeline.ExecuteAsync(static _ => ValueTask.FromResult(99));

        result1.ShouldBe(42);
        result2.ShouldBe(42); // Cached value
    }

    private class MyComplexType
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}

