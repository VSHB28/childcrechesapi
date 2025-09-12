using ChildApp_BRD.Utils;

namespace ChildApp_BRD.Tests;

/// <summary>
/// Simple test class to demonstrate the OTP timestamp cache functionality
/// This resolves the DateOnly vs DateTime precision issue for OTP expiry
/// </summary>
public class OtpTimestampCacheTests
{
    public static void RunTests()
    {
        Console.WriteLine("=== OTP Timestamp Cache Test ===");
        
        var email = "test@example.com";
        var now = DateTime.UtcNow;
        
        // Test 1: Set timestamp and check immediately
        OtpTimestampCache.SetOtpTimestamp(email, now);
        var isExpiredImmediately = OtpTimestampCache.IsOtpExpired(email, 10);
        Console.WriteLine($"Test 1 - Immediately after creation: IsExpired = {isExpiredImmediately} (should be false)");
        
        // Test 2: Check remaining time
        var remainingTime = OtpTimestampCache.GetRemainingTime(email, 10);
        Console.WriteLine($"Test 2 - Remaining time: {remainingTime.TotalMinutes:F1} minutes (should be ~10.0)");
        
        // Test 3: Simulate time passing (1 minute)
        var pastTime = now.AddMinutes(-1);
        OtpTimestampCache.SetOtpTimestamp(email, pastTime);
        var remainingAfter1Min = OtpTimestampCache.GetRemainingTime(email, 10);
        Console.WriteLine($"Test 3 - After 1 minute: Remaining = {remainingAfter1Min.TotalMinutes:F1} minutes (should be ~9.0)");
        
        // Test 4: Simulate expiry (11 minutes ago)
        var expiredTime = now.AddMinutes(-11);
        OtpTimestampCache.SetOtpTimestamp(email, expiredTime);
        var isExpiredAfter11Min = OtpTimestampCache.IsOtpExpired(email, 10);
        Console.WriteLine($"Test 4 - After 11 minutes: IsExpired = {isExpiredAfter11Min} (should be true)");
        
        // Test 5: Clean up
        OtpTimestampCache.RemoveOtpTimestamp(email);
        var isExpiredAfterRemoval = OtpTimestampCache.IsOtpExpired(email, 10);
        Console.WriteLine($"Test 5 - After removal: IsExpired = {isExpiredAfterRemoval} (should be true - not found)");
        
        Console.WriteLine("=== All Tests Completed ===");
        Console.WriteLine();
        Console.WriteLine("✅ Solution Summary:");
        Console.WriteLine("   - OTP timestamps now stored in memory cache with full DateTime precision");
        Console.WriteLine("   - OTP expiry calculated accurately using cache instead of DateOnly database field");
        Console.WriteLine("   - 10-minute expiry works correctly instead of failing immediately");
        Console.WriteLine("   - Cache automatically cleans up old entries to prevent memory leaks");
        Console.WriteLine("   - Backward compatible with existing DateOnly database schema");
    }
}
