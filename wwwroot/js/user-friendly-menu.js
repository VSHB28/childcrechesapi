/**
 * User Friendly Menu Enhancement Script
 * Adds interactive features to make the menu more user-friendly
 */

class UserFriendlyMenu {
    constructor() {
        this.init();
    }

    init() {
        this.setupMenuEnhancements();
        this.setupKeyboardNavigation();
        this.setupActiveMenuTracking();
        this.setupMenuTooltips();
        this.setupMenuAnimations();
        console.log('✨ User-friendly menu features initialized');
    }

    setupMenuEnhancements() {
        // Add smooth hover effects
        const menuItems = document.querySelectorAll('.nav-link');
        
        if (!menuItems || menuItems.length === 0) {
            console.warn('No menu items found for enhancement');
            return;
        }
        
        menuItems.forEach(item => {
            if (!item) return;
            
            // Add data tooltip for collapsed menu
            const menuText = item.querySelector('.menu-text');
            if (menuText) {
                item.setAttribute('data-tooltip', menuText.textContent.trim());
            }

            // Enhanced click handling
            item.addEventListener('click', (e) => {
                this.handleMenuClick(e, item);
            });

            // Add ripple effect on click
            item.addEventListener('click', (e) => {
                this.createRippleEffect(e, item);
            });
        });
    }

    handleMenuClick(e, menuItem) {
        // Add loading state for navigation
        if (!menuItem.classList.contains('parent-menu')) {
            menuItem.classList.add('loading');
            
            // Remove loading state after navigation
            setTimeout(() => {
                menuItem.classList.remove('loading');
            }, 1000);
        }

        // Track menu usage
        this.trackMenuUsage(menuItem);
    }

