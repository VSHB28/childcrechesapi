/**
 * Modern Dashboard Profile Toggle Manager
 * Handles dynamic profile positioning between header and sidebar
 */

class ProfileToggleManager {
    constructor() {
        this.isProfileInHeader = true;
        this.profileData = null;
        this.animationDuration = 400;
        this.init();
    }

    init() {
        this.createToggleButton();
        this.bindEvents();
        this.loadProfileState();
        console.log('?? Profile Toggle Manager initialized');
    }

    createToggleButton() {
        // Create toggle button
        const toggleBtn = document.createElement('button');
        toggleBtn.id = 'profileToggleBtn';
        toggleBtn.className = 'profile-toggle-btn btn btn-outline-light btn-sm me-2';
        toggleBtn.innerHTML = `
            <i class="bi bi-person-gear me-1"></i>
            <span class="d-none d-md-inline">Toggle Profile</span>
        `;
        toggleBtn.setAttribute('data-tooltip', 'Switch profile position');
        toggleBtn.setAttribute('aria-label', 'Toggle profile position between header and sidebar');

        // Insert toggle button in header
        const userDropdown = document.querySelector('.user-dropdown');
        if (userDropdown) {
            userDropdown.parentNode.insertBefore(toggleBtn, userDropdown);
        }
    }

    bindEvents() {
        // Toggle button click handler
        const toggleBtn = document.getElementById('profileToggleBtn');
        if (toggleBtn) {
            toggleBtn.addEventListener('click', () => this.toggleProfilePosition());
        }

        // Keyboard shortcut: Alt + P
        document.addEventListener('keydown', (e) => {
            if (e.altKey && e.key === 'p') {
                e.preventDefault();
                this.toggleProfilePosition();
            }
        });

        // Responsive handling
        window.addEventListener('resize', () => {
            this.handleResponsiveToggle();
        });
    }

    async toggleProfilePosition() {
        const toggleBtn = document.getElementById('profileToggleBtn');
        if (toggleBtn) {
            toggleBtn.disabled = true;
            toggleBtn.classList.add('loading');
        }

        try {
            if (this.isProfileInHeader) {
                await this.moveProfileToSidebar();
            } else {
                await this.moveProfileToHeader();
            }
            
            this.isProfileInHeader = !this.isProfileInHeader;
            this.saveProfileState();
            this.updateToggleButton();
            this.showNotification();
            
        } catch (error) {
            console.error('Error toggling profile position:', error);
        } finally {
            if (toggleBtn) {
                toggleBtn.disabled = false;
                toggleBtn.classList.remove('loading');
            }
        }
    }

    async moveProfileToSidebar() {
        const headerProfile = document.querySelector('.user-dropdown');
        const sidebar = document.getElementById('sidebar');
        const profileSection = sidebar?.querySelector('.profile-section');

        if (!headerProfile || !sidebar || !profileSection) return;

        // Animate out from header
        headerProfile.style.transition = 'all 0.4s cubic-bezier(0.4, 0, 0.2, 1)';
        headerProfile.style.transform = 'translateY(-20px) scale(0.8)';
        headerProfile.style.opacity = '0';

        await this.wait(200);

        // Create enhanced profile in sidebar
        const enhancedProfile = this.createEnhancedSidebarProfile();
        
        // Hide original profile section
        profileSection.style.transform = 'translateY(-20px) scale(0.8)';
        profileSection.style.opacity = '0';
        
        await this.wait(200);
        
        // Replace with enhanced profile
        profileSection.innerHTML = enhancedProfile;
        profileSection.classList.add('profile-in-sidebar');
        
        // Animate in
        profileSection.style.transition = 'all 0.4s cubic-bezier(0.4, 0, 0.2, 1)';
        profileSection.style.transform = 'translateY(0) scale(1)';
        profileSection.style.opacity = '1';
        
        // Hide header profile
        headerProfile.style.display = 'none';
    }

    async moveProfileToHeader() {
        const headerProfile = document.querySelector('.user-dropdown');
        const sidebar = document.getElementById('sidebar');
        const profileSection = sidebar?.querySelector('.profile-section');

        if (!headerProfile || !sidebar || !profileSection) return;

        // Animate out from sidebar
        profileSection.style.transition = 'all 0.4s cubic-bezier(0.4, 0, 0.2, 1)';
        profileSection.style.transform = 'translateY(-20px) scale(0.8)';
        profileSection.style.opacity = '0';

        await this.wait(200);

        // Restore original profile section
        const originalProfile = this.createOriginalSidebarProfile();
        profileSection.innerHTML = originalProfile;
        profileSection.classList.remove('profile-in-sidebar');
        profileSection.classList.add('profile-in-header');

        // Show header profile
        headerProfile.style.display = 'block';
        headerProfile.style.transition = 'all 0.4s cubic-bezier(0.4, 0, 0.2, 1)';
        headerProfile.style.transform = 'translateY(0) scale(1)';
        headerProfile.style.opacity = '1';

        // Animate sidebar profile back
        await this.wait(100);
        profileSection.style.transform = 'translateY(0) scale(1)';
        profileSection.style.opacity = '1';
    }

