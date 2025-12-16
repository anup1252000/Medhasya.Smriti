// Feed Interactions JavaScript for Home Page
// Handles likes, comments, shares, and other post interactions

// Show toast notification
function showToast(message, type = 'info') {
    const toast = document.createElement('div');
    toast.className = `toast-notification ${type}`;
    toast.innerHTML = message;
    document.body.appendChild(toast);
    
    setTimeout(() => {
        toast.style.animation = 'slideOut 0.3s ease-out forwards';
        setTimeout(() => toast.remove(), 300);
    }, 3000);
}

// Like/Unlike Post
async function likePost(postId, button) {
    try {
        button.disabled = true;
        const isCurrentlyLiked = button.classList.contains('liked');
        const handler = isCurrentlyLiked ? 'Unlike' : 'Like';
        
        const response = await fetch(`/Feed?handler=${handler}`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Accept': 'application/json'
            },
            body: JSON.stringify({ postId: postId })
        });
        
        if (response.ok) {
            const result = await response.json();
            
            button.classList.toggle('liked');
            const icon = button.querySelector('i');
            
            if (button.classList.contains('liked')) {
                icon.classList.remove('bi-heart');
                icon.classList.add('bi-heart-fill');
            } else {
                icon.classList.remove('bi-heart-fill');
                icon.classList.add('bi-heart');
            }
            
            const postCard = document.querySelector(`[data-post-id="${postId}"]`);
            const likeCountSpan = postCard.querySelector('.like-count');
            if (result.likeCount !== undefined) {
                likeCountSpan.textContent = result.likeCount;
            }
            
            showToast(button.classList.contains('liked') ? '?? Liked!' : '?? Unliked', 'success');
        } else {
            showToast('Failed to update like', 'error');
        }
    } catch (error) {
        console.error('Error:', error);
        showToast('Error: ' + error.message, 'error');
    } finally {
        button.disabled = false;
    }
}

// Open/Close Comment Form
function openCommentForm(postId) {
    const form = document.getElementById(`commentForm-${postId}`);
    if (form) {
        form.style.display = form.style.display === 'none' ? 'block' : 'none';
        if (form.style.display === 'block') {
            const textarea = form.querySelector('textarea');
            if (textarea) textarea.focus();
        }
    }
}

// Submit Comment
async function submitComment(postId, button) {
    const form = document.getElementById(`commentForm-${postId}`);
    const textarea = form?.querySelector('textarea');
    const content = textarea?.value.trim();
    
    if (!content) {
        showToast('Please enter a comment', 'error');
        return;
    }

    try {
        button.disabled = true;
        
        const response = await fetch('/Feed?handler=Comment', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Accept': 'application/json'
            },
            body: JSON.stringify({
                postId: postId,
                commentContent: content
            })
        });
        
        if (response.ok) {
            const result = await response.json();
            
            if (result.success) {
                textarea.value = '';
                form.style.display = 'none';
                
                const postCard = document.querySelector(`[data-post-id="${postId}"]`);
                const commentCountSpan = postCard.querySelector('.comment-count');
                commentCountSpan.textContent = parseInt(commentCountSpan.textContent) + 1;
                
                showToast('Comment posted!', 'success');
            } else {
                showToast(result.message || 'Failed to post comment', 'error');
            }
        } else {
            showToast('Failed to post comment', 'error');
        }
    } catch (error) {
        console.error('Error:', error);
        showToast('Error posting comment', 'error');
    } finally {
        button.disabled = false;
    }
}

