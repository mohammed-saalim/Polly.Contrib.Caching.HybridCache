# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2025-11-21

### Added
- Initial release of `Polly.Contrib.Caching.HybridCache`
- Support for typed resilience pipelines (`ResiliencePipelineBuilder<TResult>`)
- Integration with Microsoft.Extensions.Caching.Hybrid (NET 9+)
- Configurable TTL (Time-To-Live) for cached entries
- Sliding expiration support
- Custom cache key generation via `CacheKeyGenerator` delegate
- Full support for complex types and primitive types
- 100% test coverage

### Features
- **Type-Safe**: Works exclusively with typed resilience pipelines for better type safety
- **HybridCache Integration**: Leverages Microsoft's modern caching library
- **Flexible Key Generation**: Custom key generators or use `OperationKey`
- **Configurable Expiration**: Control both absolute and sliding expiration
- **Production Ready**: Thoroughly tested with comprehensive test suite

### Requirements
- .NET 9.0 or later
- Polly.Core 8.0+
- Microsoft.Extensions.Caching.Hybrid 9.3.0+
