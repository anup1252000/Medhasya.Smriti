/**
 * Medhasya Web Application - Main JavaScript
 * Handles UI interactions, API calls, and general application logic
 */

// Global configuration
window.MedhasyaConfig = {
    apiBaseUrl: 'https://localhost:5001',
    webBaseUrl: 'https://localhost:5004',
    environment: 'development',
    version: '1.0.0',
    features: {
        signalR: true,
        realTimeNotifications: true,
        offlineSupport: false,
     serviceWorker: false
    }
};

/**
 * Utility class for API interactions
 */
class ApiClient {
    constructor(baseUrl = window.MedhasyaConfig.apiBaseUrl) {
        this.baseUrl = baseUrl;
        this.defaultHeaders = {
     'Content-Type': 'application/json',
   'Accept': 'application/json'
        };
    }

    /**
     * Get authorization token
     */
    getAuthToken() {
        return localStorage.getItem('authToken') || sessionStorage.getItem('authToken');
    }

    /**
     * Make HTTP request
     */
    async request(endpoint, options = {}) {
        const url = `${this.baseUrl}${endpoint}`;
        const token = this.getAuthToken();

    const headers = {
   ...this.defaultHeaders,
   ...options.headers
        };

        if (token) {
    headers['Authorization'] = `Bearer ${token}`;
        }

        const config = {
 method: options.method || 'GET',
            headers,
            ...options
        };

        if (options.body && typeof options.body === 'object') {
          config.body = JSON.stringify(options.body);
        }

    try {
     const response = await fetch(url, config);

if (!response.ok) {
  if (response.status === 401) {
              this.handleUnauthorized();
            }
                throw new Error(`HTTP ${response.status}: ${response.statusText}`);
        }

          const contentType = response.headers.get('content-type');
            if (contentType && contentType.includes('application/json')) {
        return await response.json();
       }
            return await response.text();
    } catch (error) {
        console.error(`API request failed: ${endpoint}`, error);
            throw error;
        }
    }

    /**
     * GET request
     */
    get(endpoint, options = {}) {
        return this.request(endpoint, { ...options, method: 'GET' });
    }

    /**
* POST request
     */
    post(endpoint, body, options = {}) {
        return this.request(endpoint, { ...options, method: 'POST', body });
    }

    /**
     * PUT request
     */
    put(endpoint, body, options = {}) {
        return this.request(endpoint, { ...options, method: 'PUT', body });
    }

    /**
     * DELETE request
     */
  delete(endpoint, options = {}) {
        return this.request(endpoint, { ...options, method: 'DELETE' });
    }

  /**
  * Handle unauthorized access
     */
    handleUnauthorized() {
        console.warn('User is not authenticated. Redirecting to login...');
  window.location.href = '/Auth/Login';
    }
}

// Create global API client instance
window.api = new ApiClient();

/**
 * Utility class for DOM manipulation and events
 */
class DOMHelper {
    /**
     * Get element by selector
     */
    static querySelector(selector) {
   return document.querySelector(selector);
    }

    /**
     * Get all elements by selector
     */
    static querySelectorAll(selector) {
     return document.querySelectorAll(selector);
    }

    /**
     * Add event listener
     */
 static addEventListener(selector, eventType, callback) {
        const elements = this.querySelectorAll(selector);
    elements.forEach(element => {
       element.addEventListener(eventType, callback);
        });
    }

    /**
     * Toggle class
*/
    static toggleClass(selector, className) {
     const elements = this.querySelectorAll(selector);
     elements.forEach(element => {
         element.classList.toggle(className);
        });
    }

    /**
     * Add class
     */
    static addClass(selector, className) {
   const elements = this.querySelectorAll(selector);
        elements.forEach(element => {
            element.classList.add(className);
        });
    }

    /**
     * Remove class
     */
    static removeClass(selector, className) {
        const elements = this.querySelectorAll(selector);
        elements.forEach(element => {
 element.classList.remove(className);
     });
    }

