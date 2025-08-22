using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ChildApp_BRD.DTOs
{
    /// <summary>
    /// Main DTO for ExceptionLog
    /// </summary>
    public class ExceptionLogDto
    {
        public int ExceptionLogId { get; set; }
        public int? UserId { get; set; }
        public string ExceptionType { get; set; } = string.Empty;
        public string ExceptionMessage { get; set; } = string.Empty;
        public string? StackTrace { get; set; }
        public string? RequestUrl { get; set; }
        public string? HttpMethod { get; set; }
        public string? UserAgent { get; set; }
        public string? IpAddress { get; set; }
        public string CreatedAt { get; set; } = string.Empty;
    }
    /// <summary>
    /// Create DTO for ExceptionLog
    /// </summary>
    public class CreateExceptionLogDto
    {
        public int? UserId { get; set; }
        public string ExceptionType { get; set; } = string.Empty;
        public string ExceptionMessage { get; set; } = string.Empty;
        public string? StackTrace { get; set; }
        public string? RequestUrl { get; set; }
        public string? HttpMethod { get; set; }
        public string? UserAgent { get; set; }
        public string? IpAddress { get; set; }
        [Required]
        public string CreatedAt { get; set; } = string.Empty;
    }
    /// <summary>
    /// Update DTO for ExceptionLog
    /// </summary>
    public class UpdateExceptionLogDto
    {
        public int ExceptionLogId { get; set; }
        public int? UserId { get; set; }
        public string ExceptionType { get; set; } = string.Empty;
        public string ExceptionMessage { get; set; } = string.Empty;
        public string? StackTrace { get; set; }
        public string? RequestUrl { get; set; }
        public string? HttpMethod { get; set; }
        public string? UserAgent { get; set; }
        public string? IpAddress { get; set; }
        [Required]
        public string CreatedAt { get; set; } = string.Empty;
    }
}
