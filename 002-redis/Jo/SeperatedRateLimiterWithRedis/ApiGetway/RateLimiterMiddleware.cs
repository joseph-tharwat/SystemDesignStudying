using RedisRateLimiting;
using StackExchange.Redis;
using System.Threading.RateLimiting;

namespace RateLimeter
{
    public static class RateLimiterMiddleware
    {
        public static IServiceCollection RateLimiterConfig(this IServiceCollection services,IConnectionMultiplexer redis)
        {

            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                AddGlobalPolicy(options,redis);
                AddTokenBuketPolicy(options, redis);
                AddConcurrencyPolicy(options, redis);
                AddLeakingBucketPolicy(options, redis);
                AddSlidingWindowPolicy(options, redis);
                
                AddRejectionBehaviour(options);

            });

            return services;
        }

        private static void AddGlobalPolicy(Microsoft.AspNetCore.RateLimiting.RateLimiterOptions options, IConnectionMultiplexer redis)
        {
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                RedisRateLimitPartition.GetFixedWindowRateLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknoun", //limit each user/ip
                    factory: _ => new RedisFixedWindowRateLimiterOptions
                    {
                        ConnectionMultiplexerFactory = () => redis,
                        PermitLimit = 20, //no of requests
                        Window = TimeSpan.FromSeconds(10) // time window
                    }));
        }

        private static void AddRejectionBehaviour(Microsoft.AspNetCore.RateLimiting.RateLimiterOptions options)
        {
            options.OnRejected = async (context, _) =>
            {
                var response = "Too many requests. Please try again later. ";
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter = retryAfter.ToString();
                }
                if (context.Lease.TryGetMetadata(MetadataName.ReasonPhrase, out var reason))
                {
                    response += reason;
                }
                await context.HttpContext.Response.WriteAsync(response);
            };
        }

        private static void AddSlidingWindowPolicy(Microsoft.AspNetCore.RateLimiting.RateLimiterOptions options, IConnectionMultiplexer redis)
        {
            options.AddPolicy("SlidingWindow", httpContext =>
                RedisRateLimitPartition.GetSlidingWindowRateLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    key => new RedisSlidingWindowRateLimiterOptions
                    {
                        ConnectionMultiplexerFactory = () => redis,
                        PermitLimit = 5,
                        Window = TimeSpan.FromSeconds(12)
                    }
                )
            );
        }

        private static void AddLeakingBucketPolicy(Microsoft.AspNetCore.RateLimiting.RateLimiterOptions options, IConnectionMultiplexer redis)
        {
            options.AddPolicy("LeakingBucket", httpContext =>
                RedisRateLimitPartition.GetTokenBucketRateLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    key => new RedisTokenBucketRateLimiterOptions
                    {
                        ConnectionMultiplexerFactory = ()=>redis,
                        TokenLimit = 2,
                        TokensPerPeriod = 2,
                        ReplenishmentPeriod = TimeSpan.FromSeconds(1),
                    }
                )
            );
        }

        private static void AddConcurrencyPolicy(Microsoft.AspNetCore.RateLimiting.RateLimiterOptions options, IConnectionMultiplexer redis)
        {
            options.AddPolicy("Concurrency", httpContext =>
                RedisRateLimitPartition.GetConcurrencyRateLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    key => new RedisConcurrencyRateLimiterOptions
                    {
                        ConnectionMultiplexerFactory= ()=>redis,
                        PermitLimit = 3, //3 concurrent requests could run 
                        QueueLimit = 5
                    }
                )
            );
        }

        private static void AddTokenBuketPolicy(Microsoft.AspNetCore.RateLimiting.RateLimiterOptions options, IConnectionMultiplexer redis)
        {
            options.AddPolicy("TokenBucket", httpContext =>
                RedisRateLimitPartition.GetTokenBucketRateLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    key => new RedisTokenBucketRateLimiterOptions
                    {
                        ConnectionMultiplexerFactory = ()=>redis,
                        ReplenishmentPeriod = TimeSpan.FromSeconds(7),
                        TokensPerPeriod = 3,   // 3 token each 10 sec => 1 token each 3.3 sec
                        TokenLimit = 9
                    }
                )
            );
        }

    }


}
