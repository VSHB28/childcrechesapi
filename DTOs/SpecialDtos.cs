using System.ComponentModel.DataAnnotations;

namespace ChildApp_BRD.DTOs
{
    /// <summary>
    /// DTO for assigning roles to users
    /// </summary>
    public class AssignRoleDto
    {
        [Required]
        public int UserId { get; set; }
        
        [Required]
        public int RoleId { get; set; }
    }

    /// <summary>
    /// DTO for assigning menu permissions to users
    /// </summary>
    public class AssignMenuPermissionDto
    {
        [Required]
        public int UserId { get; set; }
        
        [Required]
        public int MenuId { get; set; }
        
        public bool CanCreate { get; set; }
        public bool CanRead { get; set; } = true;
        public bool CanUpdate { get; set; }
        public bool CanDelete { get; set; }
        
        // Legacy properties for backward compatibility
        public bool CanView 
        { 
            get => CanRead; 
            set => CanRead = value; 
        }
        
        public bool CanEdit 
        { 
            get => CanUpdate; 
            set => CanUpdate = value; 
        }
    }
}
