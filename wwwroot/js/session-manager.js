/**
 * Session Manager - Handles automatic logout and session timeout warnings
 */
class SessionManager {
    constructor() {
        this.sessionTimeout = 10 * 60 * 1000; // 10 minutes in milliseconds
        this.warningTime = 2 * 60 * 1000; // Show warning 2 minutes before timeout
        this.checkInterval = 30 * 1000; // Check every 30 seconds
        this.lastActivity = Date.now();
        this.warningShown = false;
        this.timeoutId = null;
        this.warningTimeoutId = null;
        
        this.init();
    }
    
    init() {
        // Track user activity
        this.trackActivity();
        
        // Start session monitoring
        this.startSessionMonitoring();
        
        // Check if user is authenticated
        this.checkAuthenticationStatus();
    }
    
    trackActivity() {
        const events = ['mousedown', 'mousemove', 'keypress', 'scroll', 'touchstart', 'click'];
        
        events.forEach(event => {
            document.addEventListener(event, () => {
                this.resetTimer();
            }, true);
        });
    }
    
    resetTimer() {
        this.lastActivity = Date.now();
        this.warningShown = false;
        this.hideWarningModal();
        
        // Clear existing timers
        if (this.timeoutId) clearTimeout(this.timeoutId);
        if (this.warningTimeoutId) clearTimeout(this.warningTimeoutId);
        
        // Set warning timer
        this.warningTimeoutId = setTimeout(() => {
            this.showWarningModal();
        }, this.sessionTimeout - this.warningTime);
        
        // Set logout timer
        this.timeoutId = setTimeout(() => {
            this.performLogout();
        }, this.sessionTimeout);
    }
    
    startSessionMonitoring() {
        // Initial timer setup
        this.resetTimer();
        
        // Periodic check for session validity
        setInterval(() => {
            this.checkSessionValidity();
        }, this.checkInterval);
    }
    
    checkSessionValidity() {
        // Check if session is still valid via AJAX
        fetch('/AccountMvc/CheckSession', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'X-Requested-With': 'XMLHttpRequest'
            }
        })
        .then(response => {
            if (response.status === 401) {
                // Session expired on server
                this.performLogout();
            }
        })
        .catch(error => {
            console.error('Session check failed:', error);
        });
    }
    
    checkAuthenticationStatus() {
        // Only run session management for authenticated users
        const isAuthenticated = document.body.getAttribute('data-authenticated') === 'true';
        if (!isAuthenticated) {
            return; // Don't run session management for non-authenticated users
        }
    }
    
    showWarningModal() {
        if (this.warningShown) return;
        this.warningShown = true;
        
        // Start countdown with SweetAlert
        this.startCountdown();
    }
    
    startCountdown() {
        let timeLeft = this.warningTime / 1000; // Convert to seconds
        
        const updateWarning = () => {
            const minutes = Math.floor(timeLeft / 60);
            const seconds = timeLeft % 60;
            const timeDisplay = `${minutes}:${seconds.toString().padStart(2, '0')}`;
            
            if (timeLeft <= 0) {
                this.performLogout();
                return;
            }
            
            // Show SweetAlert session warning with current countdown
            if (typeof window.sweetAlertHelper !== 'undefined') {
                window.sweetAlertHelper.showSessionWarning(timeDisplay).then((result) => {
                    if (result.isConfirmed) {
                        // User chose to continue session
                        this.extendSession();
                    } else {
                        // User chose to logout or alert was dismissed by timeout
                        this.performLogout();
                    }
                }).catch(() => {
                    // Handle any errors
                    this.performLogout();
                });
            } else {
                // Fallback if SweetAlert not available
                if (confirm(`Your session will expire in ${timeDisplay}. Continue session?`)) {
                    this.extendSession();
                } else {
                    this.performLogout();
                }
            }
            
            timeLeft--;
            
            // Continue countdown if user hasn't responded yet
            if (timeLeft > 0) {
                this.countdownInterval = setTimeout(updateWarning, 1000);
            }
        };
        
        updateWarning();
    }
    
    extendSession() {
        // Make AJAX call to extend session
        fetch('/AccountMvc/ExtendSession', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'X-Requested-With': 'XMLHttpRequest'
            }
        })
        .then(response => {
            if (response.ok) {
                this.hideWarningModal();
                this.resetTimer();
                
                // Show success message with SweetAlert
                if (typeof window.sweetAlertHelper !== 'undefined') {
                    window.sweetAlertHelper.showToast('Session extended successfully!', 'success');
                } else {
                    // Fallback toast message
                    this.showToast('Session extended successfully!', 'success');
                }
            } else {
                throw new Error('Failed to extend session');
            }
        })
        .catch(error => {
            console.error('Failed to extend session:', error);
            this.performLogout();
        });
    }
    
    hideWarningModal() {
        const modalElement = document.getElementById('sessionWarningModal');
        if (modalElement) {
            const modal = bootstrap.Modal.getInstance(modalElement);
            if (modal) {
                modal.hide();
            }
        }
        
        // Clear countdown interval
        if (this.countdownInterval) {
            clearInterval(this.countdownInterval);
        }
    }
    
    performLogout() {
        // Clear all timers
        if (this.timeoutId) clearTimeout(this.timeoutId);
        if (this.warningTimeoutId) clearTimeout(this.warningTimeoutId);
        if (this.countdownInterval) clearInterval(this.countdownInterval);
        
        // Show session expired message with SweetAlert
        if (typeof window.sweetAlertHelper !== 'undefined') {
            window.sweetAlertHelper.showSessionExpired().then(() => {
                this.redirectToLogin();
            });
        } else {
            // Fallback toast message
            this.showToast('Session expired. Logging out...', 'warning');
            setTimeout(() => {
                this.redirectToLogin();
            }, 2000);
        }
    }
    
    redirectToLogin() {
        // Call logout endpoint and redirect
        window.location.href = '/AccountMvc/AutoLogout';
    }
    
    showToast(message, type = 'info') {
        // Create toast container if it doesn't exist
        if (!document.getElementById('toastContainer')) {
            const toastContainer = document.createElement('div');
            toastContainer.id = 'toastContainer';
            toastContainer.className = 'toast-container position-fixed top-0 end-0 p-3';
            toastContainer.style.zIndex = '9999';
            document.body.appendChild(toastContainer);
        }
        
        const toastId = 'toast_' + Date.now();
        const toastHtml = `
            <div id="${toastId}" class="toast align-items-center text-white bg-${type === 'success' ? 'success' : type === 'warning' ? 'warning' : 'info'} border-0" role="alert" aria-live="assertive" aria-atomic="true">
                <div class="d-flex">
                    <div class="toast-body">
                        ${message}
                    </div>
                    <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button>
                </div>
            </div>
        `;
        
        document.getElementById('toastContainer').insertAdjacentHTML('beforeend', toastHtml);
        
        const toast = new bootstrap.Toast(document.getElementById(toastId));
        toast.show();
        
        // Remove toast element after it's hidden
        setTimeout(() => {
            const toastElement = document.getElementById(toastId);
            if (toastElement) {
                toastElement.remove();
            }
        }, 5000);
    }
}

// Initialize session manager when DOM is loaded
document.addEventListener('DOMContentLoaded', function() {
    // Only initialize if user is authenticated
    const isAuthenticated = document.body.getAttribute('data-authenticated') === 'true';
    if (isAuthenticated) {
        new SessionManager();
    }
});
