using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ChildApp_BRD.DTOs
{
    /// <summary>
    /// Main DTO for Gender
    /// </summary>
    public class GenderDto
    {
        public int GenderId { get; set; }
        public string GenderName { get; set; } = string.Empty;
    }
    /// <summary>
    /// Create DTO for Gender
    /// </summary>
    public class CreateGenderDto
    {
        public string GenderName { get; set; } = string.Empty;
    }
    /// <summary>
    /// Update DTO for Gender
    /// </summary>
    public class UpdateGenderDto
    {
        public int GenderId { get; set; }
        public string GenderName { get; set; } = string.Empty;
    }
}
