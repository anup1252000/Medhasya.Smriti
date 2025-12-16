/**
 * SignalR Client Configuration for Medhasya
 * Handles real-time connections for notifications, feeds, and presence
 */

class MedhasyaSignalRClient {
    constructor() {
        this.connection = null;
        this.isConnected = false;
this.apiUrl = 'https://localhost:5001'; // API base URL
        this.hubs = {
    notification: '/hubs/notification',
  feed: '/hubs/feed',
   presence: '/hubs/presence',
      typing: '/hubs/typing-indicator',
            search: '/hubs/search',
    reaction: '/hubs/reaction'
        };
    }

    /**
     * Initialize and start SignalR connection
     */
    async initialize() {
   try {
            this.connection = new signalR.HubConnectionBuilder()
                .withUrl(this.apiUrl + this.hubs.notification, {
  accessTokenFactory: () => this.getAuthToken()
            })
   .withAutomaticReconnect([0, 2000, 10000, 30000])
    .withHubProtocol(new signalR.protocols.msgpack.MessagePackHubProtocol())
    .configureLogging(signalR.LogLevel.Warning)
   .build();

   // Connection event handlers
    this.connection.onreconnecting((error) => {
       console.log(`SignalR reconnecting: ${error}`);
        this.updateConnectionStatus(false);
         });

            this.connection.onreconnected((connectionId) => {
     console.log(`SignalR reconnected with ID: ${connectionId}`);
 this.updateConnectionStatus(true);
    });

     this.connection.onclose((error) => {
          console.log(`SignalR closed: ${error}`);
                this.updateConnectionStatus(false);
        });

    // Register hub method handlers
            this.registerHubMethods();

            // Start the connection
            await this.connection.start();
            this.isConnected = true;
            this.updateConnectionStatus(true);
 console.log('SignalR connected successfully');
        } catch (error) {
    console.error('SignalR initialization failed:', error);
            this.isConnected = false;
     this.updateConnectionStatus(false);
   // Retry connection after 5 seconds
   setTimeout(() => this.initialize(), 5000);
        }
    }

    /**
  * Register handlers for hub methods
     */
    registerHubMethods() {
     if (!this.connection) return;

        // Notification handlers
        this.connection.on('ReceiveNotification', (notification) => {
      console.log('Notification received:', notification);
         this.handleNotification(notification);
        });

        // Feed update handlers
        this.connection.on('FeedUpdated', (post) => {
console.log('Feed updated:', post);
      this.handleFeedUpdate(post);
        });

      // Presence handlers
   this.connection.on('UserOnline', (userId) => {
console.log('User online:', userId);
     this.handleUserOnline(userId);
        });

        this.connection.on('UserOffline', (userId) => {
            console.log('User offline:', userId);
      this.handleUserOffline(userId);
        });

        // Typing indicator handlers
        this.connection.on('UserTyping', (userId, userName) => {
  console.log(`${userName} is typing...`);
            this.handleUserTyping(userId, userName);
        });

        this.connection.on('UserStoppedTyping', (userId) => {
 console.log('User stopped typing:', userId);
       this.handleUserStoppedTyping(userId);
        });

        // Search hub handlers
        this.connection.on('SearchResultsUpdated', (results) => {
     console.log('Search results updated:', results);
            this.handleSearchUpdate(results);
   });

        // Reaction handlers
        this.connection.on('ReactionAdded', (postId, reaction) => {
            console.log('Reaction added:', postId, reaction);
        this.handleReactionAdded(postId, reaction);
      });

  this.connection.on('ReactionRemoved', (postId, reactionId) => {
            console.log('Reaction removed:', postId, reactionId);
  this.handleReactionRemoved(postId, reactionId);
    });
    }

    /**
     * Get authentication token from storage
     */
    getAuthToken() {
 // Get token from localStorage or sessionStorage
        const token = localStorage.getItem('authToken') || sessionStorage.getItem('authToken');
        return token || '';
    }

    /**
     * Update UI connection status indicator
     */
    updateConnectionStatus(isConnected) {
        const statusIndicator = document.getElementById('signalr-status');
        if (statusIndicator) {
            if (isConnected) {
         statusIndicator.classList.remove('disconnected');
 statusIndicator.classList.add('connected');
         statusIndicator.title = 'Connected to real-time updates';
            } else {
    statusIndicator.classList.remove('connected');
         statusIndicator.classList.add('disconnected');
           statusIndicator.title = 'Disconnected from real-time updates';
      }
    }
    }

    /**
     * Handle incoming notification
     */
    handleNotification(notification) {
        // Update notification badge
        const badge = document.querySelector('[data-notification-badge]');
        if (badge) {
    const count = parseInt(badge.textContent) || 0;
            badge.textContent = count + 1;
        }

  // Show toast notification
        this.showToast('notification', notification.message, notification.type);

        // Dispatch custom event
        window.dispatchEvent(new CustomEvent('medhasya:notification', { detail: notification }));
    }

    /**
     * Handle feed update
     */
    handleFeedUpdate(post) {
        console.log('New post in feed:', post);
        // Dispatch custom event
   window.dispatchEvent(new CustomEvent('medhasya:feed-update', { detail: post }));
    }

    /**
     * Handle user online status
     */
    handleUserOnline(userId) {
      const userElement = document.querySelector(`[data-user-id="${userId}"]`);
        if (userElement) {
    userElement.classList.add('online');
            userElement.classList.remove('offline');
        }
        // Dispatch custom event
        window.dispatchEvent(new CustomEvent('medhasya:user-online', { detail: { userId } }));
  }

