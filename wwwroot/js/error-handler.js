/**
 * Global JavaScript Error Handler
 * Provides comprehensive error handling and null reference protection
 */

class ErrorHandler {
    constructor() {
        this.init();
    }

    init() {
        this.setupGlobalErrorHandling();
        this.setupDOMHelpers();
        console.log('🛡️ Error handler initialized');
    }

    setupGlobalErrorHandling() {
        // Catch global JavaScript errors
        window.addEventListener('error', (event) => {
            console.error('Global error caught:', {
                message: event.message,
                filename: event.filename,
                lineno: event.lineno,
                colno: event.colno,
                error: event.error
            });
            
            // Prevent the error from bubbling up
            event.preventDefault();
            return true;
        });

        // Catch unhandled promise rejections
        window.addEventListener('unhandledrejection', (event) => {
            console.error('Unhandled promise rejection:', event.reason);
            event.preventDefault();
        });
    }

    setupDOMHelpers() {
        // Safe DOM element selection
        window.safeGetElement = (selector, parent = document) => {
            try {
                if (!selector) return null;
                return parent.querySelector(selector);
            } catch (error) {
                console.warn(`Failed to select element: ${selector}`, error);
                return null;
            }
        };

        window.safeGetElements = (selector, parent = document) => {
            try {
                if (!selector) return [];
                return Array.from(parent.querySelectorAll(selector));
            } catch (error) {
                console.warn(`Failed to select elements: ${selector}`, error);
                return [];
            }
        };

        window.safeGetById = (id) => {
            try {
                if (!id) return null;
                return document.getElementById(id);
            } catch (error) {
                console.warn(`Failed to get element by ID: ${id}`, error);
                return null;
            }
        };

        // Safe style manipulation
        window.safeSetStyle = (element, property, value) => {
            try {
                if (!element || !element.style || !property) return false;
                element.style[property] = value;
                return true;
            } catch (error) {
                console.warn('Failed to set style:', error);
                return false;
            }
        };

        window.safeSetStyles = (element, styles) => {
            try {
                if (!element || !element.style || !styles) return false;
                Object.assign(element.style, styles);
                return true;
            } catch (error) {
                console.warn('Failed to set styles:', error);
                return false;
            }
        };

        // Safe event listener addition
        window.safeAddEventListener = (element, event, handler, options = {}) => {
            try {
                if (!element || !event || !handler) return false;
                element.addEventListener(event, handler, options);
                return true;
            } catch (error) {
                console.warn('Failed to add event listener:', error);
                return false;
            }
        };

        // Safe class manipulation
        window.safeAddClass = (element, className) => {
            try {
                if (!element || !className || !element.classList) return false;
                element.classList.add(className);
                return true;
            } catch (error) {
                console.warn('Failed to add class:', error);
                return false;
            }
        };

        window.safeRemoveClass = (element, className) => {
            try {
                if (!element || !className || !element.classList) return false;
                element.classList.remove(className);
                return true;
            } catch (error) {
                console.warn('Failed to remove class:', error);
                return false;
            }
        };

        window.safeToggleClass = (element, className) => {
            try {
                if (!element || !className || !element.classList) return false;
                element.classList.toggle(className);
                return true;
            } catch (error) {
                console.warn('Failed to toggle class:', error);
                return false;
            }
        };
    }

    // Utility method to safely execute functions
    static safeExecute(func, ...args) {
        try {
            if (typeof func === 'function') {
                return func(...args);
            }
        } catch (error) {
            console.warn('Safe execution failed:', error);
        }
        return null;
    }

    // Utility method to safely access object properties
    static safeGet(obj, path, defaultValue = null) {
        try {
            const keys = path.split('.');
            let current = obj;
            
            for (const key of keys) {
                if (current == null || typeof current !== 'object') {
                    return defaultValue;
                }
                current = current[key];
            }
            
            return current !== undefined ? current : defaultValue;
        } catch (error) {
            console.warn('Safe get failed:', error);
            return defaultValue;
        }
    }
}

// Initialize error handler immediately
document.addEventListener('DOMContentLoaded', () => {
    new ErrorHandler();
});

// Also initialize if DOM is already loaded
if (document.readyState === 'loading') {
    // DOMContentLoaded has not fired yet
} else {
    // DOMContentLoaded has already fired
    new ErrorHandler();
}
