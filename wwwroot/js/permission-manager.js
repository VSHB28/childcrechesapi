/**
 * Permission Manager - Client-side permission checking utility
 * Provides easy access to user permissions and roles from JavaScript
 */
class PermissionManager {
    constructor() {
        this.cache = {
            permissions: null,
            roles: null,
            navigation: null,
            lastFetch: null,
            ttl: 5 * 60 * 1000 // 5 minutes cache
        };
        this.baseUrl = '/api/PermissionApi';
    }

    /**
     * Initialize permission manager and cache user data
     */
    async initialize() {
        try {
            await this.refreshCache();
            this.setupAutoRefresh();
            console.log('Permission Manager initialized successfully');
        } catch (error) {
            console.error('Failed to initialize Permission Manager:', error);
        }
    }

    /**
     * Check if user has permission for a specific action on a menu
     */
    async hasPermission(menuUrl, action = 'view') {
        try {
            const response = await fetch(`${this.baseUrl}/check`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': this.getAntiForgeryToken()
                },
                body: JSON.stringify({
                    menuUrl: menuUrl,
                    action: action
                })
            });

            if (!response.ok) {
                throw new Error(`Permission check failed: ${response.statusText}`);
            }

            const result = await response.json();
            return result.isAuthorized;
        } catch (error) {
            console.error('Error checking permission:', error);
            return false;
        }
    }

    /**
     * Check multiple permissions at once
     */
    async checkBulkPermissions(permissions) {
        try {
            const response = await fetch(`${this.baseUrl}/check-bulk`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': this.getAntiForgeryToken()
                },
                body: JSON.stringify({
                    permissions: permissions
                })
            });

            if (!response.ok) {
                throw new Error(`Bulk permission check failed: ${response.statusText}`);
            }

            return await response.json();
        } catch (error) {
            console.error('Error checking bulk permissions:', error);
            return { results: {}, failedChecks: permissions.map(p => p.identifier || `${p.menuUrl}:${p.action}`) };
        }
    }

    /**
     * Check if user has a specific role
     */
    async hasRole(roleName) {
        try {
            const response = await fetch(`${this.baseUrl}/has-role/${encodeURIComponent(roleName)}`);
            
            if (!response.ok) {
                throw new Error(`Role check failed: ${response.statusText}`);
            }

            return await response.json();
        } catch (error) {
            console.error('Error checking role:', error);
            return false;
        }
    }

    /**
     * Check if user can access a specific menu
     */
    async canAccessMenu(menuId, action = 'view') {
        try {
            const response = await fetch(`${this.baseUrl}/can-access-menu/${menuId}?action=${encodeURIComponent(action)}`);
            
            if (!response.ok) {
                throw new Error(`Menu access check failed: ${response.statusText}`);
            }

            return await response.json();
        } catch (error) {
            console.error('Error checking menu access:', error);
            return false;
        }
    }

    /**
     * Get current user's roles (cached)
     */
    async getRoles() {
        await this.ensureCacheValid();
        return this.cache.roles || [];
    }

    /**
     * Get current user's permissions (cached)
     */
    async getPermissions() {
        await this.ensureCacheValid();
        return this.cache.permissions || [];
    }

    /**
     * Get current user's navigation menu (cached)
     */
    async getNavigation() {
        await this.ensureCacheValid();
        return this.cache.navigation || [];
    }

    /**
     * Get comprehensive permission summary
     */
    async getPermissionSummary() {
        try {
            const response = await fetch(`${this.baseUrl}/summary`);
            
            if (!response.ok) {
                throw new Error(`Permission summary failed: ${response.statusText}`);
            }

            return await response.json();
        } catch (error) {
            console.error('Error getting permission summary:', error);
            return null;
        }
    }

    /**
     * Show/hide elements based on permissions
     */
    async manageElementVisibility() {
        // Handle permission-based visibility
        const permissionElements = document.querySelectorAll('[data-permission]');
        
        for (const element of permissionElements) {
            const menuUrl = element.getAttribute('data-permission');
            const action = element.getAttribute('data-action') || 'view';
            
            try {
                const hasPermission = await this.hasPermission(menuUrl, action);
                
                if (hasPermission) {
                    element.style.display = '';
                    element.removeAttribute('disabled');
                } else {
                    element.style.display = 'none';
                    element.setAttribute('disabled', 'disabled');
                }
            } catch (error) {
                console.error(`Error managing visibility for element with permission ${menuUrl}:${action}`, error);
                // On error, hide element for security
                element.style.display = 'none';
            }
        }

        // Handle role-based visibility
        const roleElements = document.querySelectorAll('[data-role]');
        
        for (const element of roleElements) {
            const requiredRole = element.getAttribute('data-role');
            
            try {
                const hasRole = await this.hasRole(requiredRole);
                
                if (hasRole) {
                    element.style.display = '';
                    element.removeAttribute('disabled');
                } else {
                    element.style.display = 'none';
                    element.setAttribute('disabled', 'disabled');
                }
            } catch (error) {
                console.error(`Error managing visibility for element with role ${requiredRole}`, error);
                // On error, hide element for security
                element.style.display = 'none';
            }
        }
    }

    /**
     * Generate action buttons based on permissions
     */
    async generateActionButtons(menuUrl, entityId, entityName = 'item') {
        const permissions = await this.getPermissions();
        const menuPermission = permissions.find(p => 
            p.menuUrl?.toLowerCase().replace(/\/$/, '') === menuUrl.toLowerCase().replace(/\/$/, '')
        );

        if (!menuPermission) {
            return '';
        }

        const buttons = [];

        if (menuPermission.canView) {
            buttons.push(`
                <a href="${menuUrl}/Details/${entityId}" class="btn btn-info btn-sm" title="View ${entityName}">
                    <i class="bi bi-eye"></i> View
                </a>
            `);
        }

        if (menuPermission.canEdit) {
            buttons.push(`
                <a href="${menuUrl}/Edit/${entityId}" class="btn btn-warning btn-sm" title="Edit ${entityName}">
                    <i class="bi bi-pencil"></i> Edit
                </a>
            `);
        }

        if (menuPermission.canDelete) {
            buttons.push(`
                <a href="${menuUrl}/Delete/${entityId}" class="btn btn-danger btn-sm" 
                   title="Delete ${entityName}" 
                   onclick="return confirm('Are you sure you want to delete this ${entityName}?')">
                    <i class="bi bi-trash"></i> Delete
                </a>
            `);
        }

        return `<div class="btn-group" role="group">${buttons.join(' ')}</div>`;
    }

    /**
     * Refresh permission cache
     */
    async refreshCache() {
        try {
            const [roles, permissions, navigation] = await Promise.all([
                this.fetchRoles(),
                this.fetchPermissions(),
                this.fetchNavigation()
            ]);

            this.cache = {
                roles,
                permissions,
                navigation,
                lastFetch: Date.now(),
                ttl: this.cache.ttl
            };
        } catch (error) {
            console.error('Error refreshing permission cache:', error);
            throw error;
        }
    }

    /**
     * Ensure cache is valid, refresh if needed
     */
    async ensureCacheValid() {
        if (!this.cache.lastFetch || (Date.now() - this.cache.lastFetch) > this.cache.ttl) {
            await this.refreshCache();
        }
    }

    /**
     * Setup automatic cache refresh
     */
    setupAutoRefresh() {
        // Refresh cache every 5 minutes
        setInterval(async () => {
            try {
                await this.refreshCache();
            } catch (error) {
                console.error('Auto-refresh failed:', error);
            }
        }, this.cache.ttl);

        // Refresh on page visibility change (when user returns to tab)
        document.addEventListener('visibilitychange', async () => {
            if (!document.hidden) {
                try {
                    await this.refreshCache();
                } catch (error) {
                    console.error('Visibility refresh failed:', error);
                }
            }
        });
    }

    /**
     * Fetch user roles from API
     */
    async fetchRoles() {
        const response = await fetch(`${this.baseUrl}/my-roles`);
        if (!response.ok) throw new Error('Failed to fetch roles');
        return await response.json();
    }

    /**
     * Fetch user permissions from API
     */
    async fetchPermissions() {
        const response = await fetch(`${this.baseUrl}/my-permissions`);
        if (!response.ok) throw new Error('Failed to fetch permissions');
        return await response.json();
    }

    /**
     * Fetch user navigation from API
     */
    async fetchNavigation() {
        const response = await fetch(`${this.baseUrl}/my-navigation`);
        if (!response.ok) throw new Error('Failed to fetch navigation');
        return await response.json();
    }

    /**
     * Get anti-forgery token for POST requests
     */
    getAntiForgeryToken() {
        const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
        return token || '';
    }

    /**
     * Clear permission cache
     */
    clearCache() {
        this.cache = {
            permissions: null,
            roles: null,
            navigation: null,
            lastFetch: null,
            ttl: this.cache.ttl
        };
    }
}

// Global instance
window.permissionManager = new PermissionManager();

// Auto-initialize when DOM is ready
document.addEventListener('DOMContentLoaded', async () => {
    try {
        await window.permissionManager.initialize();
        await window.permissionManager.manageElementVisibility();
    } catch (error) {
        console.error('Failed to initialize permissions:', error);
    }
});

// Utility functions for easy access
window.hasPermission = (menuUrl, action = 'view') => window.permissionManager.hasPermission(menuUrl, action);
window.hasRole = (roleName) => window.permissionManager.hasRole(roleName);
window.canAccessMenu = (menuId, action = 'view') => window.permissionManager.canAccessMenu(menuId, action);