    /**
     * Handle user offline status
     */
    handleUserOffline(userId) {
   const userElement = document.querySelector(`[data-user-id="${userId}"]`);
    if (userElement) {
         userElement.classList.remove('online');
        userElement.classList.add('offline');
        }
        // Dispatch custom event
        window.dispatchEvent(new CustomEvent('medhasya:user-offline', { detail: { userId } }));
    }

    /**
     * Handle user typing indicator
   */
    handleUserTyping(userId, userName) {
      const typingIndicator = document.querySelector(`[data-typing-indicator="${userId}"]`);
        if (typingIndicator) {
   typingIndicator.textContent = `${userName} is typing...`;
     typingIndicator.classList.add('visible');
        }
    }

    /**
     * Handle user stopped typing
     */
    handleUserStoppedTyping(userId) {
        const typingIndicator = document.querySelector(`[data-typing-indicator="${userId}"]`);
        if (typingIndicator) {
     typingIndicator.classList.remove('visible');
   }
    }

  /**
     * Handle search results update
     */
    handleSearchUpdate(results) {
   console.log('Search results updated:', results);
        // Dispatch custom event
    window.dispatchEvent(new CustomEvent('medhasya:search-update', { detail: results }));
    }

  /**
     * Handle reaction added
   */
    handleReactionAdded(postId, reaction) {
        const postElement = document.querySelector(`[data-post-id="${postId}"]`);
     if (postElement) {
const reactionElement = postElement.querySelector('.reaction-count');
            if (reactionElement) {
                const count = parseInt(reactionElement.textContent) || 0;
     reactionElement.textContent = count + 1;
  }
        }
        // Dispatch custom event
        window.dispatchEvent(new CustomEvent('medhasya:reaction-added', { detail: { postId, reaction } }));
  }

    /**
  * Handle reaction removed
     */
    handleReactionRemoved(postId, reactionId) {
        const postElement = document.querySelector(`[data-post-id="${postId}"]`);
      if (postElement) {
            const reactionElement = postElement.querySelector('.reaction-count');
     if (reactionElement) {
       const count = Math.max(0, parseInt(reactionElement.textContent) - 1);
   reactionElement.textContent = count;
            }
        }
        // Dispatch custom event
        window.dispatchEvent(new CustomEvent('medhasya:reaction-removed', { detail: { postId, reactionId } }));
  }

 /**
     * Show toast notification
     */
    showToast(type, message, severity = 'info') {
        const toastContainer = document.getElementById('toast-container') || this.createToastContainer();

      const toast = document.createElement('div');
        toast.className = `toast toast-${severity}`;
      toast.setAttribute('role', 'alert');
        toast.setAttribute('aria-live', 'assertive');
toast.setAttribute('aria-atomic', 'true');

   const toastBody = document.createElement('div');
        toastBody.className = 'toast-body';
    toastBody.textContent = message;

        toast.appendChild(toastBody);
  toastContainer.appendChild(toast);

        // Show toast
        if (window.bootstrap && window.bootstrap.Toast) {
   const bsToast = new window.bootstrap.Toast(toast);
            bsToast.show();
        }

        // Auto-remove after 5 seconds
        setTimeout(() => {
            toast.remove();
        }, 5000);
    }

    /**
     * Create toast container if it doesn't exist
     */
    createToastContainer() {
   const container = document.createElement('div');
        container.id = 'toast-container';
      container.className = 'toast-container position-fixed bottom-0 end-0 p-3';
        document.body.appendChild(container);
  return container;
    }

    /**
     * Send typing indicator
     */
    async notifyTyping() {
        if (this.connection && this.isConnected) {
   try {
 await this.connection.invoke('NotifyTyping');
      } catch (error) {
         console.error('Error sending typing notification:', error);
      }
        }
    }

    /**
     * Send stopped typing indicator
   */
    async notifyStoppedTyping() {
 if (this.connection && this.isConnected) {
            try {
                await this.connection.invoke('NotifyStoppedTyping');
    } catch (error) {
      console.error('Error sending stopped typing notification:', error);
  }
        }
    }

    /**
     * Broadcast presence
     */
    async broadcastPresence(status = 'online') {
        if (this.connection && this.isConnected) {
            try {
        await this.connection.invoke('BroadcastPresence', status);
   } catch (error) {
        console.error('Error broadcasting presence:', error);
        }
        }
    }

  /**
     * Disconnect SignalR connection
     */
    async disconnect() {
        if (this.connection) {
         try {
          await this.connection.stop();
                this.isConnected = false;
        this.updateConnectionStatus(false);
                console.log('SignalR disconnected');
            } catch (error) {
     console.error('Error disconnecting SignalR:', error);
  }
        }
    }
}

// Initialize SignalR client when DOM is ready
let medhasyaSignalR = null;

document.addEventListener('DOMContentLoaded', () => {
    // Only initialize if user is authenticated
    const authToken = localStorage.getItem('authToken') || sessionStorage.getItem('authToken');
    if (authToken) {
        medhasyaSignalR = new MedhasyaSignalRClient();
medhasyaSignalR.initialize().catch(error => {
   console.error('Failed to initialize SignalR:', error);
        });
    }
});

// Cleanup on page unload
window.addEventListener('beforeunload', () => {
    if (medhasyaSignalR) {
    medhasyaSignalR.disconnect();
 }
});

// Export for use in other scripts
if (typeof module !== 'undefined' && module.exports) {
    module.exports = MedhasyaSignalRClient;
}
