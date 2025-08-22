/**
 * Enhanced Menu Toggle Functionality
 * Handles expand/collapse of parent menus with proper animations and indicators
 */

class EnhancedMenuToggle {
    constructor() {
        this.init();
    }

    init() {
        this.setupMenuToggles();
        this.setupAutoExpand();
        this.setupAccessibility();
        console.log('✨ Enhanced menu toggle functionality initialized');
    }

    setupMenuToggles() {
        const menuToggles = document.querySelectorAll('[data-menu-toggle="submenu"]');
        
        menuToggles.forEach(toggle => {
            // Remove any existing event listeners
            toggle.removeEventListener('click', this.handleMenuToggle);
            
            // Add enhanced click handler
            toggle.addEventListener('click', (e) => this.handleMenuToggle(e, toggle));
            
            // Add keyboard support
            toggle.addEventListener('keydown', (e) => this.handleKeyboardToggle(e, toggle));
        });
    }

    handleMenuToggle(e, toggle) {
        e.preventDefault();
        e.stopPropagation();
        
        if (!toggle) return;
        
        const parentItem = toggle.closest('.nav-item.has-submenu');
        if (!parentItem) return;
        
        const submenu = parentItem.querySelector('.submenu');
        if (!submenu) return;
        
        const arrow = toggle.querySelector('.submenu-arrow i');
        const isCurrentlyExpanded = toggle.getAttribute('aria-expanded') === 'true';
        
        // Close all other submenus first
        this.closeAllSubmenus(parentItem);
        
        // Toggle current submenu
        if (isCurrentlyExpanded) {
            this.collapseSubmenu(parentItem, submenu, arrow, toggle);
        } else {
            this.expandSubmenu(parentItem, submenu, arrow, toggle);
        }
        
        // Add ripple effect
        this.addRippleEffect(e, toggle);
    }

    expandSubmenu(parentItem, submenu, arrow, toggle) {
        if (!parentItem || !submenu || !toggle) return;
        
        // Add visual classes
        submenu.classList.add('show');
        parentItem.classList.add('open');
        
        // Update ARIA
        toggle.setAttribute('aria-expanded', 'true');
        
        // Animate arrow
        if (arrow && arrow.style) {
            arrow.style.transform = 'rotate(90deg)';
        }
        
        // Add expanding animation
        if (submenu.style) {
            submenu.style.maxHeight = '0px';
            submenu.style.opacity = '0';
        }
        
        // Force reflow
        submenu.offsetHeight;
        
        // Animate to full height
        const fullHeight = this.calculateSubmenuHeight(submenu);
        if (submenu.style) {
            submenu.style.maxHeight = fullHeight + 'px';
            submenu.style.opacity = '1';
        }
        
        // Set final state after animation
        setTimeout(() => {
            submenu.style.maxHeight = 'none';
        }, 400);
        
        // Trigger custom event
        this.triggerMenuEvent('menuExpanded', parentItem, submenu);
    }

    collapseSubmenu(parentItem, submenu, arrow, toggle) {
        if (!parentItem || !submenu || !toggle) return;
        
        // Get current height for smooth animation
        const currentHeight = submenu.scrollHeight;
        if (submenu.style) {
            submenu.style.maxHeight = currentHeight + 'px';
        }
        
        // Force reflow
        submenu.offsetHeight;
        
        // Animate to collapsed
        if (submenu.style) {
            submenu.style.maxHeight = '0px';
            submenu.style.opacity = '0';
        }
        
        // Update ARIA immediately
        toggle.setAttribute('aria-expanded', 'false');
        
        // Animate arrow
        if (arrow && arrow.style) {
            arrow.style.transform = 'rotate(0deg)';
        }
        
        // Remove classes after animation
        setTimeout(() => {
            submenu.classList.remove('show');
            parentItem.classList.remove('open');
            submenu.style.maxHeight = '';
            submenu.style.opacity = '';
        }, 400);
        
        // Trigger custom event
        this.triggerMenuEvent('menuCollapsed', parentItem, submenu);
    }

    closeAllSubmenus(excludeItem = null) {
        document.querySelectorAll('.nav-item.has-submenu').forEach(item => {
            if (item !== excludeItem) {
                const submenu = item.querySelector('.submenu');
                const arrow = item.querySelector('.submenu-arrow i');
                const toggle = item.querySelector('[data-menu-toggle="submenu"]');
                
                if (submenu && submenu.classList.contains('show')) {
                    this.collapseSubmenu(item, submenu, arrow, toggle);
                }
            }
        });
    }

    calculateSubmenuHeight(submenu) {
        // Temporarily show submenu to calculate height
        const originalDisplay = submenu.style.display;
        const originalMaxHeight = submenu.style.maxHeight;
        const originalOpacity = submenu.style.opacity;
        
        submenu.style.display = 'block';
        submenu.style.maxHeight = 'none';
        submenu.style.opacity = '1';
        
        const height = submenu.scrollHeight;
        
        // Restore original styles
        submenu.style.display = originalDisplay;
        submenu.style.maxHeight = originalMaxHeight;
        submenu.style.opacity = originalOpacity;
        
        return height;
    }

