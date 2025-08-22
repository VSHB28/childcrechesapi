/**
 * Loading Overlay Manager for ChildApp-BRD
 * Handles loading states and prevents stuck loaders
 */

class LoadingManager {
    constructor() {
        this.loadingOverlay = null;
        this.activeRequests = 0;
        this.loadingTimeout = null;
        this.init();
    }
    
    init() {
        this.loadingOverlay = document.getElementById('loadingOverlay');
        this.setupGlobalHandlers();
        this.setupFormHandlers();
        this.setupAjaxHandlers();
        
        // Ensure loading is hidden on page load
        this.hideLoading();
    }
    
    setupGlobalHandlers() {
        // Hide loading on page load/show
        window.addEventListener('load', () => this.hideLoading());
        window.addEventListener('pageshow', (e) => {
            if (e.persisted) {
                this.hideLoading();
            }
        });
        
        // Hide loading before page unload
        window.addEventListener('beforeunload', () => this.hideLoading());
        
        // Handle browser navigation
        window.addEventListener('popstate', () => this.hideLoading());
    }
    
    setupFormHandlers() {
        // Automatically handle form submissions
        document.querySelectorAll('form').forEach(form => {
            form.addEventListener('submit', (e) => {
                // Only show loading for forms that aren't AJAX
                if (!form.hasAttribute('data-ajax')) {
                    this.showLoading();
                    
                    // Auto-hide after 30 seconds as failsafe
                    this.setLoadingTimeout(30000);
                }
            });
        });
    }
    
    setupAjaxHandlers() {
        // Track fetch requests
        const originalFetch = window.fetch;
        let loadingInstance = this;
        
        window.fetch = function(...args) {
            // Don't show loading for background requests
            const options = args[1] || {};
            const headers = options.headers || {};
            
            if (!headers['X-Background-Request']) {
                loadingInstance.incrementRequests();
            }
            
            return originalFetch.apply(this, args)
                .finally(() => {
                    if (!headers['X-Background-Request']) {
                        loadingInstance.decrementRequests();
                    }
                });
        };
        
        // Track XMLHttpRequest
        const originalXHROpen = XMLHttpRequest.prototype.open;
        const originalXHRSend = XMLHttpRequest.prototype.send;
        
        XMLHttpRequest.prototype.open = function(...args) {
            this._isBackground = false;
            return originalXHROpen.apply(this, args);
        };
        
        XMLHttpRequest.prototype.send = function(...args) {
            if (!this._isBackground) {
                loadingInstance.incrementRequests();
                
                this.addEventListener('loadend', () => {
                    loadingInstance.decrementRequests();
                });
            }
            
            return originalXHRSend.apply(this, args);
        };
    }
    
    incrementRequests() {
        this.activeRequests++;
        if (this.activeRequests === 1) {
            this.showLoading();
        }
    }
    
    decrementRequests() {
        this.activeRequests = Math.max(0, this.activeRequests - 1);
        if (this.activeRequests === 0) {
            this.hideLoading();
        }
    }
    
    showLoading() {
        if (this.loadingOverlay) {
            this.loadingOverlay.style.display = 'flex';
            this.loadingOverlay.setAttribute('aria-hidden', 'false');
            document.body.style.cursor = 'wait';
        }
        
        // Clear any existing timeout
        this.clearLoadingTimeout();
        
        // Emit custom event
        this.dispatchLoadingEvent('loadingStart');
    }
    
    hideLoading() {
        if (this.loadingOverlay) {
            this.loadingOverlay.style.display = 'none';
            this.loadingOverlay.setAttribute('aria-hidden', 'true');
            document.body.style.cursor = '';
        }
        
        // Reset request counter
        this.activeRequests = 0;
        
        // Clear timeout
        this.clearLoadingTimeout();
        
        // Emit custom event
        this.dispatchLoadingEvent('loadingEnd');
    }
    
    setLoadingTimeout(ms = 30000) {
        this.clearLoadingTimeout();
        this.loadingTimeout = setTimeout(() => {
            console.warn('Loading timeout reached, forcing hide');
            this.hideLoading();
        }, ms);
    }
    
    clearLoadingTimeout() {
        if (this.loadingTimeout) {
            clearTimeout(this.loadingTimeout);
            this.loadingTimeout = null;
        }
    }
    
    dispatchLoadingEvent(type) {
        const event = new CustomEvent(type, {
            detail: {
                activeRequests: this.activeRequests,
                timestamp: Date.now()
            }
        });
        document.dispatchEvent(event);
    }
    
    forceHide() {
        this.activeRequests = 0;
        this.hideLoading();
    }
    
    // Manual control methods
    show() {
        this.showLoading();
    }
    
    hide() {
        this.hideLoading();
    }
    
    isVisible() {
        return this.loadingOverlay && this.loadingOverlay.style.display !== 'none';
    }
}

// Form Loading Helper
class FormLoadingHelper {
    static addLoadingToButton(button, loadingText = 'Loading...') {
        const originalHTML = button.innerHTML;
        const originalDisabled = button.disabled;
        
        button.innerHTML = `<i class="bi bi-hourglass-split"></i> ${loadingText}`;
        button.disabled = true;
        
        return {
            restore: () => {
                button.innerHTML = originalHTML;
                button.disabled = originalDisabled;
            }
        };
    }
    
    static handleFormSubmission(form, options = {}) {
        const {
            loadingText = 'Processing...',
            timeout = 30000,
            validateBeforeSubmit = true
        } = options;
        
        const submitButton = form.querySelector('button[type="submit"], input[type="submit"]');
        let buttonState = null;
        
        form.addEventListener('submit', function(e) {
            // Basic validation if enabled
            if (validateBeforeSubmit && !form.checkValidity()) {
                return;
            }
            
            // Add loading state to button
            if (submitButton) {
                buttonState = FormLoadingHelper.addLoadingToButton(submitButton, loadingText);
            }
            
            // Show global loading
            window.loadingManager?.show();
            
            // Set timeout
            setTimeout(() => {
                if (buttonState) buttonState.restore();
                window.loadingManager?.hide();
            }, timeout);
        });
        
        // Restore button state on page show (back/forward navigation)
        window.addEventListener('pageshow', () => {
            if (buttonState) {
                buttonState.restore();
            }
        });
    }
}

// Auto-initialize loading manager
document.addEventListener('DOMContentLoaded', () => {
    window.loadingManager = new LoadingManager();
    
    // Add loading helpers to forms
    document.querySelectorAll('form:not([data-no-loading])').forEach(form => {
        FormLoadingHelper.handleFormSubmission(form);
    });
});

// Emergency hide function for console debugging
window.hideLoading = () => {
    if (window.loadingManager) {
        window.loadingManager.forceHide();
    }
};

// Export for use in modules
if (typeof module !== 'undefined' && module.exports) {
    module.exports = { LoadingManager, FormLoadingHelper };
}