/**
 * SweetAlert Helper - Centralized alert management with auto-disappearing notifications
 */
class SweetAlertHelper {
    constructor() {
        this.defaultTimer = 1500; // 1.5 seconds as requested
        this.init();
    }
    
    init() {
        // Initialize SweetAlert with custom configuration
        this.configureSweetAlert();
        
        // Process server-side TempData messages
        this.processServerMessages();
        
        // Make SweetAlert globally available
        window.showAlert = this.showAlert.bind(this);
        window.showSuccess = this.showSuccess.bind(this);
        window.showError = this.showError.bind(this);
        window.showWarning = this.showWarning.bind(this);
        window.showInfo = this.showInfo.bind(this);
        window.showConfirm = this.showConfirm.bind(this);
        window.showToast = this.showToast.bind(this);
    }
    
    configureSweetAlert() {
        // Set global SweetAlert defaults
        if (typeof Swal !== 'undefined') {
            Swal.mixin({
                customClass: {
                    confirmButton: 'btn btn-primary me-2',
                    cancelButton: 'btn btn-secondary',
                    popup: 'sweet-alert-popup'
                },
                buttonsStyling: false,
                allowOutsideClick: true,
                allowEscapeKey: true,
                showClass: {
                    popup: 'animate__animated animate__fadeInDown animate__faster'
                },
                hideClass: {
                    popup: 'animate__animated animate__fadeOutUp animate__faster'
                }
            });
        }
    }
    
    processServerMessages() {
        // Check for TempData messages and display them
        const successMessage = this.getTempDataValue('SuccessMessage');
        const errorMessage = this.getTempDataValue('ErrorMessage');
        const warningMessage = this.getTempDataValue('WarningMessage');
        const infoMessage = this.getTempDataValue('InfoMessage');
        
        if (successMessage) {
            this.showSuccess(successMessage);
        }
        
        if (errorMessage) {
            this.showError(errorMessage);
        }
        
        if (warningMessage) {
            this.showWarning(warningMessage);
        }
        
        if (infoMessage) {
            this.showInfo(infoMessage);
        }
    }
    
    getTempDataValue(key) {
        // Get TempData value from meta tag or data attribute
        const metaTag = document.querySelector(`meta[name="${key}"]`);
        if (metaTag) {
            return metaTag.getAttribute('content');
        }
        
        const bodyData = document.body.getAttribute(`data-${key.toLowerCase()}`);
        return bodyData;
    }
    
    showAlert(title, text, icon = 'info', timer = null) {
        return Swal.fire({
            title: title,
            text: text,
            icon: icon,
            timer: timer || this.defaultTimer,
            timerProgressBar: true,
            showConfirmButton: timer ? false : true,
            allowOutsideClick: true,
            allowEscapeKey: true,
            position: 'top'
        });
    }
    
    showSuccess(message, title = 'Success!') {
        return Swal.fire({
            title: title,
            text: message,
            icon: 'success',
            timer: this.defaultTimer,
            timerProgressBar: true,
            showConfirmButton: false,
            toast: false,
            position: 'top',
            allowOutsideClick: true,
            allowEscapeKey: true,
            customClass: {
                popup: 'success-popup'
            }
        });
    }
    
    showError(message, title = 'Error!') {
        return Swal.fire({
            title: title,
            text: message,
            icon: 'error',
            timer: this.defaultTimer, // Use 1.5 seconds for consistency
            timerProgressBar: true,
            showConfirmButton: false,
            allowOutsideClick: true,
            allowEscapeKey: true,
            position: 'top',
            customClass: {
                popup: 'error-popup'
            }
        });
    }
    
    showWarning(message, title = 'Warning!') {
        return Swal.fire({
            title: title,
            text: message,
            icon: 'warning',
            timer: this.defaultTimer,
            timerProgressBar: true,
            showConfirmButton: false,
            allowOutsideClick: true,
            allowEscapeKey: true,
            position: 'top',
            customClass: {
                popup: 'warning-popup'
            }
        });
    }
    
    showInfo(message, title = 'Information') {
        return Swal.fire({
            title: title,
            text: message,
            icon: 'info',
            timer: this.defaultTimer,
            timerProgressBar: true,
            showConfirmButton: false,
            allowOutsideClick: true,
            allowEscapeKey: true,
            position: 'top',
            customClass: {
                popup: 'info-popup'
            }
        });
    }
    
    showConfirm(message, title = 'Confirm Action', confirmText = 'Yes', cancelText = 'No') {
        return Swal.fire({
            title: title,
            text: message,
            icon: 'question',
            showCancelButton: true,
            confirmButtonText: confirmText,
            cancelButtonText: cancelText,
            reverseButtons: true,
            allowOutsideClick: false,
            allowEscapeKey: true,
            position: 'top',
            customClass: {
                popup: 'confirm-popup'
            }
        });
    }
    
