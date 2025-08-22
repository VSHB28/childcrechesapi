// TempData Message Handler for SweetAlert Integration
document.addEventListener('DOMContentLoaded', function() {
    
    // Wait for SweetAlert helper to be available
    function waitForSweetAlert() {
        if (typeof window.sweetAlertHelper !== 'undefined') {
            processServerMessages();
        } else {
            // Retry after 100ms if SweetAlert helper isn't ready yet
            setTimeout(waitForSweetAlert, 100);
        }
    }
    
    function processServerMessages() {
        // Process TempData messages from server
        const tempDataElement = document.getElementById('tempDataMessages');
        if (tempDataElement) {
            try {
                const messages = JSON.parse(tempDataElement.textContent);
                
                // Show messages based on their type
                if (messages.SuccessMessage) {
                    window.sweetAlertHelper.showSuccess(messages.SuccessMessage);
                }
                
                if (messages.ErrorMessage) {
                    window.sweetAlertHelper.showError(messages.ErrorMessage);
                }
                
                if (messages.WarningMessage) {
                    window.sweetAlertHelper.showWarning(messages.WarningMessage);
                }
                
                if (messages.InfoMessage) {
                    window.sweetAlertHelper.showInfo(messages.InfoMessage);
                }
                
                // Remove the temp data element after processing
                tempDataElement.remove();
                
            } catch (error) {
                console.warn('Failed to parse TempData messages:', error);
            }
        }
        
        // Also handle individual TempData values (legacy support)
        handleLegacyTempData();
    }
    
    function handleLegacyTempData() {
        // Handle success messages
        const successElement = document.querySelector('[data-tempdata="SuccessMessage"]');
        if (successElement && successElement.textContent.trim()) {
            window.sweetAlertHelper.showSuccess(successElement.textContent.trim());
            successElement.remove();
        }
        
        // Handle error messages
        const errorElement = document.querySelector('[data-tempdata="ErrorMessage"]');
        if (errorElement && errorElement.textContent.trim()) {
            window.sweetAlertHelper.showError(errorElement.textContent.trim());
            errorElement.remove();
        }
        
        // Handle warning messages
        const warningElement = document.querySelector('[data-tempdata="WarningMessage"]');
        if (warningElement && warningElement.textContent.trim()) {
            window.sweetAlertHelper.showWarning(warningElement.textContent.trim());
            warningElement.remove();
        }
        
        // Handle info messages
        const infoElement = document.querySelector('[data-tempdata="InfoMessage"]');
        if (infoElement && infoElement.textContent.trim()) {
            window.sweetAlertHelper.showInfo(infoElement.textContent.trim());
            infoElement.remove();
        }
    }
    
    // Start the process
    waitForSweetAlert();
});

// Helper function to manually show server messages (can be called from any page)
window.showServerMessage = function(message, type = 'info') {
    if (typeof window.sweetAlertHelper !== 'undefined') {
        switch(type.toLowerCase()) {
            case 'success':
                window.sweetAlertHelper.showSuccess(message);
                break;
            case 'error':
                window.sweetAlertHelper.showError(message);
                break;
            case 'warning':
                window.sweetAlertHelper.showWarning(message);
                break;
            case 'info':
            default:
                window.sweetAlertHelper.showInfo(message);
                break;
        }
    } else {
        // Fallback to standard alert
        alert(`${type.toUpperCase()}: ${message}`);
    }
};

// Override form submission to show loading and handle responses
window.addEventListener('load', function() {
    // Handle AJAX form submissions
    document.addEventListener('submit', function(e) {
        const form = e.target;
        
        // Check if this is an AJAX form (has data-ajax attribute)
        if (form.hasAttribute('data-ajax') && typeof window.sweetAlertHelper !== 'undefined') {
            e.preventDefault();
            
            // Show loading
            window.sweetAlertHelper.showLoading('Processing...', 'Please wait while we process your request.');
            
            // Submit form data
            const formData = new FormData(form);
            const method = form.method || 'POST';
            const action = form.action || window.location.href;
            
            fetch(action, {
                method: method,
                body: formData,
                headers: {
                    'X-Requested-With': 'XMLHttpRequest'
                }
            })
            .then(response => {
                window.sweetAlertHelper.hideLoading();
                
                if (response.ok) {
                    return response.json();
                } else {
                    throw new Error(`Server responded with status: ${response.status}`);
                }
            })
            .then(data => {
                if (data.success) {
                    if (data.message) {
                        window.sweetAlertHelper.showSuccess(data.message);
                    }
                    
                    // Handle redirect
                    if (data.redirectUrl) {
                        setTimeout(() => {
                            window.location.href = data.redirectUrl;
                        }, 1000);
                    }
                } else {
                    window.sweetAlertHelper.showError(data.message || 'An error occurred while processing your request.');
                }
            })
            .catch(error => {
                window.sweetAlertHelper.hideLoading();
                console.error('Form submission error:', error);
                window.sweetAlertHelper.showError('An error occurred while processing your request.');
            });
        }
    });
});