    createEnhancedSidebarProfile() {
        const userProfile = window.userProfileData || this.extractUserData();
        
        return `
            <div class="enhanced-profile glass-panel">
                <div class="profile-header d-flex align-items-center mb-3">
                    <div class="profile-avatar floating me-3">
                        ${userProfile.initial}
                    </div>
                    <div class="profile-info flex-grow-1">
                        <h6 class="mb-1 fw-semibold">${userProfile.name}</h6>
                        <small class="text-muted d-flex align-items-center">
                            <span class="status-dot online me-1"></span>
                            ${userProfile.status}
                        </small>
                    </div>
                    <div class="dropdown">
                        <button class="btn btn-sm btn-outline-light dropdown-toggle" data-bs-toggle="dropdown">
                            <i class="bi bi-gear"></i>
                        </button>
                        <ul class="dropdown-menu dropdown-menu-end glass-panel">
                            <li><a class="dropdown-item" href="/AccountMvc/Profile">
                                <i class="bi bi-person-circle me-2"></i>Profile Settings
                            </a></li>
                            <li><a class="dropdown-item" href="/AccountMvc/ChangePassword">
                                <i class="bi bi-key me-2"></i>Change Password
                            </a></li>
                            <li><a class="dropdown-item" href="#" onclick="profileToggleManager.showUserPreferences()">
                                <i class="bi bi-sliders me-2"></i>Preferences
                            </a></li>
                            <li><hr class="dropdown-divider"></li>
                            <li>
                                <form action="/AccountMvc/Logout" method="post" class="d-inline w-100">
                                    <button type="submit" class="dropdown-item text-danger">
                                        <i class="bi bi-box-arrow-right me-2"></i>Logout
                                    </button>
                                </form>
                            </li>
                        </ul>
                    </div>
                </div>
                
                <div class="profile-stats">
                    <div class="row text-center">
                        <div class="col-4">
                            <div class="metric-value text-primary" style="font-size: 1.25rem;">12</div>
                            <div class="metric-label" style="font-size: 0.7rem;">Tasks</div>
                        </div>
                        <div class="col-4">
                            <div class="metric-value text-success" style="font-size: 1.25rem;">98%</div>
                            <div class="metric-label" style="font-size: 0.7rem;">Complete</div>
                        </div>
                        <div class="col-4">
                            <div class="metric-value text-warning" style="font-size: 1.25rem;">3</div>
                            <div class="metric-label" style="font-size: 0.7rem;">Pending</div>
                        </div>
                    </div>
                </div>
                
                <div class="profile-quick-actions mt-3">
                    <div class="d-grid gap-2">
                        <button class="btn btn-primary btn-sm" onclick="profileToggleManager.quickAction('tasks')">
                            <i class="bi bi-list-task me-2"></i>My Tasks
                        </button>
                        <button class="btn btn-outline-primary btn-sm" onclick="profileToggleManager.quickAction('settings')">
                            <i class="bi bi-gear me-2"></i>Quick Settings
                        </button>
                    </div>
                </div>
            </div>
        `;
    }

    createOriginalSidebarProfile() {
        const userProfile = window.userProfileData || this.extractUserData();
        
        return `
            <div class="profile-avatar floating">
                ${userProfile.initial}
            </div>
            <div class="profile-info">
                <h6 class="mb-1">${userProfile.name}</h6>
                <small class="text-muted">
                    <span class="status-dot online me-1"></span><text>Welcome back!</text>
                </small>
            </div>
            
            <div class="mt-3 d-flex justify-content-around">
                <div class="text-center">
                    <div class="metric-value" style="font-size: 1.25rem;">12</div>
                    <div class="metric-label" style="font-size: 0.7rem; color: rgba(255,255,255,0.7);">Tasks</div>
                </div>
                <div class="text-center">
                    <div class="metric-value" style="font-size: 1.25rem;">98%</div>
                    <div class="metric-label" style="font-size: 0.7rem; color: rgba(255,255,255,0.7);">Complete</div>
                </div>
            </div>
        `;
    }

