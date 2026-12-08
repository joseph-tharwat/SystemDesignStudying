using System.Threading.RateLimiting;

namespace RateLimeter
{
    public static class RateLimiterMiddleware
    {
        public static IServiceCollection RateLimiterConfig(this IServiceCollection services)
        {

            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                AddGlobalPolicy(options);
                AddTokenBuketPolicy(options);
                AddConcurrencyPolicy(options);
                AddLeakingBucketPolicy(options);
                AddSlidingWindowPolicy(options);
                
                AddRejectionBehaviour(options);

            });

            return services;
        }

        private static void AddGlobalPolicy(Microsoft.AspNetCore.RateLimiting.RateLimiterOptions options)
        {
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknoun", //limit each user/ip
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 20, //no of requests
                        QueueLimit = 0, // if the request will wait not automatic rejected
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

        private static void AddSlidingWindowPolicy(Microsoft.AspNetCore.RateLimiting.RateLimiterOptions options)
        {
            options.AddPolicy("SlidingWindow", httpContext =>
                RateLimitPartition.GetSlidingWindowLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    key => new SlidingWindowRateLimiterOptions
                    {
                        PermitLimit = 5,
                        Window = TimeSpan.FromSeconds(12),
                        SegmentsPerWindow = 3 // the window is divided into 3 parts. whenever the request comes, the limter check its segment and two previous segments also to check if we reach the limit of not
                    }
                )
            );
        }

        private static void AddLeakingBucketPolicy(Microsoft.AspNetCore.RateLimiting.RateLimiterOptions options)
        {
            options.AddPolicy("LeakingBucket", httpContext =>
                                RateLimitPartition.GetTokenBucketLimiter(
                                    httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                                    key => new TokenBucketRateLimiterOptions
                                    {
                                        TokenLimit = 2,
                                        TokensPerPeriod = 2,
                                        ReplenishmentPeriod = TimeSpan.FromSeconds(1),
                                        QueueLimit = 5  //now these options make this almos like Leaking Bucket approach; Every period(1 sec) process a fixed number of requests(2) from the queue 
                                    }
                                )
                            );
        }

        private static void AddConcurrencyPolicy(Microsoft.AspNetCore.RateLimiting.RateLimiterOptions options)
        {
            options.AddPolicy("Concurrency", httpContext =>
                                RateLimitPartition.GetConcurrencyLimiter(
                                    httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                                    key => new ConcurrencyLimiterOptions
                                    {
                                        PermitLimit = 3, //3 concurrent requests could run 
                                        QueueLimit = 5
                                    }
                                )
                            );
        }

        private static void AddTokenBuketPolicy(Microsoft.AspNetCore.RateLimiting.RateLimiterOptions options)
        {
            options.AddPolicy("TokenBucket", httpContext =>
                RateLimitPartition.GetTokenBucketLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    key => new TokenBucketRateLimiterOptions
                    {
                        ReplenishmentPeriod = TimeSpan.FromSeconds(7),
                        TokensPerPeriod = 3,   // 3 token each 10 sec => 1 token each 3.3 sec
                        TokenLimit = 9
                    }
                )
            );
        }

    }


}
