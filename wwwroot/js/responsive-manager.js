/**
 * Enhanced Responsive JavaScript for ChildApp-BRD
 * Handles mobile navigation, responsive behavior, and user experience improvements
 */

class ResponsiveManager {
    constructor() {
        this.breakpoints = {
            xs: 0,
            sm: 576,
            md: 768,
            lg: 992,
            xl: 1200,
            xxl: 1400
        };
        
        this.currentBreakpoint = this.getCurrentBreakpoint();
        this.sidebar = null;
        this.mainContent = null;
        this.navbar = null;
        this.isOnline = navigator.onLine;
        
        this.init();
    }
    
    init() {
        this.setupDOMElements();
        this.setupEventListeners();
        this.handleInitialLoad();
        this.setupIntersectionObserver();
        this.setupOfflineDetection();
        this.setupTouchGestures();
        this.optimizePerformance();
    }
    
    setupDOMElements() {
        this.sidebar = document.getElementById('sidebar');
        this.mainContent = document.getElementById('mainContent');
        this.navbar = document.querySelector('.navbar');
        this.sidebarToggle = document.getElementById('sidebarToggle');
        this.body = document.body;
    }
    
    setupEventListeners() {
        // Window resize handler with debouncing
        let resizeTimeout;
        window.addEventListener('resize', () => {
            clearTimeout(resizeTimeout);
            resizeTimeout = setTimeout(() => {
                this.handleResize();
            }, 250);
        });
        
        // Sidebar toggle
        if (this.sidebarToggle) {
            this.sidebarToggle.addEventListener('click', (e) => {
                e.preventDefault();
                this.toggleSidebar();
            });
        }
        
        // Mobile navigation
        this.setupMobileNavigation();
        
        // Keyboard navigation
        this.setupKeyboardNavigation();
        
        // Touch gestures
        this.setupTouchNavigation();
        
        // Scroll handlers
        this.setupScrollHandlers();
        
        // Form enhancements
        this.setupFormEnhancements();
        
        // Loading states
        this.setupLoadingStates();
    }
    
    getCurrentBreakpoint() {
        const width = window.innerWidth;
        
        if (width >= this.breakpoints.xxl) return 'xxl';
        if (width >= this.breakpoints.xl) return 'xl';
        if (width >= this.breakpoints.lg) return 'lg';
        if (width >= this.breakpoints.md) return 'md';
        if (width >= this.breakpoints.sm) return 'sm';
        return 'xs';
    }
    
    handleResize() {
        const newBreakpoint = this.getCurrentBreakpoint();
        
        if (newBreakpoint !== this.currentBreakpoint) {
            this.currentBreakpoint = newBreakpoint;
            this.handleBreakpointChange();
        }
        
        this.adjustLayout();
        this.updateTableResponsiveness();
        this.updateCardLayout();
    }
    
    handleBreakpointChange() {
        // Emit custom event for breakpoint change
        const event = new CustomEvent('breakpointChange', {
            detail: {
                oldBreakpoint: this.currentBreakpoint,
                newBreakpoint: this.getCurrentBreakpoint(),
                isMobile: this.isMobile(),
                isTablet: this.isTablet(),
                isDesktop: this.isDesktop()
            }
        });
        
        document.dispatchEvent(event);
        
        // Handle specific breakpoint behaviors
        this.handleMobileLayout();
        this.handleTabletLayout();
        this.handleDesktopLayout();
    }
    
    handleInitialLoad() {
        this.adjustLayout();
        this.setupAnimations();
        this.handleMobileLayout();
        this.preloadCriticalResources();
        
        // Add fade-in animation to page content
        document.querySelectorAll('.card, .alert, .table').forEach((element, index) => {
            element.style.animationDelay = `${index * 100}ms`;
            element.classList.add('fade-in');
        });
    }
    
    isMobile() {
        return this.currentBreakpoint === 'xs' || this.currentBreakpoint === 'sm';
    }
    
    isTablet() {
        return this.currentBreakpoint === 'md';
    }
    
    isDesktop() {
        return this.currentBreakpoint === 'lg' || this.currentBreakpoint === 'xl' || this.currentBreakpoint === 'xxl';
    }
    
