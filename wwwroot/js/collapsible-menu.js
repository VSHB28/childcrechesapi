/**
 * Modern Collapsible Menu Manager
 * Handles sidebar menu collapse/expand with smooth animations
 */

class CollapsibleMenuManager {
    constructor() {
        this.isCollapsed = false;
        this.menuItems = [];
        this.animationDuration = 300;
        this.init();
    }

    init() {
        this.setupMenuStructure();
        this.bindEvents();
        this.loadMenuState();
        console.log('?? Collapsible Menu Manager initialized');
    }

    setupMenuStructure() {
        const sidebarNav = document.querySelector('.sidebar-nav');
        if (!sidebarNav) return;

        // Add collapse/expand button to sidebar
        const collapseBtn = document.createElement('div');
        collapseBtn.className = 'menu-collapse-toggle p-3 border-top border-light border-opacity-10';
        collapseBtn.innerHTML = `
            <button class="btn btn-outline-light btn-sm w-100" id="menuCollapseBtn">
                <i class="bi bi-arrows-collapse me-2"></i>
                <span class="collapse-text">Collapse Menu</span>
            </button>
        `;

        // Insert before sidebar footer
        const sidebar = document.getElementById('sidebar');
        const footer = sidebar.querySelector('.mt-auto');
        if (footer) {
            sidebar.insertBefore(collapseBtn, footer);
        } else {
            sidebar.appendChild(collapseBtn);
        }

        // Store menu items
        this.menuItems = Array.from(sidebarNav.querySelectorAll('li'));
        this.setupMenuItemStructure();
    }

    setupMenuItemStructure() {
        this.menuItems.forEach((item, index) => {
            const link = item.querySelector('a');
            if (!link) return;

            // Add menu item wrapper
            item.classList.add('menu-item');
            item.setAttribute('data-index', index);

            // Create icon and text wrapper
            const icon = link.querySelector('i');
            const text = link.textContent.trim();
            
            if (icon && text) {
                link.innerHTML = `
                    <span class="menu-icon">${icon.outerHTML}</span>
                    <span class="menu-text">${text}</span>
                `;
            }

            // Add tooltip for collapsed state
            link.setAttribute('data-tooltip', text);
            link.classList.add('tooltip-premium');
        });
    }

    bindEvents() {
        // Collapse button click
        const collapseBtn = document.getElementById('menuCollapseBtn');
        if (collapseBtn) {
            collapseBtn.addEventListener('click', () => this.toggleMenuCollapse());
        }

        // Keyboard shortcut: Ctrl + M
        document.addEventListener('keydown', (e) => {
            if (e.ctrlKey && e.key === 'm') {
                e.preventDefault();
                this.toggleMenuCollapse();
            }
        });

        // Handle window resize
        window.addEventListener('resize', () => {
            this.handleResponsiveCollapse();
        });

        // Menu item hover effects in collapsed state
        this.bindMenuItemEvents();
    }

    bindMenuItemEvents() {
        this.menuItems.forEach(item => {
            const link = item.querySelector('a');
            if (!link) return;

            link.addEventListener('mouseenter', () => {
                if (this.isCollapsed) {
                    this.showTooltip(link);
                }
            });

            link.addEventListener('mouseleave', () => {
                if (this.isCollapsed) {
                    this.hideTooltip(link);
                }
            });
        });
    }

    async toggleMenuCollapse() {
        const collapseBtn = document.getElementById('menuCollapseBtn');
        const sidebar = document.getElementById('sidebar');
        
        if (!sidebar) return;

        // Disable button during animation
        if (collapseBtn) {
            collapseBtn.disabled = true;
        }

        try {
            if (this.isCollapsed) {
                await this.expandMenu();
            } else {
                await this.collapseMenu();
            }

            this.isCollapsed = !this.isCollapsed;
            this.updateCollapseButton();
            this.saveMenuState();
            this.showNotification();

        } catch (error) {
            console.error('Error toggling menu:', error);
        } finally {
            if (collapseBtn) {
                collapseBtn.disabled = false;
            }
        }
    }

    async collapseMenu() {
        const sidebar = document.getElementById('sidebar');
        const body = document.body;
        
        // Add collapsed class to body for CSS transitions
        body.classList.add('sidebar-text-collapsed');
        
        // Hide text elements with stagger animation
        await this.animateMenuItems('hide');
        
        // Collapse sidebar width
        sidebar.style.transition = 'width 0.4s cubic-bezier(0.4, 0, 0.2, 1)';
        sidebar.style.width = '70px';
        
        // Hide profile info text
        this.hideProfileText();
        
        // Show tooltips for icons
        this.enableTooltips();
        
        await this.wait(this.animationDuration);
    }

    async expandMenu() {
        const sidebar = document.getElementById('sidebar');
        const body = document.body;
        
        // Disable tooltips
        this.disableTooltips();
        
        // Expand sidebar width
        sidebar.style.transition = 'width 0.4s cubic-bezier(0.4, 0, 0.2, 1)';
        sidebar.style.width = '290px';
        
        await this.wait(200);
        
        // Show profile info text
        this.showProfileText();
        
        // Show text elements with stagger animation
        await this.animateMenuItems('show');
        
        // Remove collapsed class
        body.classList.remove('sidebar-text-collapsed');
    }

    async animateMenuItems(action) {
        const promises = this.menuItems.map((item, index) => {
            return new Promise(resolve => {
                setTimeout(() => {
                    const text = item.querySelector('.menu-text');
                    if (text) {
                        if (action === 'hide') {
                            text.style.transition = 'opacity 0.2s ease, transform 0.2s ease';
                            text.style.opacity = '0';
                            text.style.transform = 'translateX(-10px)';
                        } else {
                            text.style.transition = 'opacity 0.3s ease, transform 0.3s ease';
                            text.style.opacity = '1';
                            text.style.transform = 'translateX(0)';
                        }
                    }
                    resolve();
                }, index * 30);
            });
        });

        await Promise.all(promises);
    }