    showToast(message, icon = 'success', position = 'top-end') {
        return Swal.fire({
            toast: true,
            position: position,
            icon: icon,
            title: message,
            showConfirmButton: false,
            timer: this.defaultTimer,
            timerProgressBar: true,
            didOpen: (toast) => {
                toast.addEventListener('mouseenter', Swal.stopTimer);
                toast.addEventListener('mouseleave', Swal.resumeTimer);
            }
        });
    }
    
    // Form validation helper
    showValidationErrors(errors) {
        if (Array.isArray(errors)) {
            const errorList = errors.map(error => `• ${error}`).join('<br>');
            return Swal.fire({
                title: 'Validation Errors',
                html: errorList,
                icon: 'error',
                timer: 4000,
                timerProgressBar: true,
                showConfirmButton: false,
                allowOutsideClick: true,
                allowEscapeKey: true
            });
        } else {
            return this.showError(errors, 'Validation Error');
        }
    }
    
    // Loading indicator
    showLoading(title = 'Please wait...', text = 'Processing your request') {
        return Swal.fire({
            title: title,
            text: text,
            allowOutsideClick: false,
            allowEscapeKey: false,
            showConfirmButton: false,
            didOpen: () => {
                Swal.showLoading();
            }
        });
    }
    
    hideLoading() {
        Swal.close();
    }
    
    // Session management alerts
    showSessionWarning(timeLeft) {
        return Swal.fire({
            title: 'Session Timeout Warning',
            html: `Your session will expire in <strong>${timeLeft}</strong> due to inactivity.<br><br>Click "Continue Session" to stay logged in.`,
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: '<i class="bi bi-clock-history"></i> Continue Session',
            cancelButtonText: '<i class="bi bi-box-arrow-right"></i> Logout Now',
            reverseButtons: true,
            allowOutsideClick: false,
            allowEscapeKey: false,
            customClass: {
                popup: 'session-warning-popup',
                confirmButton: 'btn btn-success me-2',
                cancelButton: 'btn btn-secondary'
            }
        });
    }
    
    showSessionExpired() {
        return Swal.fire({
            title: 'Session Expired',
            text: 'Your session has expired due to inactivity. You will be redirected to the login page.',
            icon: 'warning',
            timer: 3000,
            timerProgressBar: true,
            showConfirmButton: false,
            allowOutsideClick: false,
            allowEscapeKey: false,
            customClass: {
                popup: 'session-expired-popup'
            }
        });
    }
}

// Custom CSS for SweetAlert styling
const customSweetAlertCSS = `
<style>
.sweet-alert-popup {
    border-radius: 15px !important;
    box-shadow: 0 10px 40px rgba(0,0,0,0.2) !important;
}

.success-popup {
    border-left: 5px solid #28a745 !important;
}

.error-popup {
    border-left: 5px solid #dc3545 !important;
}

.warning-popup {
    border-left: 5px solid #ffc107 !important;
}

.info-popup {
    border-left: 5px solid #17a2b8 !important;
}

.confirm-popup {
    border-left: 5px solid #007bff !important;
}

.session-warning-popup {
    border-left: 5px solid #ff6b35 !important;
}

.session-expired-popup {
    border-left: 5px solid #dc3545 !important;
}

.swal2-timer-progress-bar {
    background: linear-gradient(45deg, #667eea, #764ba2) !important;
}

.swal2-popup.swal2-toast {
    border-radius: 10px !important;
    box-shadow: 0 4px 20px rgba(0,0,0,0.15) !important;
}

/* Animation classes */
.animate__faster {
    animation-duration: 0.3s !important;
}
</style>
`;

// Inject custom CSS
document.head.insertAdjacentHTML('beforeend', customSweetAlertCSS);

// Initialize SweetAlert Helper when DOM is loaded
document.addEventListener('DOMContentLoaded', function() {
    // Wait for SweetAlert to load
    if (typeof Swal !== 'undefined') {
        window.sweetAlertHelper = new SweetAlertHelper();
    } else {
        // Retry after a short delay if SweetAlert hasn't loaded yet
        setTimeout(() => {
            if (typeof Swal !== 'undefined') {
                window.sweetAlertHelper = new SweetAlertHelper();
            }
        }, 100);
    }
});

// Replace standard alert, confirm with SweetAlert versions
window.addEventListener('load', function() {
    if (typeof Swal !== 'undefined') {
        // Override standard alert
        window.alert = function(message) {
            return showInfo(message, 'Alert');
        };
        
        // Override standard confirm
        const originalConfirm = window.confirm;
        window.confirm = function(message) {
            return showConfirm(message).then(result => result.isConfirmed);
        };
    }
});