    toggleSidebar() {
        if (!this.sidebar) return;
        
        if (this.isMobile()) {
            this.sidebar.classList.toggle('show');
            this.body.classList.toggle('sidebar-open');
            
            // Add overlay for mobile
            this.toggleMobileOverlay();
        } else {
            this.sidebar.classList.toggle('collapsed');
            this.body.classList.toggle('sidebar-collapsed');
            
            // Update main content margin
            if (this.mainContent) {
                if (this.body.classList.contains('sidebar-collapsed')) {
                    this.mainContent.style.marginLeft = 'var(--sidebar-collapsed-width)';
                } else {
                    this.mainContent.style.marginLeft = 'var(--sidebar-width)';
                }
            }
        }
        
        // Store preference
        localStorage.setItem('sidebarCollapsed', this.sidebar.classList.contains('collapsed'));
    }
    
    toggleMobileOverlay() {
        const layout = document.querySelector('.dashboard-layout');
        
        if (this.sidebar.classList.contains('show')) {
            layout.classList.add('sidebar-open');
        } else {
            layout.classList.remove('sidebar-open');
        }
        
        // Handle overlay click outside sidebar
        document.addEventListener('click', (e) => {
            if (this.isMobile() && 
                this.sidebar.classList.contains('show') && 
                !this.sidebar.contains(e.target) && 
                !this.sidebarToggle.contains(e.target)) {
                this.toggleSidebar();
            }
        });
    }
    
    adjustLayout() {
        if (this.isMobile()) {
            this.handleMobileLayout();
        } else if (this.isTablet()) {
            this.handleTabletLayout();
        } else {
            this.handleDesktopLayout();
        }
    }
    
    handleMobileLayout() {
        if (!this.isMobile() || !this.sidebar || !this.mainContent) return;
        
        // Auto-collapse sidebar on mobile
        this.sidebar.classList.remove('show');
        this.mainContent.style.marginLeft = '0';
        
        // Adjust card spacing
        document.querySelectorAll('.card-body').forEach(card => {
            card.style.padding = '1rem';
        });
        
        // Stack buttons vertically
        document.querySelectorAll('.btn-group').forEach(group => {
            group.classList.add('btn-group-vertical');
        });
        
        // Hide sidebar text
        document.querySelectorAll('.nav-text').forEach(text => {
            text.style.display = 'none';
        });
    }
    
    handleTabletLayout() {
        if (!this.isTablet() || !this.sidebar || !this.mainContent) return;
        
        // Collapsed sidebar for tablet
        this.sidebar.classList.add('collapsed');
        this.mainContent.classList.add('expanded');
        
        // Show nav text
        document.querySelectorAll('.nav-text').forEach(text => {
            text.style.display = 'inline';
        });
    }
    
    handleDesktopLayout() {
        if (!this.isDesktop() || !this.sidebar || !this.mainContent) return;
        
        // Restore sidebar preference
        const sidebarCollapsed = localStorage.getItem('sidebarCollapsed') === 'true';
        
        if (sidebarCollapsed) {
            this.sidebar.classList.add('collapsed');
            this.mainContent.classList.add('expanded');
        } else {
            this.sidebar.classList.remove('collapsed');
            this.mainContent.classList.remove('expanded');
        }
        
        // Show nav text
        document.querySelectorAll('.nav-text').forEach(text => {
            text.style.display = 'inline';
        });
        
        // Remove mobile overlay if exists
        const overlay = document.querySelector('.mobile-overlay');
        if (overlay) overlay.remove();
    }
    
    setupMobileNavigation() {
        // Handle mobile navbar toggle
        const navbarToggler = document.querySelector('.navbar-toggler');
        const navbarCollapse = document.querySelector('.navbar-collapse');
        
        if (navbarToggler && navbarCollapse) {
            navbarToggler.addEventListener('click', () => {
                navbarCollapse.classList.toggle('show');
            });
            
            // Close navbar when clicking outside
            document.addEventListener('click', (e) => {
                if (!navbarToggler.contains(e.target) && !navbarCollapse.contains(e.target)) {
                    navbarCollapse.classList.remove('show');
                }
            });
        }
    }
    
