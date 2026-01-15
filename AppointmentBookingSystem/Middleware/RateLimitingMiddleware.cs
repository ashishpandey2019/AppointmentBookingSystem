namespace AppointmentBookingSystem.Middleware
{
    public class RateLimitingMiddleware
    {
        private readonly RequestDelegate _next;
        private static readonly Dictionary<string, List<DateTime>> _requestHistory = new();
        private static readonly SemaphoreSlim _semaphore = new(1, 1);
        private const int MaxRequests = 100;
        private const int WindowSeconds = 60;

        public RateLimitingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var identifier = context.Request.Path.Value ?? "unknown";
            var clientIp = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var key = $"{clientIp}:{identifier}";

            await _semaphore.WaitAsync();
            try
            {
                if (!_requestHistory.ContainsKey(key))
                {
                    _requestHistory[key] = new List<DateTime>();
                }

                var now = DateTime.UtcNow;
                var windowStart = now.AddSeconds(-WindowSeconds);

                // Remove old requests outside the window
                _requestHistory[key].RemoveAll(x => x < windowStart);

                // Check if limit exceeded
                if (_requestHistory[key].Count >= MaxRequests)
                {
                    context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(new { message = "Too many requests. Please try again later." });
                    return;
                }

                // Add current request
                _requestHistory[key].Add(now);

                // Cleanup old entries to prevent memory issues
                if (_requestHistory.Count > 1000)
                {
                    var oldestKey = _requestHistory.OrderBy(x => x.Value.FirstOrDefault()).First().Key;
                    _requestHistory.Remove(oldestKey);
                }
            }
            finally
            {
                _semaphore.Release();
            }

            await _next(context);
        }
    }
}