// Toggle Comments Section
async function toggleComments(postId) {
    const commentsSection = document.getElementById(`comments-${postId}`);
    const isVisible = commentsSection.style.display === 'block';
    
    // Hide all other comments sections
    document.querySelectorAll('.comments-section').forEach(section => {
        section.style.display = 'none';
    });
    
    if (isVisible) {
        commentsSection.style.display = 'none';
        return;
    }
    
    commentsSection.style.display = 'block';
    const loadingDiv = commentsSection.querySelector('.comments-loading');
    const listDiv = commentsSection.querySelector('.comments-list');
    
    if (loadingDiv) loadingDiv.style.display = 'flex';
    if (listDiv) listDiv.innerHTML = '';
    
    try {
        const response = await fetch(`/Feed?handler=GetComments&postId=${postId}`, {
            method: 'GET',
            headers: { 'Accept': 'application/json' }
        });
        
        if (loadingDiv) loadingDiv.style.display = 'none';
        
        if (response.ok) {
            const data = await response.json();
            
            if (data.success && data.comments && data.comments.length > 0) {
                listDiv.innerHTML = '';
                data.comments.forEach(comment => {
                    const userName = comment.user?.fullName || 'Unknown User';
                    const userInitial = (comment.user?.firstName?.[0] || '?').toUpperCase();
                    const createdAt = new Date(comment.createdAt).toLocaleString('en-US', {
                        month: 'short', day: 'numeric', hour: '2-digit', minute: '2-digit'
                    });
                    
                    const commentElement = document.createElement('div');
                    commentElement.className = 'comment';
                    commentElement.innerHTML = `
                        <div class="comment-avatar">${userInitial}</div>
                        <div class="comment-body">
                            <a href="/Profile?id=${comment.userId}" class="text-decoration-none fw-medium" style="color: #050505; font-size: 13px;">
                                ${userName}
                            </a>
                            <div style="font-size: 15px; color: #050505; margin-top: 2px;">
                                ${comment.content}
                            </div>
                            <small class="text-muted" style="font-size: 12px;">${createdAt}</small>
                        </div>
                    `;
                    listDiv.appendChild(commentElement);
                });
            } else {
                listDiv.innerHTML = `
                    <div class="text-center py-4">
                        <i class="bi bi-chat-dots text-muted" style="font-size: 32px;"></i>
                        <p class="text-muted mb-0 mt-2">No comments yet</p>
                        <small class="text-muted">Be the first to comment!</small>
                    </div>
                `;
            }
        } else {
            listDiv.innerHTML = '<div class="p-3 text-center text-danger">Failed to load comments</div>';
        }
    } catch (error) {
        console.error('Error:', error);
        if (loadingDiv) loadingDiv.style.display = 'none';
        listDiv.innerHTML = '<div class="p-3 text-center text-danger">Error loading comments</div>';
    }
}

// Show Who Liked
async function showLikedBy(postId) {
    const modal = document.getElementById(`likesModal-${postId}`);
    const listContainer = modal.querySelector('.likes-list');
    
    modal.style.display = 'flex';
    listContainer.innerHTML = `
        <div class="text-center py-4">
            <div class="spinner-border text-primary" role="status"></div>
            <p class="mt-2 text-muted mb-0">Loading...</p>
        </div>
    `;
    
    try {
        const response = await fetch(`/Feed?handler=GetLikes&postId=${postId}`, {
            method: 'GET',
            headers: { 'Accept': 'application/json' }
        });

        if (response.ok) {
            const data = await response.json();
            listContainer.innerHTML = '';
            
            if (data.success && data.likedBy && data.likedBy.length > 0) {
                data.likedBy.forEach(user => {
                    const userInitial = user.firstName?.[0] || '?';
                    const userItem = document.createElement('div');
                    userItem.className = 'like-item';
                    userItem.innerHTML = `
                        <div class="user-avatar">${userInitial}</div>
                        <div class="user-info">
                            <a href="/Profile?id=${user.userId}" class="user-name">
                                ${user.fullName || 'Unknown User'}
                            </a>
                            <span class="liked-time">
                                <i class="bi bi-heart-fill text-danger"></i> Liked this post
                            </span>
                        </div>
                    `;
                    listContainer.appendChild(userItem);
                });
            } else {
                listContainer.innerHTML = `
                    <div class="empty-state">
                        <i class="bi bi-heart"></i>
                        <p class="mb-0">No likes yet</p>
                    </div>
                `;
            }
        } else {
            listContainer.innerHTML = '<div class="p-3 text-center text-danger">Failed to load</div>';
        }
    } catch (error) {
        console.error('Error:', error);
        listContainer.innerHTML = '<div class="p-3 text-center text-danger">Error loading</div>';
    }
}

