// Enhanced Search and Filter for Scalar API Documentation
(function() {
    'use strict';
    
    // Wait for Scalar to load
    document.addEventListener('DOMContentLoaded', function() {
        // Initialize enhanced search after a delay to ensure Scalar is fully loaded
        setTimeout(initializeEnhancedSearch, 2000);
    });
    
    function initializeEnhancedSearch() {
        console.log('🔍 Initializing Enhanced API Search Filter...');
        
        // Create custom search overlay
        createCustomSearchOverlay();
        
        // Enhance existing search functionality
        enhanceExistingSearch();
        
        // Add keyboard shortcuts
        addEnhancedKeyboardShortcuts();
        
        // Add floating search button
        addFloatingSearchButton();
    }
    
    function createCustomSearchOverlay() {
        // Create search overlay
        const searchOverlay = document.createElement('div');
        searchOverlay.id = 'api-search-overlay';
        searchOverlay.innerHTML = `
            <div class="search-container">
                <div class="search-header">
                    <h3>🔍 Search APIs</h3>
                    <button class="close-search" onclick="closeApiSearch()">×</button>
                </div>
                <div class="search-input-container">
                    <input type="text" id="api-search-input" placeholder="Type API name, endpoint, or method..." autocomplete="off">
                    <div class="search-tips">
                        <span>💡 Tips: Type "users", "login", "GET", "POST", etc.</span>
                    </div>
                </div>
                <div class="search-results" id="search-results">
                    <div class="loading">Searching APIs...</div>
                </div>
            </div>
        `;
        
        // Add overlay styles
        const searchStyles = `
            #api-search-overlay {
                position: fixed;
                top: 0;
                left: 0;
                width: 100%;
                height: 100%;
                background: rgba(0, 0, 0, 0.8);
                backdrop-filter: blur(10px);
                z-index: 10000;
                display: none;
                justify-content: center;
                align-items: center;
            }
            
            #api-search-overlay.active {
                display: flex;
            }
            
            .search-container {
                background: linear-gradient(135deg, #1a1a1a 0%, #2d1810 50%, #1a1a1a 100%);
                border: 2px solid #ff6b35;
                border-radius: 12px;
                width: 90%;
                max-width: 600px;
                max-height: 80vh;
                overflow: hidden;
                box-shadow: 0 20px 60px rgba(255, 107, 53, 0.3);
                animation: searchSlideIn 0.3s ease-out;
            }
            
            @keyframes searchSlideIn {
                from {
                    opacity: 0;
                    transform: translateY(-50px) scale(0.9);
                }
                to {
                    opacity: 1;
                    transform: translateY(0) scale(1);
                }
            }
            
            .search-header {
                display: flex;
                justify-content: space-between;
                align-items: center;
                padding: 20px;
                border-bottom: 1px solid #ff6b35;
                background: rgba(255, 107, 53, 0.1);
            }
            
            .search-header h3 {
                color: #ff6b35;
                margin: 0;
                font-size: 1.5rem;
                text-shadow: 0 0 10px rgba(255, 107, 53, 0.5);
            }
            
            .close-search {
                background: none;
                border: none;
                color: #ff6b35;
                font-size: 2rem;
                cursor: pointer;
                padding: 0;
                width: 30px;
                height: 30px;
                border-radius: 50%;
                transition: all 0.3s ease;
            }
            
            .close-search:hover {
                background: rgba(255, 107, 53, 0.2);
                transform: rotate(90deg);
            }
            
            .search-input-container {
                padding: 20px;
            }
            
            #api-search-input {
                width: 100%;
                padding: 15px;
                background: rgba(255, 255, 255, 0.1);
                border: 2px solid rgba(255, 107, 53, 0.3);
                border-radius: 8px;
                color: #ffffff;
                font-size: 1.1rem;
                outline: none;
                transition: all 0.3s ease;
            }
            
            #api-search-input:focus {
                border-color: #ff6b35;
                box-shadow: 0 0 20px rgba(255, 107, 53, 0.3);
                background: rgba(255, 255, 255, 0.15);
            }
            
            #api-search-input::placeholder {
                color: rgba(255, 255, 255, 0.5);
            }
            
            .search-tips {
                margin-top: 10px;
                color: rgba(255, 255, 255, 0.6);
                font-size: 0.9rem;
            }
            
            .search-results {
                max-height: 400px;
                overflow-y: auto;
                padding: 0 20px 20px;
            }
            
            .api-result {
                background: rgba(255, 255, 255, 0.05);
                border: 1px solid rgba(255, 107, 53, 0.2);
                border-radius: 8px;
                padding: 15px;
                margin-bottom: 10px;
                cursor: pointer;
                transition: all 0.3s ease;
            }
            
            .api-result:hover {
                background: rgba(255, 107, 53, 0.1);
                border-color: #ff6b35;
                transform: translateX(5px);
            }
            
            .api-result .method {
                display: inline-block;
                padding: 4px 8px;
                border-radius: 4px;
                font-weight: bold;
                font-size: 0.8rem;
                margin-right: 10px;
            }
            
            .method.GET { background: #4caf50; color: white; }
            .method.POST { background: #2196f3; color: white; }
            .method.PUT { background: #ff9800; color: white; }
            .method.DELETE { background: #f44336; color: white; }
            .method.PATCH { background: #9c27b0; color: white; }
            
            .api-result .endpoint {
                color: #ff6b35;
                font-weight: bold;
            }
            
            .api-result .description {
                color: rgba(255, 255, 255, 0.7);
                font-size: 0.9rem;
                margin-top: 5px;
            }
            
            .floating-search-btn {
                position: fixed;
                bottom: 30px;
                right: 30px;
                width: 60px;
                height: 60px;
                background: linear-gradient(135deg, #ff6b35, #ff4500);
                border: none;
                border-radius: 50%;
                color: white;
                font-size: 1.5rem;
                cursor: pointer;
                box-shadow: 0 4px 20px rgba(255, 107, 53, 0.4);
                transition: all 0.3s ease;
                z-index: 1000;
                animation: floatPulse 3s ease-in-out infinite;
            }
            
            .floating-search-btn:hover {
                transform: scale(1.1);
                box-shadow: 0 6px 30px rgba(255, 107, 53, 0.6);
            }
            
            @keyframes floatPulse {
                0%, 100% { transform: translateY(0); }
                50% { transform: translateY(-10px); }
            }
            
            .loading {
                text-align: center;
                color: rgba(255, 255, 255, 0.6);
                padding: 20px;
            }
            
            .no-results {
                text-align: center;
                color: rgba(255, 255, 255, 0.6);
                padding: 20px;
            }
        `;
        
        // Inject styles
        const styleSheet = document.createElement('style');
        styleSheet.textContent = searchStyles;
        document.head.appendChild(styleSheet);
        
        // Add overlay to body
        document.body.appendChild(searchOverlay);
        
        // Add search functionality
        const searchInput = document.getElementById('api-search-input');
        if (searchInput) {
            searchInput.addEventListener('input', performApiSearch);
            searchInput.addEventListener('keydown', handleSearchKeydown);
        }
    }
    
    function performApiSearch() {
        const searchTerm = document.getElementById('api-search-input').value.toLowerCase();
        const resultsContainer = document.getElementById('search-results');
        
        if (!searchTerm || searchTerm.length < 2) {
            resultsContainer.innerHTML = '<div class="loading">Type at least 2 characters to search...</div>';
            return;
        }
        
        // Simulate API search (in real implementation, this would query your OpenAPI spec)
        const mockApiEndpoints = [
            { method: 'GET', endpoint: '/api/users', description: 'Get all users', controller: 'Users' },
            { method: 'GET', endpoint: '/api/users/{id}', description: 'Get user by ID', controller: 'Users' },
            { method: 'POST', endpoint: '/api/users', description: 'Create new user', controller: 'Users' },
            { method: 'PUT', endpoint: '/api/users/{id}', description: 'Update user', controller: 'Users' },
            { method: 'DELETE', endpoint: '/api/users/{id}', description: 'Delete user', controller: 'Users' },
            
            { method: 'GET', endpoint: '/api/roles', description: 'Get all roles', controller: 'Roles' },
            { method: 'POST', endpoint: '/api/roles', description: 'Create new role', controller: 'Roles' },
            { method: 'GET', endpoint: '/api/roles/{roleId}/users', description: 'Get role users', controller: 'Roles' },
            { method: 'POST', endpoint: '/api/roles/assign', description: 'Assign role to user', controller: 'Roles' },
            
            { method: 'GET', endpoint: '/api/menus', description: 'Get hierarchical menus', controller: 'Menus' },
            { method: 'GET', endpoint: '/api/menus/flat', description: 'Get flat menu list', controller: 'Menus' },
            { method: 'POST', endpoint: '/api/menus', description: 'Create new menu', controller: 'Menus' },
            { method: 'GET', endpoint: '/api/menus/role/{roleId}', description: 'Get role menus', controller: 'Menus' },
            
            { method: 'GET', endpoint: '/api/locations/states', description: 'Get all states', controller: 'Locations' },
            { method: 'POST', endpoint: '/api/locations/states', description: 'Create new state', controller: 'Locations' },
            
            { method: 'POST', endpoint: '/api/account/login', description: 'User login', controller: 'Account' },
            { method: 'POST', endpoint: '/api/account/register', description: 'User registration', controller: 'Account' },
            { method: 'POST', endpoint: '/api/account/refresh', description: 'Refresh JWT token', controller: 'Account' },
        ];
        
        // Filter endpoints based on search term
        const filteredResults = mockApiEndpoints.filter(api => 
            api.method.toLowerCase().includes(searchTerm) ||
            api.endpoint.toLowerCase().includes(searchTerm) ||
            api.description.toLowerCase().includes(searchTerm) ||
            api.controller.toLowerCase().includes(searchTerm)
        );
        
        // Display results
        if (filteredResults.length === 0) {
            resultsContainer.innerHTML = '<div class="no-results">🔍 No APIs found matching "' + searchTerm + '"</div>';
            return;
        }
        
        const resultsHtml = filteredResults.map(api => `
            <div class="api-result" onclick="navigateToApi('${api.endpoint}', '${api.method}')">
                <div>
                    <span class="method ${api.method}">${api.method}</span>
                    <span class="endpoint">${api.endpoint}</span>
                </div>
                <div class="description">${api.description}</div>
            </div>
        `).join('');
        
        resultsContainer.innerHTML = resultsHtml;
    }
    
    function handleSearchKeydown(event) {
        if (event.key === 'Escape') {
            closeApiSearch();
        } else if (event.key === 'Enter') {
            // Select first result
            const firstResult = document.querySelector('.api-result');
            if (firstResult) {
                firstResult.click();
            }
        }
    }
    
    function enhanceExistingSearch() {
        // Try to enhance any existing search functionality
        const existingSearchInputs = document.querySelectorAll('input[type="search"], input[placeholder*="search" i]');
        existingSearchInputs.forEach(input => {
            input.addEventListener('focus', function() {
                this.placeholder = 'Search APIs: users, login, GET, POST...';
            });
        });
    }
    
    function addEnhancedKeyboardShortcuts() {
        document.addEventListener('keydown', function(e) {
            // Ctrl/Cmd + F for custom search
            if ((e.ctrlKey || e.metaKey) && e.key === 'f') {
                e.preventDefault();
                openApiSearch();
            }
            
            // Alt + S for quick search
            if (e.altKey && e.key === 's') {
                e.preventDefault();
                openApiSearch();
            }
        });
    }
    
    function addFloatingSearchButton() {
        const floatingBtn = document.createElement('button');
        floatingBtn.className = 'floating-search-btn';
        floatingBtn.innerHTML = '🔍';
        floatingBtn.title = 'Search APIs (Ctrl+F or Alt+S)';
        floatingBtn.onclick = openApiSearch;
        document.body.appendChild(floatingBtn);
    }
    
    // Global functions
    window.openApiSearch = function() {
        const overlay = document.getElementById('api-search-overlay');
        if (overlay) {
            overlay.classList.add('active');
            const input = document.getElementById('api-search-input');
            if (input) {
                setTimeout(() => input.focus(), 100);
            }
        }
    };
    
    window.closeApiSearch = function() {
        const overlay = document.getElementById('api-search-overlay');
        if (overlay) {
            overlay.classList.remove('active');
        }
    };
    
    window.navigateToApi = function(endpoint, method) {
        console.log('🎯 Navigating to:', method, endpoint);
        
        // Close search overlay
        closeApiSearch();
        
        // Try to find and scroll to the endpoint in the current page
        const searchSelectors = [
            `[data-endpoint="${endpoint}"]`,
            `[data-path="${endpoint}"]`,
            `[href*="${endpoint}"]`,
            `[id*="${endpoint.replace(/[^a-zA-Z0-9]/g, '')}"]`
        ];
        
        for (const selector of searchSelectors) {
            const element = document.querySelector(selector);
            if (element) {
                element.scrollIntoView({ behavior: 'smooth', block: 'center' });
                element.click();
                return;
            }
        }
        
        // If direct navigation fails, show a helpful message
        showNavigationMessage(method, endpoint);
    };
    
    function showNavigationMessage(method, endpoint) {
        const message = document.createElement('div');
        message.style.cssText = `
            position: fixed;
            top: 20px;
            right: 20px;
            background: linear-gradient(135deg, #ff6b35, #ff4500);
            color: white;
            padding: 15px 25px;
            border-radius: 8px;
            z-index: 10001;
            box-shadow: 0 4px 20px rgba(255, 107, 53, 0.4);
            max-width: 300px;
            animation: slideInRight 0.3s ease-out;
        `;
        
        message.innerHTML = `
            <div style="font-weight: bold; margin-bottom: 5px;">🎯 API Found!</div>
            <div style="font-size: 0.9rem;">
                <span style="background: rgba(255,255,255,0.2); padding: 2px 6px; border-radius: 3px; margin-right: 8px;">${method}</span>
                <span>${endpoint}</span>
            </div>
            <div style="font-size: 0.8rem; margin-top: 8px; opacity: 0.9;">
                Look for this endpoint in the sidebar or use Ctrl+K to search within Scalar
            </div>
        `;
        
        document.body.appendChild(message);
        
        // Remove message after 5 seconds
        setTimeout(() => {
            if (message.parentNode) {
                message.parentNode.removeChild(message);
            }
        }, 5000);
    }
    
    // Add slide in animation
    const slideInStyles = `
        @keyframes slideInRight {
            from {
                opacity: 0;
                transform: translateX(300px);
            }
            to {
                opacity: 1;
                transform: translateX(0);
            }
        }
    `;
    
    const animationStyleSheet = document.createElement('style');
    animationStyleSheet.textContent = slideInStyles;
    document.head.appendChild(animationStyleSheet);
    
    console.log('🚀 Enhanced API Search Filter Loaded!');
    console.log('📌 Use Ctrl+F, Alt+S, or click the floating button to search APIs');
    
})();