  /**
     * Show element
     */
    static show(selector) {
        const elements = this.querySelectorAll(selector);
        elements.forEach(element => {
          element.style.display = '';
});
    }

    /**
     * Hide element
   */
    static hide(selector) {
        const elements = this.querySelectorAll(selector);
        elements.forEach(element => {
        element.style.display = 'none';
        });
    }
}

window.DOM = DOMHelper;

/**
 * Handle page load initialization
 */
document.addEventListener('DOMContentLoaded', () => {
    console.log('Medhasya Web Application Initialized');

    // Initialize tooltips if Bootstrap is available
    if (window.bootstrap) {
const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
        tooltipTriggerList.map(tooltipTriggerEl => new window.bootstrap.Tooltip(tooltipTriggerEl));
    }

    // Set up global error handler
    window.addEventListener('error', (event) => {
        console.error('Global error:', event.error);
    });

    // Set up unhandled promise rejection handler
    window.addEventListener('unhandledrejection', (event) => {
        console.error('Unhandled promise rejection:', event.reason);
    });

    // Monitor network connectivity
    window.addEventListener('online', () => {
        console.log('Online');
 if (medhasyaSignalR && !medhasyaSignalR.isConnected) {
            medhasyaSignalR.initialize();
        }
    });

    window.addEventListener('offline', () => {
console.log('Offline');
        if (medhasyaSignalR) {
     medhasyaSignalR.updateConnectionStatus(false);
     }
    });
});

/**
 * Utility functions for common operations
 */
window.Medhasya = {
    /**
     * Format date
     */
    formatDate: (date, format = 'short') => {
  if (!date) return '';
  const d = new Date(date);
        if (format === 'short') {
    return d.toLocaleDateString();
      }
        return d.toLocaleString();
    },

    /**
     * Format time ago (e.g., "2 hours ago")
     */
    timeAgo: (date) => {
        if (!date) return '';
        const seconds = Math.floor((new Date() - new Date(date)) / 1000);

        const intervals = {
   year: 31536000,
 month: 2592000,
            week: 604800,
       day: 86400,
 hour: 3600,
            minute: 60
        };

        for (const [key, value] of Object.entries(intervals)) {
            const interval = Math.floor(seconds / value);
            if (interval >= 1) {
    return interval === 1 ? `1 ${key} ago` : `${interval} ${key}s ago`;
            }
      }

      return 'just now';
  },

    /**
     * Show error message
   */
    showError: (message) => {
  const alertDiv = document.createElement('div');
        alertDiv.className = 'alert alert-danger alert-dismissible fade show';
        alertDiv.role = 'alert';
 alertDiv.innerHTML = `
   ${message}
   <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
     `;
        document.body.insertBefore(alertDiv, document.body.firstChild);

  setTimeout(() => {
            alertDiv.remove();
        }, 5000);
 },

    /**
   * Show success message
     */
    showSuccess: (message) => {
        const alertDiv = document.createElement('div');
        alertDiv.className = 'alert alert-success alert-dismissible fade show';
        alertDiv.role = 'alert';
        alertDiv.innerHTML = `
  ${message}
     <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
   `;
 document.body.insertBefore(alertDiv, document.body.firstChild);

        setTimeout(() => {
         alertDiv.remove();
        }, 5000);
    },

    /**
     * Debounce function
     */
    debounce: (func, wait) => {
let timeout;
        return function executedFunction(...args) {
            const later = () => {
        clearTimeout(timeout);
     func(...args);
    };
            clearTimeout(timeout);
   timeout = setTimeout(later, wait);
        };
    },

    /**
     * Throttle function
     */
    throttle: (func, limit) => {
let inThrottle;
     return function (...args) {
            if (!inThrottle) {
func.apply(this, args);
       inThrottle = true;
  setTimeout(() => inThrottle = false, limit);
      }
        };
    }
};

console.log('Medhasya Site.js Loaded Successfully');
