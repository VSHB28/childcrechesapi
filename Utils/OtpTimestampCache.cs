using System.Collections.Concurrent;

namespace ChildCreches.Utils;

/// <summary>
/// Cache for storing OTP creation timestamps with proper DateTime precision
/// This solves the DateOnly limitation in the database model
/// </summary>
public class OtpTimestampCache
{
    private static readonly ConcurrentDictionary<string, DateTime> _otpTimestamps = new();
    private static readonly object _cleanupLock = new object();
    private static DateTime _lastCleanup = DateTime.UtcNow;

    /// <summary>
    /// Store OTP creation timestamp for an email
    /// </summary>
    /// <param name="email">Email address</param>
    /// <param name="timestamp">Creation timestamp</param>
    public static void SetOtpTimestamp(string email, DateTime timestamp)
    {
        _otpTimestamps[email.ToLower()] = timestamp;
        CleanupExpiredEntries();
    }

    /// <summary>
    /// Get OTP creation timestamp for an email
    /// </summary>
    /// <param name="email">Email address</param>
    /// <returns>Creation timestamp or null if not found</returns>
    public static DateTime? GetOtpTimestamp(string email)
    {
        return _otpTimestamps.TryGetValue(email.ToLower(), out var timestamp) ? timestamp : null;
    }

    /// <summary>
    /// Remove OTP timestamp for an email
    /// </summary>
    /// <param name="email">Email address</param>
    public static void RemoveOtpTimestamp(string email)
    {
        _otpTimestamps.TryRemove(email.ToLower(), out _);
    }

    /// <summary>
    /// Check if OTP has expired based on cached timestamp
    /// </summary>
    /// <param name="email">Email address</param>
    /// <param name="expiryMinutes">Expiry time in minutes</param>
    /// <returns>True if expired or not found</returns>
    public static bool IsOtpExpired(string email, int expiryMinutes = 10)
    {
        var timestamp = GetOtpTimestamp(email);
        if (!timestamp.HasValue)
            return true; // No timestamp found, consider expired

        var expiryTime = timestamp.Value.AddMinutes(expiryMinutes);
        return DateTime.UtcNow > expiryTime;
    }

    /// <summary>
    /// Cleanup expired entries to prevent memory leaks
    /// </summary>
    private static void CleanupExpiredEntries()
    {
        lock (_cleanupLock)
        {
            // Only cleanup every 5 minutes to avoid performance issues
            if (DateTime.UtcNow.Subtract(_lastCleanup).TotalMinutes < 5)
                return;

            var cutoffTime = DateTime.UtcNow.AddHours(-1); // Remove entries older than 1 hour
            var expiredKeys = _otpTimestamps
                .Where(kvp => kvp.Value < cutoffTime)
                .Select(kvp => kvp.Key)
                .ToList();

            foreach (var key in expiredKeys)
            {
                _otpTimestamps.TryRemove(key, out _);
            }

            _lastCleanup = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Get remaining time for OTP expiry
    /// </summary>
    /// <param name="email">Email address</param>
    /// <param name="expiryMinutes">Expiry time in minutes</param>
    /// <returns>Remaining time or TimeSpan.Zero if expired</returns>
    public static TimeSpan GetRemainingTime(string email, int expiryMinutes = 10)
    {
        var timestamp = GetOtpTimestamp(email);
        if (!timestamp.HasValue)
            return TimeSpan.Zero;

        var expiryTime = timestamp.Value.AddMinutes(expiryMinutes);
        var remaining = expiryTime - DateTime.UtcNow;
        
        return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
    }
}
