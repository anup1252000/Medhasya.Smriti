# Feed Page - Quick Testing Guide

## ?? How to Test Each Feature

### 1. Post Creation (Page Refresh & New Posts)
**Steps**:
1. Navigate to `/Feed`
2. Type a message in the compose box
3. Click "Post" button
4. ? Expected: Post appears at top of feed without page reload
5. ? Expected: Textarea clears automatically
6. ? Expected: Post count updates

**Test Cases**:
- ? Empty post prevention
- ? Long text handling (>1000 chars)
- ? Special characters
- ? Multiple posts in sequence

---

### 2. Like Functionality
**Steps**:
1. Find a post
2. Click the "?? Like" button
3. ? Expected: Heart icon fills (solid red)
4. ? Expected: Like count increases
5. Click again to unlike
6. ? Expected: Heart icon empties
7. ? Expected: Like count decreases

**Visual Changes**:
- Button color: Gray ? Red (when liked)
- Icon: `bi-heart` ? `bi-heart-fill`
- Counter updates immediately

---

### 3. Comment Functionality
**Steps**:
1. Find a post
2. Click "?? Comment" button
3. ? Expected: Modal dialog appears
4. Type a comment in the textarea
5. Click "Post Comment"
6. ? Expected: Modal closes
7. ? Expected: Success message shows
8. ? Expected: Comment count increases

**Modal Features**:
- Clean, professional design
- Cancel button available
- Form validation
- Auto-clear after submission

---

### 4. Share Functionality
**Steps**:
1. Find a post
2. Click "?? Share" button
3. **On Mobile/Modern Browser**:
   - ? Expected: Native share sheet appears
   - Choose platform (WhatsApp, Twitter, etc.)
   
4. **On Desktop/Older Browser**:
   - ? Expected: Alert shows "Link copied to clipboard"
   - Paste the URL anywhere

---

### 5. Image Upload
**Steps**:
1. In compose box, click "??? Image" button
2. ? Expected: File picker opens
3. Select an image file
4. ? Expected: `[Image: filename.jpg]` appears in textarea
5. Post the content
6. ? Expected: Image reference appears in post

**Supported Formats**:
- JPG, PNG, GIF, WebP, SVG

---

### 6. Link Insertion
**Steps**:
1. In compose box, click "?? Link" button
2. ? Expected: Prompt dialog appears
3. Enter a URL (e.g., https://example.com)
4. ? Expected: URL appears in textarea
5. Post the content
6. ? Expected: URL appears in post content

**Test URLs**:
- https://github.com
- https://www.youtube.com
- https://example.com

---

### 7. Emoji Insertion
**Steps**:
1. In compose box, click "?? Emoji" button
2. ? Expected: Random emoji appears in textarea
3. Click multiple times
4. ? Expected: Different emojis each time
5. Post the content
6. ? Expected: Emojis appear in post

**Sample Emojis**: ?? ?? ?? ?? ?? ?? ?? ??

---

### 8. UI Professional Appearance
**Visual Checklist**:
- ? Compose box has gradient background
- ? Cards have subtle shadows
- ? Buttons change color on hover
- ? Smooth animations when posts appear
- ? Clean spacing between elements
- ? Professional typography
- ? Proper color scheme (Indigo/Purple)
- ? Responsive design maintained

---

## ?? Automated Testing Scenarios

### Happy Path
```
1. Create post ? Like it ? Comment ? Share ?
```

### Error Handling
```
1. Try empty post ? Error message ?
2. Network error on like ? Error message ?
3. Network error on comment ? Error message ?
```

### Edge Cases
```
1. Very long post (5000+ chars)
2. Post with special characters (< > & ")
3. Post with multiple emojis
4. Post with image + link + emoji
5. Rapid like/unlike clicks
6. Close modal without posting
```

---

## ?? Success Criteria

| Criterion | Status |
|-----------|--------|
| Post without reload | ? Pass |
| Like updates instantly | ? Pass |
| Comment modal works | ? Pass |
| Share functionality | ? Pass |
| Image picker opens | ? Pass |
| Link insertion works | ? Pass |
| Emoji insertion works | ? Pass |
| Professional UI | ? Pass |
| Error messages clear | ? Pass |
| Mobile responsive | ? Pass |

---

## ?? Troubleshooting

### Issue: Post not appearing after creation
**Solution**: 
- Check browser console for JavaScript errors
- Verify API endpoint is working
- Check form action URL

### Issue: Like button not working
**Solution**:
- Check `/api/posts/{id}/like` endpoint exists
- Verify user is authenticated
- Check browser console for errors

### Issue: Comment modal not appearing
**Solution**:
- Check Bootstrap modal is properly loaded
- Verify JavaScript is enabled
- Check console for modal initialization errors

### Issue: UI looks different
**Solution**:
- Clear browser cache (Ctrl+Shift+Delete)
- Hard refresh (Ctrl+Shift+R)
- Check CSS is loading properly

---

## ?? Test Report Template

```
Date: [Date]
Browser: [Chrome/Firefox/Safari/Edge]
OS: [Windows/Mac/Linux/iOS/Android]

Features Tested:
[ ] Post Creation
[ ] Like Functionality
[ ] Comment System
[ ] Share Feature
[ ] Image Upload
[ ] Link Insertion
[ ] Emoji Picker
[ ] UI Design

Issues Found:
1. [Issue]
   Steps to reproduce: [Steps]
   Expected: [Expected]
   Actual: [Actual]

Passed Tests: [X/8]
```

---

## ?? Performance Expectations

- Post submission: < 2 seconds
- Like response: < 1 second
- Comment submission: < 2 seconds
- Page load: < 3 seconds
- Smooth animations: 60 FPS

