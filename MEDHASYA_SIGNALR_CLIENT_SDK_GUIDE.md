# ?? MEDHASYA SIGNALR CLIENT SDK GUIDE

## Overview

This guide provides the implementation for connecting client applications to Medhasya.Smriti real-time services via SignalR.

---

## Hub Endpoints

```
Notifications:   https://api.medhasya.com/hubs/notifications
Feed:  https://api.medhasya.com/hubs/feed
Presence:        https://api.medhasya.com/hubs/presence
Reactions:   https://api.medhasya.com/hubs/reactions
Typing:          https://api.medhasya.com/hubs/typing
Search:        https://api.medhasya.com/hubs/search
```

---

## JavaScript/TypeScript Client

### Installation

```bash
npm install @microsoft/signalr
```

### Connection Setup

```typescript
import * as signalR from "@microsoft/signalr";

const connection = new signalR.HubConnectionBuilder()
    .withUrl("https://api.medhasya.com/hubs/feed")
    .withAutomaticReconnect()
    .withHubProtocol(new signalR.JsonHubProtocol())
    .build();

connection.start().catch(err => console.error(err));
```

### Listening to Real-Time Events

```typescript
// Listen for new posts
connection.on("ReceiveNewPost", (feedUpdate) => {
    console.log("New post:", feedUpdate);
    // Update UI
});

// Listen for notifications
connection.on("ReceiveNotification", (notification) => {
  console.log("Notification:", notification);
    // Show notification toast
});

// Listen for typing indicators
connection.on("UserTyping", (data) => {
 console.log(`${data.userName} is typing...`);
});

// Listen for presence updates
connection.on("UserOnline", (presenceUpdate) => {
    console.log(`${presenceUpdate.userName} is online`);
});

// Listen for engagement updates
connection.on("LikeCountUpdated", (data) => {
    console.log(`Post ${data.postId} now has ${data.likeCount} likes`);
});
```

### Sending Events

```typescript
// Notify typing
await connection.invoke("NotifyTyping", postId, userName);

// Stop typing
await connection.invoke("NotifyStoppedTyping", postId, userName);

// Subscribe to trending topics
await connection.invoke("SubscribeToTrendingTopics");

// Subscribe to search query
await connection.invoke("SubscribeToSearchQuery", "C#");

// Join typing group
await connection.invoke("JoinPostTypingGroup", postId);
```

---

## .NET Client

### Installation

```bash
dotnet add package Microsoft.AspNetCore.SignalR.Client
```

### Connection Setup

```csharp
using Microsoft.AspNetCore.SignalR.Client;

var connection = new HubConnectionBuilder()
    .WithUrl("https://api.medhasya.com/hubs/feed")
    .WithAutomaticReconnect()
    .Build();

await connection.StartAsync();
```

### Event Listeners

```csharp
connection.On<FeedUpdate>("ReceiveNewPost", feedUpdate =>
{
    Console.WriteLine($"New post from {feedUpdate.AuthorName}");
});

connection.On<NotificationMessage>("ReceiveNotification", notification =>
{
    Console.WriteLine($"Notification: {notification.Title}");
});
```

---

## React Component Example

```typescript
import React, { useEffect, useState } from "react";
import * as signalR from "@microsoft/signalr";

export const FeedComponent: React.FC = () => {
    const [posts, setPosts] = useState<FeedUpdate[]>([]);
    const [connection, setConnection] = useState<signalR.HubConnection | null>(null);

    useEffect(() => {
        const newConnection = new signalR.HubConnectionBuilder()
            .withUrl("https://api.medhasya.com/hubs/feed")
 .withAutomaticReconnect()
            .build();

        newConnection.on("ReceiveNewPost", (feedUpdate: FeedUpdate) => {
    setPosts(prev => [feedUpdate, ...prev]);
        });

        newConnection.on("PostUpdateReceived", (feedUpdate: FeedUpdate) => {
     setPosts(prev => prev.map(p => p.PostId === feedUpdate.PostId ? feedUpdate : p));
        });

        newConnection.start()
            .catch(err => console.error("Connection failed:", err));

        setConnection(newConnection);

        return () => {
         newConnection.stop();
        };
    }, []);

    return (
      <div className="feed">
    {posts.map(post => (
         <div key={post.PostId} className="post">
     <h3>{post.AuthorName}</h3>
     <p>{post.Content}</p>
          <div className="engagement">
      <span>?? {post.LikesCount}</span>
               <span>?? {post.CommentsCount}</span>
       </div>
      </div>
            ))}
        </div>
    );
};
```