    handleKeyboardToggle(e, toggle) {
        if (e.key === 'Enter' || e.key === ' ') {
            e.preventDefault();
            this.handleMenuToggle(e, toggle);
        } else if (e.key === 'Escape') {
            const parentItem = toggle.closest('.nav-item.has-submenu');
            const submenu = parentItem.querySelector('.submenu');
            const arrow = toggle.querySelector('.submenu-arrow i');
            
            if (toggle.getAttribute('aria-expanded') === 'true') {
                this.collapseSubmenu(parentItem, submenu, arrow, toggle);
            }
        }
    }

    setupAutoExpand() {
        // Auto-expand submenus that contain active items
        document.querySelectorAll('.submenu').forEach(submenu => {
            if (submenu.querySelector('.nav-link.active')) {
                const parentItem = submenu.closest('.nav-item.has-submenu');
                const toggle = parentItem.querySelector('[data-menu-toggle="submenu"]');
                const arrow = parentItem.querySelector('.submenu-arrow i');
                
                // Expand without animation on page load
                submenu.classList.add('show');
                parentItem.classList.add('open');
                if (arrow) arrow.style.transform = 'rotate(90deg)';
                if (toggle) toggle.setAttribute('aria-expanded', 'true');
            }
        });
    }

    setupAccessibility() {
        // Ensure all menu toggles have proper ARIA attributes
        document.querySelectorAll('[data-menu-toggle="submenu"]').forEach(toggle => {
            if (!toggle.getAttribute('aria-expanded')) {
                toggle.setAttribute('aria-expanded', 'false');
            }
            
            if (!toggle.getAttribute('role')) {
                toggle.setAttribute('role', 'button');
            }
            
            // Add descriptive aria-label if missing
            if (!toggle.getAttribute('aria-label')) {
                const menuText = toggle.querySelector('.menu-text')?.textContent?.trim();
                if (menuText) {
                    toggle.setAttribute('aria-label', `${menuText} submenu toggle`);
                }
            }
        });
    }

    addRippleEffect(e, element) {
        const ripple = document.createElement('span');
        const rect = element.getBoundingClientRect();
        const size = Math.max(rect.width, rect.height);
        const x = e.clientX - rect.left - size / 2;
        const y = e.clientY - rect.top - size / 2;

        ripple.style.cssText = `
            position: absolute;
            width: ${size}px;
            height: ${size}px;
            left: ${x}px;
            top: ${y}px;
            background: rgba(255, 255, 255, 0.2);
            border-radius: 50%;
            transform: scale(0);
            animation: menuRipple 0.6s ease-out;
            pointer-events: none;
            z-index: 1;
        `;

        // Add ripple animation CSS if not exists
        if (!document.querySelector('#menu-ripple-style')) {
            const style = document.createElement('style');
            style.id = 'menu-ripple-style';
            style.textContent = `
                @keyframes menuRipple {
                    to {
                        transform: scale(2);
                        opacity: 0;
                    }
                }
            `;
            document.head.appendChild(style);
        }

        element.style.position = 'relative';
        element.style.overflow = 'hidden';
        element.appendChild(ripple);

        // Remove ripple after animation
        setTimeout(() => {
            ripple.remove();
        }, 600);
    }

    triggerMenuEvent(eventType, parentItem, submenu) {
        const event = new CustomEvent(eventType, {
            detail: {
                parentItem: parentItem,
                submenu: submenu,
                menuName: parentItem.querySelector('.menu-text')?.textContent?.trim()
            },
            bubbles: true
        });
        
        document.dispatchEvent(event);
    }

    // Public methods
    expandMenu(menuName) {
        const menuItems = document.querySelectorAll('.nav-item.has-submenu');
        menuItems.forEach(item => {
            const menuText = item.querySelector('.menu-text')?.textContent?.trim();
            if (menuText === menuName) {
                const toggle = item.querySelector('[data-menu-toggle="submenu"]');
                if (toggle && toggle.getAttribute('aria-expanded') !== 'true') {
                    toggle.click();
                }
            }
        });
    }

    collapseMenu(menuName) {
        const menuItems = document.querySelectorAll('.nav-item.has-submenu');
        menuItems.forEach(item => {
            const menuText = item.querySelector('.menu-text')?.textContent?.trim();
            if (menuText === menuName) {
                const toggle = item.querySelector('[data-menu-toggle="submenu"]');
                if (toggle && toggle.getAttribute('aria-expanded') === 'true') {
                    toggle.click();
                }
            }
        });
    }

    collapseAllMenus() {
        this.closeAllSubmenus();
    }

    refreshMenuState() {
        this.setupAutoExpand();
    }
}

// Initialize when DOM is ready
document.addEventListener('DOMContentLoaded', () => {
    window.enhancedMenuToggle = new EnhancedMenuToggle();
});

// Export for use in other scripts
if (typeof module !== 'undefined' && module.exports) {
    module.exports = EnhancedMenuToggle;
}
