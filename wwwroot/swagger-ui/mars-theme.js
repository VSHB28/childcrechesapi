// Mars Theme JavaScript for Swagger UI
(function() {
    'use strict';
    
    // Wait for Swagger UI to load
    document.addEventListener('DOMContentLoaded', function() {
        // Add Mars theme class to body
        document.body.classList.add('mars-theme');
        
        // Initialize Mars theme features
        initMarsTheme();
        
        // Watch for dynamic content changes
        observeDOMChanges();
        
        // Add Mars-themed console message
        console.log(
            '%c🚀 Mars Theme Activated! %c\n' +
            'Welcome to API Explorer\n' +
            'Powered by Mars Theme for Swagger UI',
            'color: #ff6b35; font-size: 16px; font-weight: bold; text-shadow: 0 0 10px rgba(255, 107, 53, 0.5);',
            'color: #cccccc; font-size: 12px;'
        );
    });
    
    function initMarsTheme() {
        // Add custom Mars header
        addMarsHeader();
        
        // Enhance operation blocks
        enhanceOperationBlocks();
        
        // Add Mars-themed tooltips
        addMarsTooltips();
        
        // Initialize Mars animations
        initMarsAnimations();
        
        // Add keyboard shortcuts
        addKeyboardShortcuts();
    }
    
    function addMarsHeader() {
        // Wait for Swagger UI container
        const checkForContainer = setInterval(function() {
            const container = document.querySelector('.swagger-ui');
            if (container) {
                clearInterval(checkForContainer);
                
                // Create Mars header
                const marsHeader = document.createElement('div');
                marsHeader.className = 'mars-header';
                marsHeader.innerHTML = `
                    <div class="mars-header-content">
                        <div class="mars-logo">🚀</div>
                        <div class="mars-title">
                            <h1>ChildApp-BRD API</h1>
                            <p>Mars Explorer Edition</p>
                        </div>
                        <div class="mars-status">
                            <span class="status-indicator">●</span>
                            <span>Connected to Mars Base</span>
                        </div>
                    </div>
                `;
                
                // Add header styles
                const headerStyles = `
                    .mars-header {
                        background: linear-gradient(135deg, #1a1a1a 0%, #2d1810 50%, #1a1a1a 100%);
                        border: 1px solid #ff6b35;
                        border-radius: 8px;
                        padding: 20px;
                        margin-bottom: 20px;
                        box-shadow: 0 4px 20px rgba(255, 107, 53, 0.2);
                        position: relative;
                        overflow: hidden;
                    }
                    
                    .mars-header::before {
                        content: '';
                        position: absolute;
                        top: 0;
                        left: -100%;
                        width: 100%;
                        height: 100%;
                        background: linear-gradient(90deg, transparent, rgba(255, 107, 53, 0.1), transparent);
                        animation: marsShine 3s linear infinite;
                    }
                    
                    @keyframes marsShine {
                        0% { left: -100%; }
                        100% { left: 100%; }
                    }
                    
                    .mars-header-content {
                        display: flex;
                        align-items: center;
                        justify-content: space-between;
                        position: relative;
                        z-index: 1;
                    }
                    
                    .mars-logo {
                        font-size: 3rem;
                        animation: marsRotate 4s linear infinite;
                    }
                    
                    @keyframes marsRotate {
                        from { transform: rotate(0deg); }
                        to { transform: rotate(360deg); }
                    }
                    
                    .mars-title h1 {
                        color: #ff6b35;
                        margin: 0;
                        font-size: 2rem;
                        font-weight: bold;
                        text-shadow: 0 0 10px rgba(255, 107, 53, 0.5);
                    }
                    
                    .mars-title p {
                        color: #cccccc;
                        margin: 5px 0 0 0;
                        font-size: 1rem;
                        opacity: 0.8;
                    }
                    
                    .mars-status {
                        display: flex;
                        align-items: center;
                        gap: 8px;
                        color: #4caf50;
                        font-size: 0.9rem;
                    }
                    
                    .status-indicator {
                        animation: marsPulse 2s ease-in-out infinite;
                    }
                    
                    @keyframes marsPulse {
                        0%, 100% { opacity: 1; }
                        50% { opacity: 0.3; }
                    }
                `;
                
                // Inject header styles
                const styleSheet = document.createElement('style');
                styleSheet.textContent = headerStyles;
                document.head.appendChild(styleSheet);
                
                // Insert header at the beginning of container
                container.insertBefore(marsHeader, container.firstChild);
            }
        }, 100);
    }
    
    function enhanceOperationBlocks() {
        // Use MutationObserver to catch dynamically added operations
        const observer = new MutationObserver(function(mutations) {
            mutations.forEach(function(mutation) {
                if (mutation.type === 'childList') {
                    mutation.addedNodes.forEach(function(node) {
                        if (node.nodeType === Node.ELEMENT_NODE) {
                            const operations = node.querySelectorAll('.opblock');
                            operations.forEach(enhanceOperation);
                        }
                    });
                }
            });
        });
        
        // Start observing
        observer.observe(document.body, {
            childList: true,
            subtree: true
        });
        
        // Enhance existing operations
        setTimeout(function() {
            document.querySelectorAll('.opblock').forEach(enhanceOperation);
        }, 1000);
    }
    
    function enhanceOperation(operation) {
        if (operation.classList.contains('mars-enhanced')) return;
        
        operation.classList.add('mars-enhanced');
        
        // Add Mars glow effect on hover
        operation.addEventListener('mouseenter', function() {
            this.style.boxShadow = '0 8px 32px rgba(255, 107, 53, 0.3)';
            this.style.transform = 'translateY(-4px)';
        });
        
        operation.addEventListener('mouseleave', function() {
            this.style.boxShadow = '0 2px 8px rgba(255, 107, 53, 0.1)';
            this.style.transform = 'translateY(0)';
        });
        
        // Add Mars-themed response status indicator
        const summary = operation.querySelector('.opblock-summary');
        if (summary && !summary.querySelector('.mars-status-badge')) {
            const statusBadge = document.createElement('div');
            statusBadge.className = 'mars-status-badge';
            statusBadge.innerHTML = '🔴'; // Mars planet emoji
            statusBadge.title = 'Mars API Endpoint';
            
            const badgeStyles = `
                .mars-status-badge {
                    position: absolute;
                    top: 10px;
                    right: 10px;
                    font-size: 1.2rem;
                    animation: marsOrbit 8s linear infinite;
                }
                
                @keyframes marsOrbit {
                    from { transform: rotate(0deg) translateX(20px) rotate(0deg); }
                    to { transform: rotate(360deg) translateX(20px) rotate(-360deg); }
                }
            `;
            
            if (!document.querySelector('#mars-badge-styles')) {
                const styleSheet = document.createElement('style');
                styleSheet.id = 'mars-badge-styles';
                styleSheet.textContent = badgeStyles;
                document.head.appendChild(styleSheet);
            }
            
            summary.style.position = 'relative';
            summary.appendChild(statusBadge);
        }
    }
    
    function addMarsTooltips() {
        // Add tooltips to various elements
        const tooltipElements = [
            { selector: '.btn.authorize', text: 'Launch Authentication Sequence 🚀' },
            { selector: '.btn.try-out__btn', text: 'Prepare for Mars Mission 🔴' },
            { selector: '.btn.execute', text: 'Execute Mars Command 🛸' }
        ];
        
        tooltipElements.forEach(function(item) {
            setTimeout(function() {
                document.querySelectorAll(item.selector).forEach(function(element) {
                    if (!element.hasAttribute('title')) {
                        element.setAttribute('title', item.text);
                    }
                });
            }, 2000);
        });
    }
    
    function initMarsAnimations() {
        // Add Mars particle effect
        const particleStyles = `
            .mars-particles {
                position: fixed;
                top: 0;
                left: 0;
                width: 100%;
                height: 100%;
                pointer-events: none;
                z-index: -1;
            }
            
            .mars-particle {
                position: absolute;
                width: 2px;
                height: 2px;
                background: #ff6b35;
                border-radius: 50%;
                animation: marsFloat 10s linear infinite;
                opacity: 0.3;
            }
            
            @keyframes marsFloat {
                0% {
                    transform: translateY(100vh) translateX(0);
                    opacity: 0;
                }
                10% {
                    opacity: 0.3;
                }
                90% {
                    opacity: 0.3;
                }
                100% {
                    transform: translateY(-10vh) translateX(100px);
                    opacity: 0;
                }
            }
        `;
        
        const styleSheet = document.createElement('style');
        styleSheet.textContent = particleStyles;
        document.head.appendChild(styleSheet);
        
        // Create particle container
        const particleContainer = document.createElement('div');
        particleContainer.className = 'mars-particles';
        document.body.appendChild(particleContainer);
        
        // Generate particles
        setInterval(function() {
            if (document.querySelectorAll('.mars-particle').length < 20) {
                const particle = document.createElement('div');
                particle.className = 'mars-particle';
                particle.style.left = Math.random() * 100 + '%';
                particle.style.animationDelay = Math.random() * 2 + 's';
                particle.style.animationDuration = (Math.random() * 5 + 8) + 's';
                particleContainer.appendChild(particle);
                
                // Remove particle after animation
                setTimeout(function() {
                    if (particle.parentNode) {
                        particle.parentNode.removeChild(particle);
                    }
                }, 13000);
            }
        }, 500);
    }
    
    function addKeyboardShortcuts() {
        document.addEventListener('keydown', function(e) {
            // Ctrl/Cmd + M = Toggle Mars Mode
            if ((e.ctrlKey || e.metaKey) && e.key === 'm') {
                e.preventDefault();
                toggleMarsMode();
            }
            
            // Ctrl/Cmd + Shift + R = Reload with Mars Power
            if ((e.ctrlKey || e.metaKey) && e.shiftKey && e.key === 'R') {
                e.preventDefault();
                showMarsReloadMessage();
                setTimeout(function() {
                    location.reload();
                }, 1000);
            }
        });
    }
    
    function toggleMarsMode() {
        const body = document.body;
        const isMarsMode = body.classList.toggle('mars-intensive-mode');
        
        if (isMarsMode) {
            // Intensive Mars mode
            body.style.background = 'radial-gradient(circle, #2d1810 0%, #1a0e0a 50%, #000000 100%)';
            showMarsMessage('🚀 MARS INTENSIVE MODE ACTIVATED! 🔴', '#ff6b35');
        } else {
            // Normal Mars mode
            body.style.background = '#1a1a1a';
            showMarsMessage('🌍 Returning to Earth Mode', '#4caf50');
        }
    }
    
    function showMarsReloadMessage() {
        showMarsMessage('🚀 Recharging Mars Engines... 🔋', '#ff6b35');
    }
    
    function showMarsMessage(text, color) {
        const message = document.createElement('div');
        message.style.cssText = `
            position: fixed;
            top: 20px;
            right: 20px;
            background: ${color};
            color: white;
            padding: 15px 25px;
            border-radius: 8px;
            font-weight: bold;
            z-index: 10000;
            box-shadow: 0 4px 20px rgba(0,0,0,0.3);
            transform: translateX(400px);
            transition: transform 0.3s ease;
        `;
        message.textContent = text;
        document.body.appendChild(message);
        
        // Animate in
        setTimeout(function() {
            message.style.transform = 'translateX(0)';
        }, 100);
        
        // Animate out and remove
        setTimeout(function() {
            message.style.transform = 'translateX(400px)';
            setTimeout(function() {
                if (message.parentNode) {
                    message.parentNode.removeChild(message);
                }
            }, 300);
        }, 3000);
    }
    
    function observeDOMChanges() {
        const observer = new MutationObserver(function(mutations) {
            mutations.forEach(function(mutation) {
                if (mutation.type === 'childList') {
                    // Re-apply Mars enhancements to new elements
                    setTimeout(function() {
                        addMarsTooltips();
                        document.querySelectorAll('.opblock:not(.mars-enhanced)').forEach(enhanceOperation);
                    }, 500);
                }
            });
        });
        
        observer.observe(document.body, {
            childList: true,
            subtree: true
        });
    }
    
    // Initialize Mars theme when script loads
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initMarsTheme);
    } else {
        initMarsTheme();
    }
    
})();