---

## Vue Component Example

```vue
<template>
  <div class="feed">
    <div v-for="post in posts" :key="post.postId" class="post">
      <h3>{{ post.authorName }}</h3>
      <p>{{ post.content }}</p>
      <div class="engagement">
        <span>?? {{ post.likesCount }}</span>
        <span>?? {{ post.commentsCount }}</span>
      </div>
    </div>
  </div>
</template>

<script>
import * as signalR from "@microsoft/signalr";

export default {
  data() {
    return {
      posts: [],
      connection: null
    };
  },
  mounted() {
    this.connection = new signalR.HubConnectionBuilder()
      .withUrl("https://api.medhasya.com/hubs/feed")
      .withAutomaticReconnect()
      .build();

    this.connection.on("ReceiveNewPost", (feedUpdate) => {
      this.posts.unshift(feedUpdate);
    });

    this.connection.start().catch(err => console.error(err));
  },
  beforeUnmount() {
    this.connection.stop();
  }
};
</script>
```

---

## Angular Service

```typescript
import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { Subject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class SignalRService {
  private connection: signalR.HubConnection;
  
  public newPost$ = new Subject<FeedUpdate>();
  public notification$ = new Subject<NotificationMessage>();
  public userOnline$ = new Subject<PresenceUpdate>();

  constructor() {
  this.connection = new signalR.HubConnectionBuilder()
      .withUrl("https://api.medhasya.com/hubs/feed")
      .withAutomaticReconnect()
      .build();
  }

  public connect(): Promise<void> {
    return this.connection.start().then(() => {
      this.setupListeners();
    });
  }

  private setupListeners(): void {
    this.connection.on("ReceiveNewPost", (update) => {
      this.newPost$.next(update);
    });

  this.connection.on("ReceiveNotification", (notif) => {
      this.notification$.next(notif);
    });

    this.connection.on("UserOnline", (presence) => {
   this.userOnline$.next(presence);
    });
  }

  public notifyTyping(postId: string, userName: string): Promise<void> {
    return this.connection.invoke("NotifyTyping", postId, userName);
  }

  public disconnect(): Promise<void> {
    return this.connection.stop();
  }
}
```

---

## Authentication

Include Bearer token in connection:

```typescript
const connection = new signalR.HubConnectionBuilder()
    .withUrl("https://api.medhasya.com/hubs/feed", {
     accessTokenFactory: () => getAuthToken() // Your auth token provider
    })
    .build();
```

---

## Error Handling

```typescript
connection.onreconnecting(() => {
    console.log("Reconnecting...");
});

connection.onreconnected(() => {
    console.log("Reconnected!");
});

connection.onclose(() => {
    console.log("Disconnected");
});
```

---

## Performance Tips

1. **Use Automatic Reconnect**: Automatically handles disconnections
2. **Debounce Events**: Debounce frequent events like typing indicators
3. **Batch Updates**: Combine multiple updates into single broadcast
4. **Clean Up**: Always call `.stop()` when component unmounts
5. **Use Message Compression**: Enable compression in hub configuration

---

## Message Types

### FeedUpdate
```typescript
{
  postId: "guid",
  userId: "guid",
  authorName: "John Doe",
  content: "Post content",
  mediaUrl: "url",
  createdAt: "2025-11-30T10:00:00Z",
  updateType: "Created|Updated|Deleted|Comment",
  likesCount: 5,
  commentsCount: 3
}
```

### NotificationMessage
```typescript
{
  id: "guid",
  type: "Like|Comment|Follow|Share",
  title: "John liked your post",
  message: "Post content preview...",
  relatedEntityId: "guid",
  createdAt: "2025-11-30T10:00:00Z",
  isRead: false
}
```

### PresenceUpdate
```typescript
{
  userId: "guid",
  userName: "John Doe",
  isOnline: true,
  lastSeen: "2025-11-30T10:00:00Z",
  currentActivity: "Browsing"
}
```

---

**Ready to integrate SignalR into your client applications!**