    setupKeyboardNavigation() {
        // Handle keyboard shortcuts
        document.addEventListener('keydown', (e) => {
            // Alt + M: Toggle sidebar
            if (e.altKey && e.key === 'm') {
                e.preventDefault();
                this.toggleSidebar();
            }
            
            // ESC: Close modals/dropdowns
            if (e.key === 'Escape') {
                this.closeOpenElements();
            }
            
            // Tab navigation enhancement
            if (e.key === 'Tab') {
                this.handleTabNavigation(e);
            }
        });
    }
    
    setupTouchNavigation() {
        if (!('ontouchstart' in window)) return;
        
        let startX, startY, currentX, currentY;
        
        document.addEventListener('touchstart', (e) => {
            startX = e.touches[0].clientX;
            startY = e.touches[0].clientY;
        });
        
        document.addEventListener('touchmove', (e) => {
            if (!startX || !startY) return;
            
            currentX = e.touches[0].clientX;
            currentY = e.touches[0].clientY;
            
            const diffX = startX - currentX;
            const diffY = startY - currentY;
            
            // Horizontal swipe detected
            if (Math.abs(diffX) > Math.abs(diffY) && Math.abs(diffX) > 50) {
                if (diffX > 0) {
                    // Swipe left - close sidebar
                    if (this.sidebar && this.sidebar.classList.contains('show')) {
                        this.toggleSidebar();
                    }
                } else {
                    // Swipe right - open sidebar
                    if (this.sidebar && !this.sidebar.classList.contains('show') && startX < 50) {
                        this.toggleSidebar();
                    }
                }
            }
        });
        
        document.addEventListener('touchend', () => {
            startX = null;
            startY = null;
        });
    }
    
    setupScrollHandlers() {
        let lastScrollTop = 0;
        let ticking = false;
        
        const handleScroll = () => {
            const scrollTop = window.pageYOffset || document.documentElement.scrollTop;
            
            // Hide/show navbar on scroll
            if (this.navbar) {
                if (scrollTop > lastScrollTop && scrollTop > 100) {
                    // Scrolling down
                    this.navbar.style.transform = 'translateY(-100%)';
                } else {
                    // Scrolling up
                    this.navbar.style.transform = 'translateY(0)';
                }
            }
            
            lastScrollTop = scrollTop;
            ticking = false;
        };
        
        window.addEventListener('scroll', () => {
            if (!ticking) {
                requestAnimationFrame(handleScroll);
                ticking = true;
            }
        });
    }
    
