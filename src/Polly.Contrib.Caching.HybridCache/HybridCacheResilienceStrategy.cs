using Microsoft.Extensions.Caching.Hybrid;
using Polly;

namespace PollyExtensions.HybridCache;

internal sealed class HybridCacheResilienceStrategy<TResult> : ResilienceStrategy<TResult>
{
    private readonly global::Microsoft.Extensions.Caching.Hybrid.HybridCache _cache;
    private readonly Func<ResilienceContext, string?> _keyGenerator;
    private readonly HybridCacheEntryOptions _cacheOptions;

    public HybridCacheResilienceStrategy(HybridCacheStrategyOptions<TResult> options)
    {
        Guard.NotNull(options);
        _cache = options.Cache!;
        _keyGenerator = options.CacheKeyGenerator ?? (static ctx => ctx.OperationKey);

        _cacheOptions = new HybridCacheEntryOptions
        {
            Expiration = options.UseSlidingExpiration ? null : options.Ttl,
            LocalCacheExpiration = options.UseSlidingExpiration ? options.Ttl : null,
        };
    }

    protected override async ValueTask<Outcome<TResult>> ExecuteCore<TState>(
        Func<ResilienceContext, TState, ValueTask<Outcome<TResult>>> callback,
        ResilienceContext context,
        TState state)
    {
        var key = _keyGenerator(context) ?? string.Empty;

        var result = await _cache.GetOrCreateAsync(
            key,
            async (_) =>
            {
                var outcome = await callback(context, state).ConfigureAwait(context.ContinueOnCapturedContext);
                outcome.ThrowIfException();
                return outcome.Result!;
            },
            options: _cacheOptions,
            cancellationToken: context.CancellationToken).ConfigureAwait(context.ContinueOnCapturedContext);

        return Outcome.FromResult(result);
    }
}

