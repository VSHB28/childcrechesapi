namespace ChildApp_BRD.DTOs
{
    public class UserPermissionDto
    {
        public int UserId { get; set; }
        public int? RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public int MenuId { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public string? MenuUrl { get; set; }
        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }

    public class UserMenuPermissionDto
    {
        public int MenuId { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public string? MenuUrl { get; set; }
        public string? MenuIcon { get; set; }
        public PermissionFlagsDto Permissions { get; set; } = new();
    }

    public class PermissionFlagsDto
    {
        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }

        public List<string> GetAllowedActions()
        {
            var actions = new List<string>();
            if (CanView) actions.Add("view");
            if (CanCreate) actions.Add("create");
            if (CanEdit) actions.Add("edit");
            if (CanDelete) actions.Add("delete");
            return actions;
        }

        public bool HasAnyPermission => CanView || CanCreate || CanEdit || CanDelete;
    }

    public class MenuHierarchyDto
    {
        public int MenuId { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public string? MenuUrl { get; set; }
        public string? MenuIcon { get; set; }
        public int DisplayOrder { get; set; }
        public int? ParentMenuId { get; set; }
        public bool IsActive { get; set; }
        public List<MenuHierarchyDto> Children { get; set; } = new();
        public PermissionFlagsDto? UserPermissions { get; set; }

        public bool HasChildren => Children.Any();
        public bool IsParentMenu => ParentMenuId == null;
    }

    public class RolePermissionSummaryDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public List<RoleDto> Roles { get; set; } = new();
        public List<UserMenuPermissionDto> MenuPermissions { get; set; } = new();
        public Dictionary<string, List<string>> UrlPermissions { get; set; } = new();

        public bool HasRole(string roleName) => 
            Roles.Any(r => string.Equals(r.RoleName, roleName, StringComparison.OrdinalIgnoreCase));

        public bool CanAccess(string url, string action = "view") =>
            UrlPermissions.ContainsKey(url) && UrlPermissions[url].Contains(action.ToLower());
    }

    public class PermissionCheckRequest
    {
        public int UserId { get; set; }
        public string MenuUrl { get; set; } = string.Empty;
        public string Action { get; set; } = "view";
    }

    public class PermissionCheckResponse
    {
        public bool IsAuthorized { get; set; }
        public string? Reason { get; set; }
        public List<string> RequiredRoles { get; set; } = new();
        public List<string> UserRoles { get; set; } = new();
    }

    public class BulkPermissionCheckRequest
    {
        public int UserId { get; set; }
        public List<PermissionItem> Permissions { get; set; } = new();
    }

    public class PermissionItem
    {
        public string MenuUrl { get; set; } = string.Empty;
        public string Action { get; set; } = "view";
        public string? Identifier { get; set; }
    }

    public class BulkPermissionCheckResponse
    {
        public int UserId { get; set; }
        public Dictionary<string, bool> Results { get; set; } = new();
        public List<string> FailedChecks { get; set; } = new();
    }
}