    hideProfileText() {
        const profileInfo = document.querySelector('.profile-info');
        const profileStats = document.querySelector('.profile-section .mt-3');
        
        if (profileInfo) {
            profileInfo.style.transition = 'opacity 0.3s ease';
            profileInfo.style.opacity = '0';
        }
        
        if (profileStats) {
            profileStats.style.transition = 'opacity 0.3s ease';
            profileStats.style.opacity = '0';
        }
    }

    showProfileText() {
        const profileInfo = document.querySelector('.profile-info');
        const profileStats = document.querySelector('.profile-section .mt-3');
        
        setTimeout(() => {
            if (profileInfo) {
                profileInfo.style.transition = 'opacity 0.3s ease';
                profileInfo.style.opacity = '1';
            }
            
            if (profileStats) {
                profileStats.style.transition = 'opacity 0.3s ease';
                profileStats.style.opacity = '1';
            }
        }, 200);
    }

    enableTooltips() {
        this.menuItems.forEach(item => {
            const link = item.querySelector('a');
            if (link) {
                link.classList.add('tooltip-enabled');
            }
        });
    }

    disableTooltips() {
        this.menuItems.forEach(item => {
            const link = item.querySelector('a');
            if (link) {
                link.classList.remove('tooltip-enabled');
            }
        });
    }

    showTooltip(element) {
        const tooltip = document.createElement('div');
        tooltip.className = 'menu-tooltip';
        tooltip.textContent = element.getAttribute('data-tooltip');
        
        tooltip.style.cssText = `
            position: fixed;
            background: rgba(0,0,0,0.9);
            color: white;
            padding: 8px 12px;
            border-radius: 6px;
            font-size: 12px;
            white-space: nowrap;
            z-index: 9999;
            opacity: 0;
            transform: translateX(-10px);
            transition: all 0.2s ease;
            pointer-events: none;
        `;
        
        document.body.appendChild(tooltip);
        
        // Position tooltip
        const rect = element.getBoundingClientRect();
        tooltip.style.left = (rect.right + 10) + 'px';
        tooltip.style.top = (rect.top + rect.height / 2 - tooltip.offsetHeight / 2) + 'px';
        
        // Show tooltip
        setTimeout(() => {
            tooltip.style.opacity = '1';
            tooltip.style.transform = 'translateX(0)';
        }, 10);
        
        // Store reference for cleanup
        element._tooltip = tooltip;
    }

    hideTooltip(element) {
        if (element._tooltip) {
            const tooltip = element._tooltip;
            tooltip.style.opacity = '0';
            tooltip.style.transform = 'translateX(-10px)';
            
            setTimeout(() => {
                if (tooltip.parentNode) {
                    tooltip.parentNode.removeChild(tooltip);
                }
            }, 200);
            
            delete element._tooltip;
        }
    }

    updateCollapseButton() {
        const collapseBtn = document.getElementById('menuCollapseBtn');
        if (!collapseBtn) return;

        const icon = collapseBtn.querySelector('i');
        const text = collapseBtn.querySelector('.collapse-text');
        
        if (this.isCollapsed) {
            icon.className = 'bi bi-arrows-expand me-2';
            if (text) text.textContent = 'Expand Menu';
            collapseBtn.setAttribute('title', 'Expand Menu');
        } else {
            icon.className = 'bi bi-arrows-collapse me-2';
            if (text) text.textContent = 'Collapse Menu';
            collapseBtn.setAttribute('title', 'Collapse Menu');
        }

        // Add button feedback animation
        collapseBtn.style.transform = 'scale(0.95)';
        setTimeout(() => {
            collapseBtn.style.transform = 'scale(1)';
        }, 150);
    }

    showNotification() {
        const message = this.isCollapsed 
            ? 'Menu collapsed - hover icons for labels' 
            : 'Menu expanded successfully!';
            
        if (window.showNotification) {
            window.showNotification(message, 'info', 2500);
        }
    }

    handleResponsiveCollapse() {
        // Auto-expand on mobile for better usability
        if (window.innerWidth <= 768 && this.isCollapsed) {
            setTimeout(() => this.toggleMenuCollapse(), 300);
        }
    }

    saveMenuState() {
        localStorage.setItem('menuCollapsed', this.isCollapsed.toString());
    }

    loadMenuState() {
        const saved = localStorage.getItem('menuCollapsed');
        if (saved !== null) {
            this.isCollapsed = saved === 'true';
            
            // Apply saved state on load
            if (this.isCollapsed && window.innerWidth > 768) {
                setTimeout(() => this.collapseMenu(), 800);
            }
        }
    }

    wait(ms) {
        return new Promise(resolve => setTimeout(resolve, ms));
    }

    // Public methods for external control
    collapse() {
        if (!this.isCollapsed) {
            this.toggleMenuCollapse();
        }
    }

    expand() {
        if (this.isCollapsed) {
            this.toggleMenuCollapse();
        }
    }

    getState() {
        return {
            isCollapsed: this.isCollapsed,
            menuItems: this.menuItems.length
        };
    }
}

// Initialize Collapsible Menu Manager
let collapsibleMenuManager;

document.addEventListener('DOMContentLoaded', function() {
    // Wait for other managers to initialize
    setTimeout(() => {
        collapsibleMenuManager = new CollapsibleMenuManager();
    }, 500);
});

// Export for global access
window.collapsibleMenuManager = collapsibleMenuManager;