    setupIntersectionObserver() {
        if (!window.IntersectionObserver) return;
        
        const observerOptions = {
            threshold: 0.1,
            rootMargin: '0px 0px -50px 0px'
        };
        
        const observer = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    entry.target.classList.add('animate-in');
                }
            });
        }, observerOptions);
        
        // Observe cards and content sections
        document.querySelectorAll('.card, .alert, .table-responsive').forEach(el => {
            observer.observe(el);
        });
    }
    
    setupOfflineDetection() {
        const updateOnlineStatus = () => {
            this.isOnline = navigator.onLine;
            const indicator = document.querySelector('.offline-indicator');
            
            if (!this.isOnline) {
                if (!indicator) {
                    const offlineDiv = document.createElement('div');
                    offlineDiv.className = 'offline-indicator';
                    offlineDiv.innerHTML = '<i class="bi bi-wifi-off"></i> No internet connection';
                    document.body.appendChild(offlineDiv);
                    
                    setTimeout(() => {
                        offlineDiv.classList.add('show');
                    }, 100);
                }
            } else {
                if (indicator) {
                    indicator.classList.remove('show');
                    setTimeout(() => {
                        indicator.remove();
                    }, 300);
                }
            }
        };
        
        window.addEventListener('online', updateOnlineStatus);
        window.addEventListener('offline', updateOnlineStatus);
        
        // Initial check
        updateOnlineStatus();
    }
    
    setupFormEnhancements() {
        // Auto-focus first input in modals
        document.addEventListener('shown.bs.modal', (e) => {
            const firstInput = e.target.querySelector('input, select, textarea');
            if (firstInput) {
                firstInput.focus();
            }
        });
        
        // Enhanced form validation feedback
        document.querySelectorAll('form').forEach(form => {
            form.addEventListener('submit', (e) => {
                if (!form.checkValidity()) {
                    e.preventDefault();
                    e.stopPropagation();
                    
                    // Focus first invalid field
                    const firstInvalid = form.querySelector(':invalid');
                    if (firstInvalid) {
                        firstInvalid.focus();
                        firstInvalid.scrollIntoView({ behavior: 'smooth', block: 'center' });
                    }
                }
                
                form.classList.add('was-validated');
            });
        });
        
        // Auto-resize textareas
        document.querySelectorAll('textarea').forEach(textarea => {
            textarea.addEventListener('input', () => {
                textarea.style.height = 'auto';
                textarea.style.height = textarea.scrollHeight + 'px';
            });
        });
    }
    
    setupLoadingStates() {
        // Show loading overlay for form submissions
        document.querySelectorAll('form').forEach(form => {
            form.addEventListener('submit', () => {
                this.showLoadingOverlay();
            });
        });
        
        // Show loading for AJAX requests
        this.setupAjaxLoadingIndicators();
    }
    
    showLoadingOverlay() {
        const overlay = document.createElement('div');
        overlay.className = 'loading-overlay';
        overlay.innerHTML = '<div class="loading-spinner"></div>';
        document.body.appendChild(overlay);
        
        // Auto-remove after 30 seconds as fallback
        setTimeout(() => {
            if (overlay.parentNode) {
                overlay.remove();
            }
        }, 30000);
    }
    
    hideLoadingOverlay() {
        const overlay = document.querySelector('.loading-overlay');
        if (overlay) {
            overlay.remove();
        }
    }
    
    setupAjaxLoadingIndicators() {
        // Intercept fetch requests
        const originalFetch = window.fetch;
        window.fetch = function(...args) {
            // Show loading for non-background requests
            if (!args[1]?.headers?.['X-Background-Request']) {
                document.body.classList.add('loading');
            }
            
            return originalFetch.apply(this, args)
                .finally(() => {
                    document.body.classList.remove('loading');
                });
        };
    }
    
    updateTableResponsiveness() {
        document.querySelectorAll('table').forEach(table => {
            if (!table.closest('.table-responsive')) {
                const wrapper = document.createElement('div');
                wrapper.className = 'table-responsive';
                table.parentNode.insertBefore(wrapper, table);
                wrapper.appendChild(table);
            }
        });
    }
    
    updateCardLayout() {
        // Adjust card layouts based on screen size
        const cards = document.querySelectorAll('.card');
        
        cards.forEach(card => {
            if (this.isMobile()) {
                card.classList.add('mobile-card');
            } else {
                card.classList.remove('mobile-card');
            }
        });
    }
    
    setupAnimations() {
        // Add CSS custom properties for animations
        document.documentElement.style.setProperty('--animation-duration', 
            window.matchMedia('(prefers-reduced-motion: reduce)').matches ? '0ms' : '300ms');
    }
    
    optimizePerformance() {
        // Lazy load images
        if ('IntersectionObserver' in window) {
            const imageObserver = new IntersectionObserver((entries) => {
                entries.forEach(entry => {
                    if (entry.isIntersecting) {
                        const img = entry.target;
                        img.src = img.dataset.src;
                        img.classList.remove('lazy');
                        imageObserver.unobserve(img);
                    }
                });
            });
            
            document.querySelectorAll('img[data-src]').forEach(img => {
                imageObserver.observe(img);
            });
        }
        
        // Debounce expensive operations
        this.setupDebouncedHandlers();
    }
    
    setupDebouncedHandlers() {
        const debounce = (func, wait) => {
            let timeout;
            return function executedFunction(...args) {
                const later = () => {
                    clearTimeout(timeout);
                    func(...args);
                };
                clearTimeout(timeout);
                timeout = setTimeout(later, wait);
            };
        };
        
        // Debounced search
        document.querySelectorAll('input[type="search"], input[data-search]').forEach(input => {
            input.addEventListener('input', debounce((e) => {
                this.handleSearch(e.target.value);
            }, 300));
        });
    }
    
    handleSearch(query) {
        // Implement search functionality
        console.log('Search query:', query);
    }
    
    closeOpenElements() {
        // Close dropdowns
        document.querySelectorAll('.dropdown-menu.show').forEach(dropdown => {
            dropdown.classList.remove('show');
        });
        
        // Close modals
        document.querySelectorAll('.modal.show').forEach(modal => {
            const bsModal = bootstrap.Modal.getInstance(modal);
            if (bsModal) {
                bsModal.hide();
            }
        });
        
        // Close mobile sidebar
        if (this.sidebar && this.sidebar.classList.contains('show')) {
            this.toggleSidebar();
        }
    }
    
    handleTabNavigation(e) {
        // Enhance tab navigation for better accessibility
        const focusableElements = document.querySelectorAll(
            'a[href], button, textarea, input, select, [tabindex]:not([tabindex="-1"])'
        );
        
        const focusableArray = Array.from(focusableElements);
        const activeElement = document.activeElement;
        const currentIndex = focusableArray.indexOf(activeElement);
        
        if (e.shiftKey) {
            // Shift + Tab (backwards)
            if (currentIndex === 0) {
                e.preventDefault();
                focusableArray[focusableArray.length - 1].focus();
            }
        } else {
            // Tab (forwards)
            if (currentIndex === focusableArray.length - 1) {
                e.preventDefault();
                focusableArray[0].focus();
            }
        }
    }
    
    setupTouchGestures() {
        // Add touch gesture support for cards
        document.querySelectorAll('.card').forEach(card => {
            let startTime, startX, startY;
            
            card.addEventListener('touchstart', (e) => {
                startTime = Date.now();
                startX = e.touches[0].clientX;
                startY = e.touches[0].clientY;
            });
            
            card.addEventListener('touchend', (e) => {
                const endTime = Date.now();
                const endX = e.changedTouches[0].clientX;
                const endY = e.changedTouches[0].clientY;
                
                const timeDiff = endTime - startTime;
                const xDiff = Math.abs(endX - startX);
                const yDiff = Math.abs(endY - startY);
                
                // Detect tap (quick touch)
                if (timeDiff < 300 && xDiff < 10 && yDiff < 10) {
                    card.classList.add('pulse-on-hover');
                    setTimeout(() => {
                        card.classList.remove('pulse-on-hover');
                    }, 300);
                }
            });
        });
    }
    
    preloadCriticalResources() {
        // Preload critical CSS and JS files
        const criticalResources = [
            '/css/responsive-design.css',
            '/js/session-manager.js'
        ];
        
        criticalResources.forEach(resource => {
            const link = document.createElement('link');
            link.rel = 'preload';
            link.as = resource.endsWith('.css') ? 'style' : 'script';
            link.href = resource;
            document.head.appendChild(link);
        });
    }
}

