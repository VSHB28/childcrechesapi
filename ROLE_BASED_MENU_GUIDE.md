# Role-Based Menu System Guide

## Overview
The system now supports role-based menu access where each user can see only the menus assigned to their role through the `Tblrolemenu` table.

## Database Structure

### Key Tables:
1. **`Tbluser`** - Users with their assigned role
   - `userid` - Primary key
   - `roleid` - Foreign key to `Mstrole`
   - `email`, `username` - User identification
   - `isactive` - User status

2. **`Mstrole`** - Available roles in the system
   - `roleid` - Primary key
   - `rolename` - Role name (e.g., "Admin", "Manager", "User")
   - `isactive` - Role status

3. **`Mstmenu`** - Available menus/features
   - `menuid` - Primary key
   - `menuname` - Menu display name
   - `menuurl` - Menu route/URL
   - `menuicon` - Icon class for UI
   - `displayorder` - Sort order
   - `parentmenuid` - For hierarchical menus
   - `isactive` - Menu status

4. **`Tblrolemenu`** - Role-Menu mapping with permissions
   - `rolemenuid` - Primary key
   - `roleid` - Foreign key to `Mstrole`
   - `menuid` - Foreign key to `Mstmenu`
   - `canview` - View permission
   - `cancreate` - Create permission
   - `canedit` - Edit permission
   - `candelete` - Delete permission

## API Endpoints

### 1. Get All Menus
```
GET /api/MstMenu
```
Returns all active menus (no role filtering)

### 2. Get Menus by Role ID
```
GET /api/MstMenu/by-role/{roleId}
```
Returns only menus assigned to the specified role where `canview = true`

**Example:**
```
GET /api/MstMenu/by-role/1
```

### 3. Get Menus by User ID
```
GET /api/MstMenu/by-user/{userId}
```
Returns menus for the user based on their assigned role

**Example:**
```
GET /api/MstMenu/by-user/123
```

### 4. Get Current User Menus (Recommended for Frontend)
```
GET /api/MstMenu/my-menus?userId={userId}
```
Convenient endpoint for getting current user's menus after login

**Example:**
```
GET /api/MstMenu/my-menus?userId=123
```

## Sample Usage Flow

### 1. User Login
First, user logs in to get their user information:
```
POST /api/Auth/login
{
  "email": "user@example.com",
  "password": "password"
}
```

Response includes user details with `userId` and `roleId`.

### 2. Get User's Menus
Use the `userId` from login response to get user's accessible menus:
```
GET /api/MstMenu/my-menus?userId=123
```

### 3. Build Dynamic Navigation
Frontend can use the returned menu data to build role-based navigation:

```json
{
  "success": true,
  "message": "User menus retrieved successfully",
  "data": [
    {
      "menuId": 1,
      "menuName": "Dashboard",
      "menuUrl": "/dashboard",
      "menuIcon": "fas fa-home",
      "displayOrder": 1,
      "parentMenuId": null,
      "isActive": true
    },
    {
      "menuId": 2,
      "menuName": "User Management",
      "menuUrl": "/users",
      "menuIcon": "fas fa-users",
      "displayOrder": 2,
      "parentMenuId": null,
      "isActive": true
    }
  ]
}
```

## Sample Data Setup

### 1. Insert Sample Roles
```sql
INSERT INTO mstroles (rolename, isactive) VALUES 
('Admin', true),
('Manager', true),
('User', true);
```

### 2. Insert Sample Menus
```sql
INSERT INTO mstmenus (menuname, menuurl, menuicon, displayorder, parentmenuid, isactive, createdat, createdby) VALUES 
('Dashboard', '/dashboard', 'fas fa-home', 1, NULL, true, CURRENT_DATE, 1),
('User Management', '/users', 'fas fa-users', 2, NULL, true, CURRENT_DATE, 1),
('Reports', '/reports', 'fas fa-chart-bar', 3, NULL, true, CURRENT_DATE, 1),
('Settings', '/settings', 'fas fa-cog', 4, NULL, true, CURRENT_DATE, 1);
```

### 3. Assign Menus to Roles
```sql
-- Admin can access all menus
INSERT INTO tblrolemenus (roleid, menuid, canview, cancreate, canedit, candelete, createdat, createdby) VALUES 
(1, 1, true, true, true, true, CURRENT_DATE, 1), -- Dashboard
(1, 2, true, true, true, true, CURRENT_DATE, 1), -- User Management
(1, 3, true, true, true, true, CURRENT_DATE, 1), -- Reports
(1, 4, true, true, true, true, CURRENT_DATE, 1); -- Settings

-- Manager can access Dashboard, Reports, and Settings
INSERT INTO tblrolemenus (roleid, menuid, canview, cancreate, canedit, candelete, createdat, createdby) VALUES 
(2, 1, true, false, false, false, CURRENT_DATE, 1), -- Dashboard (view only)
(2, 3, true, true, true, false, CURRENT_DATE, 1),   -- Reports
(2, 4, true, false, true, false, CURRENT_DATE, 1);  -- Settings (view & edit)

-- Regular User can only access Dashboard
INSERT INTO tblrolemenus (roleid, menuid, canview, cancreate, canedit, candelete, createdat, createdby) VALUES 
(3, 1, true, false, false, false, CURRENT_DATE, 1); -- Dashboard (view only)
```

### 4. Create Sample Users
```sql
INSERT INTO tblusers (partnerid, roleid, username, email, isemailverified, ismobileverified, passwordhash, salt, isactive, isotpused, createdat, createdby) VALUES 
(1, 1, 'admin', 'admin@example.com', true, false, 'hash1', 'salt1', true, false, CURRENT_DATE, 1),
(1, 2, 'manager', 'manager@example.com', true, false, 'hash2', 'salt2', true, false, CURRENT_DATE, 1),
(1, 3, 'user', 'user@example.com', true, false, 'hash3', 'salt3', true, false, CURRENT_DATE, 1);
```

## Frontend Integration

### React/Angular Example
```javascript
// After successful login
const userId = loginResponse.data.userId;

// Get user's menus
const menuResponse = await fetch(`/api/MstMenu/my-menus?userId=${userId}`);
const userMenus = await menuResponse.json();

// Build navigation menu
const navigation = userMenus.data.map(menu => ({
  name: menu.menuName,
  href: menu.menuUrl,
  icon: menu.menuIcon,
  order: menu.displayOrder
}));

// Sort by display order
navigation.sort((a, b) => a.order - b.order);
```

## Security Notes

1. **Always validate user permissions** on the backend for each API call
2. **Don't rely solely on frontend menu filtering** for security
3. **Use the permission flags** (`canview`, `cancreate`, `canedit`, `candelete`) to control UI elements
4. **Validate userId** parameter to ensure users can only access their own menus

## Testing the Implementation

1. Start the application: `dotnet run`
2. Test the endpoints using the browser or Postman
3. Verify role-based filtering works correctly
4. Check that inactive menus/roles are properly filtered

This implementation provides a complete role-based menu system that can be easily integrated with any frontend framework!