    createRippleEffect(e, element) {
        if (!element || !e) return;
        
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
            background: rgba(255, 255, 255, 0.3);
            border-radius: 50%;
            transform: scale(0);
            animation: ripple 0.6s ease-out;
            pointer-events: none;
            z-index: 1;
        `;

        // Add ripple animation CSS if not exists
        if (!document.querySelector('#ripple-style')) {
            const style = document.createElement('style');
            style.id = 'ripple-style';
            style.textContent = `
                @keyframes ripple {
                    to {
                        transform: scale(2);
                        opacity: 0;
                    }
                }
            `;
            document.head.appendChild(style);
        }

        if (element.style) {
            element.style.position = 'relative';
            element.style.overflow = 'hidden';
        }
        element.appendChild(ripple);

        // Remove ripple after animation
        setTimeout(() => {
            if (ripple && ripple.parentNode) {
                ripple.remove();
            }
        }, 600);
    }

    setupKeyboardNavigation() {
        const menuItems = document.querySelectorAll('.nav-link');
        
        if (!menuItems || menuItems.length === 0) {
            console.warn('No menu items found for keyboard navigation');
            return;
        }
        
        menuItems.forEach((item, index) => {
            if (!item) return;
            
            item.setAttribute('tabindex', '0');
            
            item.addEventListener('keydown', (e) => {
                switch (e.key) {
                    case 'Enter':
                    case ' ':
                        e.preventDefault();
                        item.click();
                        break;
                    case 'ArrowDown':
                        e.preventDefault();
                        this.focusNextMenuItem(index, menuItems);
                        break;
                    case 'ArrowUp':
                        e.preventDefault();
                        this.focusPrevMenuItem(index, menuItems);
                        break;
                    case 'Home':
                        e.preventDefault();
                        menuItems[0].focus();
                        break;
                    case 'End':
                        e.preventDefault();
                        menuItems[menuItems.length - 1].focus();
                        break;
                }
            });
        });
    }

    focusNextMenuItem(currentIndex, menuItems) {
        const nextIndex = (currentIndex + 1) % menuItems.length;
        menuItems[nextIndex].focus();
    }

    focusPrevMenuItem(currentIndex, menuItems) {
        const prevIndex = currentIndex === 0 ? menuItems.length - 1 : currentIndex - 1;
        menuItems[prevIndex].focus();
    }

    setupActiveMenuTracking() {
        // Highlight active menu based on current URL
        const currentPath = window.location.pathname;
        const menuLinks = document.querySelectorAll('.nav-link[href]');

        if (!menuLinks || menuLinks.length === 0) {
            console.warn('No menu links found for active tracking');
            return;
        }

        menuLinks.forEach(link => {
            if (!link) return;
            
            const href = link.getAttribute('href');
            if (href && currentPath.includes(href) && href !== '#') {
                link.classList.add('active');
                
                // If it's a submenu item, also show the parent menu as active
                const submenuItem = link.closest('.submenu-item');
                if (submenuItem) {
                    const parentMenu = submenuItem.closest('.nav-item').querySelector('.parent-menu');
                    if (parentMenu) {
                        parentMenu.classList.add('active');
                        const submenu = submenuItem.closest('.submenu');
                        if (submenu) {
                            submenu.classList.add('show');
                        }
                    }
                }
            }
        });
    }

    setupMenuTooltips() {
        // Enhanced tooltips for menu items
        const menuItems = document.querySelectorAll('.nav-link');
        
        if (!menuItems || menuItems.length === 0) {
            console.warn('No menu items found for tooltips');
            return;
        }
        
        menuItems.forEach(item => {
            if (!item) return;
            
            item.addEventListener('mouseenter', (e) => {
                this.showTooltip(e, item);
            });

            item.addEventListener('mouseleave', (e) => {
                this.hideTooltip(item);
            });
        });
    }

    showTooltip(e, menuItem) {
        if (!menuItem || !e || !e.target) return;
        
        // Only show tooltips when sidebar is collapsed
        if (!document.body.classList.contains('sidebar-collapsed')) return;

        const tooltip = menuItem.getAttribute('data-tooltip');
        if (!tooltip) return;

        // Remove existing tooltip
        this.hideTooltip(menuItem);

        const tooltipElement = document.createElement('div');
        if (!tooltipElement) return;
        
        tooltipElement.className = 'menu-tooltip';
        tooltipElement.textContent = tooltip;
        
        if (tooltipElement.style) {
            tooltipElement.style.cssText = `
                position: fixed;
                left: ${e.target.getBoundingClientRect().right + 10}px;
                top: ${e.target.getBoundingClientRect().top + e.target.getBoundingClientRect().height / 2}px;
                transform: translateY(-50%);
                background: rgba(30, 30, 30, 0.95);
                color: white;
                padding: 8px 12px;
                border-radius: 8px;
                font-size: 12px;
                font-weight: 500;
                white-space: nowrap;
                z-index: 1000;
                box-shadow: 0 4px 12px rgba(0, 0, 0, 0.3);
                backdrop-filter: blur(10px);
                opacity: 0;
                transition: opacity 0.3s ease;
                pointer-events: none;
            `;
        }

        document.body.appendChild(tooltipElement);
        menuItem._tooltip = tooltipElement;

        // Animate in
        setTimeout(() => {
            if (tooltipElement.style) {
                tooltipElement.style.opacity = '1';
            }
        }, 50);
    }

    hideTooltip(menuItem) {
        if (menuItem && menuItem._tooltip) {
            menuItem._tooltip.remove();
            delete menuItem._tooltip;
        }
    }

    setupMenuAnimations() {
        // Stagger animation for menu items on page load
        const menuItems = document.querySelectorAll('.nav-item');
        
        if (!menuItems || menuItems.length === 0) {
            console.warn('No menu items found for animations');
            return;
        }
        
        menuItems.forEach((item, index) => {
            if (!item || !item.style) return;
            
            item.style.animationDelay = `${index * 0.1}s`;
            item.classList.add('menu-fade-in');
        });

        // Add CSS for fade-in animation
        if (!document.querySelector('#menu-animations')) {
            const style = document.createElement('style');
            style.id = 'menu-animations';
            style.textContent = `
                .menu-fade-in {
                    opacity: 0;
                    transform: translateX(-20px);
                    animation: menuFadeIn 0.6s ease-out forwards;
                }

                @keyframes menuFadeIn {
                    to {
                        opacity: 1;
                        transform: translateX(0);
                    }
                }

                .nav-link {
                    position: relative;
                    overflow: hidden;
                }

                /* Smooth submenu transitions */
                .submenu {
                    transition: all 0.4s cubic-bezier(0.4, 0, 0.2, 1);
                }

                .submenu.show {
                    animation: submenuSlideDown 0.4s ease-out;
                }

                @keyframes submenuSlideDown {
                    from {
                        opacity: 0;
                        transform: translateY(-10px);
                    }
                    to {
                        opacity: 1;
                        transform: translateY(0);
                    }
                }
            `;
            document.head.appendChild(style);
        }
    }

    trackMenuUsage(menuItem) {
        if (!menuItem) return;
        
        // Track which menu items are used most frequently
        const menuName = menuItem.querySelector('.menu-text')?.textContent?.trim();
        if (!menuName) return;

        let usage = JSON.parse(localStorage.getItem('menuUsage') || '{}');
        usage[menuName] = (usage[menuName] || 0) + 1;
        localStorage.setItem('menuUsage', JSON.stringify(usage));

        // Add popular indicator for frequently used items
        if (usage[menuName] >= 5) {
            this.addPopularIndicator(menuItem);
        }
    }

    addPopularIndicator(menuItem) {
        if (!menuItem || menuItem.querySelector('.popular-indicator')) return;

        const indicator = document.createElement('span');
        if (!indicator) return;
        
        indicator.className = 'popular-indicator';
        indicator.innerHTML = '🔥';
        
        if (indicator.style) {
            indicator.style.cssText = `
                position: absolute;
                top: 8px;
                right: 8px;
                font-size: 10px;
                opacity: 0.7;
                pointer-events: none;
            `;
        }

        menuItem.appendChild(indicator);
    }

    // Public method to refresh menu state
    refresh() {
        this.setupActiveMenuTracking();
    }

    // Public method to add menu section
    addMenuSection(title) {
        const sidebar = document.querySelector('.sidebar-nav');
        if (!sidebar) return;

        const section = document.createElement('li');
        section.className = 'nav-item menu-section';
        section.innerHTML = `
            <div class="menu-section-title">
                <span>${title}</span>
            </div>
        `;

        // Add section styling
        const style = document.createElement('style');
        style.textContent = `
            .menu-section-title {
                padding: 12px 18px 8px 18px;
                color: rgba(255, 255, 255, 0.6);
                font-size: 11px;
                font-weight: 600;
                text-transform: uppercase;
                letter-spacing: 1px;
                margin: 8px 0 4px 0;
            }
        `;
        
        if (!document.querySelector('#menu-section-style')) {
            style.id = 'menu-section-style';
            document.head.appendChild(style);
        }

        sidebar.appendChild(section);
    }
}

// Initialize when DOM is ready
document.addEventListener('DOMContentLoaded', () => {
    window.userFriendlyMenu = new UserFriendlyMenu();
});

// Export for use in other scripts
if (typeof module !== 'undefined' && module.exports) {
    module.exports = UserFriendlyMenu;
}
