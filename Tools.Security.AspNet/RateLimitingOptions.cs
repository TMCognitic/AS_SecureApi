namespace Tools.Security.AspNet
{
    public class RateLimitingOptions
    {
        /// <summary>
        /// Maximum number of requests allowed from a single source per minute.
        /// </summary>
        public int MaxRequestsPerMinute { get; set; } = 60;

        /// <summary>
        /// Duration in minutes for which a source is blocked after exceeding the limit.
        /// </summary>
        public int BlockDurationMinutes { get; set; } = 15;
    }
}