// Utility functions
const ResponsiveUtils = {
    // Get current viewport size
    getViewportSize() {
        return {
            width: window.innerWidth || document.documentElement.clientWidth,
            height: window.innerHeight || document.documentElement.clientHeight
        };
    },
    
    // Check if device supports touch
    isTouchDevice() {
        return 'ontouchstart' in window || navigator.maxTouchPoints > 0;
    },
    
    // Check if device is mobile
    isMobileDevice() {
        return /Android|webOS|iPhone|iPad|iPod|BlackBerry|IEMobile|Opera Mini/i.test(navigator.userAgent);
    },
    
    // Smooth scroll to element
    scrollToElement(element, offset = 0) {
        const elementPosition = element.offsetTop;
        const offsetPosition = elementPosition - offset;
        
        window.scrollTo({
            top: offsetPosition,
            behavior: 'smooth'
        });
    },
    
    // Create responsive image
    createResponsiveImage(src, alt, classes = '') {
        const img = document.createElement('img');
        img.className = `responsive-img ${classes}`;
        img.alt = alt;
        img.loading = 'lazy';
        
        if ('IntersectionObserver' in window) {
            img.dataset.src = src;
            img.classList.add('lazy');
        } else {
            img.src = src;
        }
        
        return img;
    }
};

// Initialize when DOM is ready
document.addEventListener('DOMContentLoaded', () => {
    window.responsiveManager = new ResponsiveManager();
});

// Export for use in other modules
if (typeof module !== 'undefined' && module.exports) {
    module.exports = { ResponsiveManager, ResponsiveUtils };
}