    extractUserData() {
        const userDropdown = document.querySelector('.user-dropdown button span');
        const username = userDropdown?.textContent?.trim() || 'User';
        const initial = username.charAt(0).toUpperCase();
        
        return {
            name: username,
            initial: initial,
            status: 'Online',
            email: 'user@example.com'
        };
    }

    updateToggleButton() {
        const toggleBtn = document.getElementById('profileToggleBtn');
        if (!toggleBtn) return;

        const icon = toggleBtn.querySelector('i');
        const text = toggleBtn.querySelector('span');
        
        if (this.isProfileInHeader) {
            icon.className = 'bi bi-person-gear me-1';
            if (text) text.textContent = 'Move to Sidebar';
            toggleBtn.setAttribute('data-tooltip', 'Move profile to sidebar');
        } else {
            icon.className = 'bi bi-person-up me-1';
            if (text) text.textContent = 'Move to Header';
            toggleBtn.setAttribute('data-tooltip', 'Move profile to header');
        }

        // Add feedback animation
        toggleBtn.style.transform = 'scale(1.1)';
        setTimeout(() => {
            toggleBtn.style.transform = 'scale(1)';
        }, 150);
    }

    showNotification() {
        const message = this.isProfileInHeader 
            ? 'Profile moved to header successfully!' 
            : 'Profile moved to sidebar with enhanced features!';
            
        if (window.showNotification) {
            window.showNotification(message, 'success', 3000);
        }
    }

    handleResponsiveToggle() {
        // Auto-adjust profile position based on screen size
        if (window.innerWidth <= 768 && !this.isProfileInHeader) {
            // On mobile, prefer header position
            setTimeout(() => this.toggleProfilePosition(), 500);
        }
    }

    quickAction(action) {
        switch (action) {
            case 'tasks':
                if (window.showNotification) {
                    window.showNotification('Redirecting to tasks...', 'info');
                }
                // Redirect to tasks page
                setTimeout(() => {
                    window.location.href = '/Tasks';
                }, 1000);
                break;
                
            case 'settings':
                if (window.showNotification) {
                    window.showNotification('Opening quick settings...', 'info');
                }
                this.showQuickSettings();
                break;
        }
    }

    showQuickSettings() {
        // Create quick settings modal
        const modal = document.createElement('div');
        modal.className = 'modal-premium show';
        modal.innerHTML = `
            <div class="modal-content-premium">
                <div class="modal-header p-3 border-bottom">
                    <h5 class="modal-title">Quick Settings</h5>
                    <button type="button" class="btn-close" onclick="this.closest('.modal-premium').remove()"></button>
                </div>
                <div class="modal-body p-3">
                    <div class="mb-3">
                        <label class="form-label">Theme Preference</label>
                        <select class="form-select">
                            <option>Light Theme</option>
                            <option>Dark Theme</option>
                            <option>Auto</option>
                        </select>
                    </div>
                    <div class="mb-3">
                        <label class="form-label">Notification Settings</label>
                        <div class="form-check">
                            <input class="form-check-input" type="checkbox" checked>
                            <label class="form-check-label">Email Notifications</label>
                        </div>
                        <div class="form-check">
                            <input class="form-check-input" type="checkbox" checked>
                            <label class="form-check-label">Browser Notifications</label>
                        </div>
                    </div>
                </div>
                <div class="modal-footer p-3 border-top">
                    <button type="button" class="btn btn-primary btn-sm">Save Changes</button>
                    <button type="button" class="btn btn-secondary btn-sm" onclick="this.closest('.modal-premium').remove()">Close</button>
                </div>
            </div>
        `;
        
        document.body.appendChild(modal);
    }

    showUserPreferences() {
        if (window.showNotification) {
            window.showNotification('Opening user preferences...', 'info');
        }
        // Implementation for user preferences
    }

    saveProfileState() {
        localStorage.setItem('profileInHeader', this.isProfileInHeader.toString());
    }

    loadProfileState() {
        const saved = localStorage.getItem('profileInHeader');
        if (saved !== null) {
            this.isProfileInHeader = saved === 'true';
            
            // Apply saved state on load
            if (!this.isProfileInHeader) {
                setTimeout(() => this.moveProfileToSidebar(), 500);
            }
        }
    }

    wait(ms) {
        return new Promise(resolve => setTimeout(resolve, ms));
    }
}

// Initialize Profile Toggle Manager
let profileToggleManager;

document.addEventListener('DOMContentLoaded', function() {
    profileToggleManager = new ProfileToggleManager();
});

// Export for global access
window.profileToggleManager = profileToggleManager;