// Hide Likes Modal
function hideLikedBy(postId) {
    const modal = document.getElementById(`likesModal-${postId}`);
    modal.style.display = 'none';
}

// Close modal when clicking outside
document.addEventListener('click', function(e) {
    if (e.target.classList.contains('likes-modal')) {
        e.target.style.display = 'none';
    }
});

// Share Post
function sharePost(postId) {
    try {
        const shareUrl = `${window.location.origin}/Feed?post=${postId}`;
        
        if (navigator.share) {
            navigator.share({
                title: 'Medhasya Post',
                url: shareUrl,
                text: 'Check out this post!'
            }).catch(() => {
                navigator.clipboard.writeText(shareUrl);
                showToast('Link copied to clipboard!', 'success');
            });
        } else {
            navigator.clipboard.writeText(shareUrl);
            showToast('Link copied to clipboard!', 'success');
        }
    } catch (error) {
        showToast('Failed to share', 'error');
    }
}

// Image Upload
let selectedImageFile = null;

document.getElementById('btnImage')?.addEventListener('click', function(e) {
    e.preventDefault();
    document.getElementById('imageInput').click();
});

document.getElementById('imageInput')?.addEventListener('change', function(e) {
    const file = e.target.files[0];
    if (file) {
        const validTypes = ['image/jpeg', 'image/png', 'image/gif', 'image/webp'];
        if (!validTypes.includes(file.type)) {
            showToast('Please select a valid image file', 'error');
            this.value = '';
            return;
        }
        
        if (file.size > 5 * 1024 * 1024) {
            showToast('Image size must be less than 5MB', 'error');
            this.value = '';
            return;
        }
        
        selectedImageFile = file;
        
        const reader = new FileReader();
        reader.onload = function(event) {
            document.getElementById('imagePreviewImg').src = event.target.result;
            document.getElementById('imageFileName').textContent = file.name;
            document.getElementById('imagePreviewContainer').style.display = 'block';
        };
        reader.readAsDataURL(file);
        
        showToast(`Image selected: ${file.name}`, 'success');
    }
});

function removeImagePreview() {
    document.getElementById('imagePreviewContainer').style.display = 'none';
    document.getElementById('imagePreviewImg').src = '';
    document.getElementById('imageFileName').textContent = '';
    document.getElementById('imageInput').value = '';
    selectedImageFile = null;
}

// Emoji Picker
document.getElementById('btnEmoji')?.addEventListener('click', function(e) {
    e.preventDefault();
    const textarea = document.getElementById('postContent');
    const emojis = ['??', '??', '??', '??', '??', '??', '??', '??', '??', '??'];
    const selected = emojis[Math.floor(Math.random() * emojis.length)];
    textarea.value += selected;
    textarea.focus();
});

// Post Form Submission
document.getElementById('composeForm')?.addEventListener('submit', async function(e) {
    e.preventDefault();
    const content = document.getElementById('postContent').value.trim();
    const imageInput = document.getElementById('imageInput');
    const hasImage = imageInput.files && imageInput.files.length > 0;

    if (!content && !hasImage) {
        showToast('Please enter some content or add an image', 'error');
        return;
    }

    try {
        const formData = new FormData(this);
        
        const response = await fetch(this.action, {
            method: 'POST',
            body: formData
        });

        if (response.ok) {
            document.getElementById('postContent').value = '';
            removeImagePreview();
            showToast('Post created successfully!', 'success');
            
            setTimeout(() => location.reload(), 500);
        } else {
            showToast('Failed to create post', 'error');
        }
    } catch (error) {
        console.error('Error:', error);
        showToast('Error creating post', 'error');
    }
});
