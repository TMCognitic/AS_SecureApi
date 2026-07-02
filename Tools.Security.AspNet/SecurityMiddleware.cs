using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;

namespace Tools.Security.AspNet;

internal class SecurityMiddleware(RequestDelegate next,
    ILogger<SecurityMiddleware> logger,
    SecurityOptionsBuilder options,
    IDistributedCache distributedCache)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "/";
        var method = context.Request.Method;

        // 1. Vérification du nombre de requêtes envoyée par le client
        if (options.RaterLimitEnable && !await CheckRateLimiting(context))
        {
            logger.LogWarning("Request blocked by rate limiting for {IP} {Method} {Path}", context.Connection.RemoteIpAddress?.ToString(), method, path);
            return;
        }

        // 2. Validation des en-têtes
        if (!await ValidateHeaders(context))
        {
            logger.LogWarning("Request blocked by personal header verification for {Method} {Path}", method, path);
            return; // on n'appelle PAS _next() -> la pipeline s'arrête ici
        }

        // Pas d'erreur, on continue
        await next(context);
    }

    private async Task<bool> ValidateHeaders(HttpContext context)
    {
        if (options.Headers.Length > 0)
        {
            foreach (HeaderInfo header in options.Headers)
            {
                if (!context.Request.Headers.TryGetValue(header.Name, out var headerValue) || string.IsNullOrWhiteSpace(headerValue))
                {
                    logger.LogWarning($"Requête rejetée : header '{header.Name}' manquant.");

                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(new
                    {
                        error = $"Le header '{header.Name}' est requis."
                    });
                    return false; 
                }
                else if (header.Validator is not null && !header.Validator(headerValue!))
                {
                    logger.LogWarning($"Requête rejetée : la validation du header '{header.Name}' a échouée.");

                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(new
                    {
                        error = $"la validation du header '{header.Name}' a échouée"
                    });
                    return false; 
                }
            }
        }

        return true;
    }

    private async Task<bool> CheckRateLimiting(HttpContext context)
    {
        string ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        string key = $"rate_limit:{ip}";
        int count = await ReadFromCache(key);

        if (count <= options.RateLimiting.MaxRequestsPerMinute)
        {
            await StoreInCache(key, count);
            return true;
        }
        else
        {
            await StoreInCache(key, count, options.RateLimiting.BlockDurationMinutes);

            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new
            {
                error = $"Limite de requêtes atteinte!"
            });

            return false;
        }
    }

    private async Task<int> ReadFromCache(string key)
    {
        byte[] value = await distributedCache.GetAsync(key) ?? BitConverter.GetBytes(0);
        return BitConverter.ToInt32(value) + 1;
    }

    private async Task StoreInCache(string key, int count, int timeout = 1)
    {
        await distributedCache.SetAsync(key,
            BitConverter.GetBytes(count),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(timeout)
            });
    }
}