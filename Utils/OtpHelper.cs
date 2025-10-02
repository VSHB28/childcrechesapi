namespace ChildCreches.Utils;

public static class OtpHelper
{
    private static readonly Random _random = new Random();

    /// <summary>
    /// Generate a random OTP of specified length
    /// </summary>
    /// <param name="length">Length of OTP (default 6)</param>
    /// <returns>Generated OTP as string</returns>
    public static string GenerateOtp(int length = 6)
    {
        const string digits = "0123456789";
        var otp = new char[length];
        
        for (int i = 0; i < length; i++)
        {
            otp[i] = digits[_random.Next(digits.Length)];
        }
        
        return new string(otp);
    }

    /// <summary>
    /// Generate a numeric OTP that can be stored as decimal
    /// </summary>
    /// <param name="length">Length of OTP (default 6)</param>
    /// <returns>Generated OTP as decimal</returns>
    public static decimal GenerateNumericOtp(int length = 6)
    {
        // For testing purposes, return a fixed OTP
        return 123456;
        
        // Original random generation (commented out for testing)
        // var otpString = GenerateOtp(length);
        // return decimal.Parse(otpString);
    }

    /// <summary>
    /// Validate if the provided OTP matches the stored OTP
    /// </summary>
    /// <param name="providedOtp">OTP provided by user</param>
    /// <param name="storedOtp">OTP stored in database</param>
    /// <returns>True if OTP matches</returns>
    public static bool ValidateOtp(string providedOtp, decimal? storedOtp)
    {
        if (storedOtp == null || string.IsNullOrEmpty(providedOtp))
            return false;

        return decimal.TryParse(providedOtp, out var providedDecimal) && 
               providedDecimal == storedOtp.Value;
    }

    /// <summary>
    /// Check if OTP has expired based on cached timestamp
    /// Uses OtpTimestampCache to get precise DateTime instead of DateOnly limitation
    /// </summary>
    /// <param name="email">Email address associated with the OTP</param>
    /// <param name="expiryMinutes">Expiry time in minutes (default 10)</param>
    /// <returns>True if OTP has expired</returns>
    public static bool IsOtpExpired(string email, int expiryMinutes = 10)
    {
        return OtpTimestampCache.IsOtpExpired(email, expiryMinutes);
    }

    /// <summary>
    /// Check if OTP has expired based on creation time (fallback for DateOnly fields)
    /// Note: Due to DateOnly limitation, we use a day-based expiry approach
    /// </summary>
    /// <param name="CreatedAt">When the OTP was created (DateOnly from DB)</param>
    /// <param name="expiryMinutes">Expiry time in minutes (not used due to DateOnly limitation)</param>
    /// <returns>True if OTP has expired</returns>
    public static bool IsOtpExpiredFallback(DateOnly CreatedAt, int expiryMinutes = 10)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        
        // For DateOnly, we'll consider OTPs valid for the entire day they were created
        // This is a limitation of using DateOnly instead of DateTime
        return CreatedAt < today;
    }

    /// <summary>
    /// Get OTP expiry time
    /// </summary>
    /// <param name="CreatedAt">When the OTP was created</param>
    /// <param name="expiryMinutes">Expiry time in minutes (default 10)</param>
    /// <returns>Expiry DateTime</returns>
    public static DateTime GetOtpExpiryTime(DateOnly CreatedAt, int expiryMinutes = 10)
    {
        var createdDateTime = CreatedAt.ToDateTime(TimeOnly.MinValue);
        return createdDateTime.AddMinutes(expiryMinutes);
    }
}
