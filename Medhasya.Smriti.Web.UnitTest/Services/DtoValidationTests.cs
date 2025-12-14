using Xunit;
using Medhasya.Smriti.Web.Models.Dtos;

namespace Medhasya.Smriti.Web.UnitTest.Services
{
    public class DtoValidationTests
    {
        [Fact]
     public void UserDto_CanBeCreated_WithAllProperties()
        {
     // Arrange & Act
            var user = new UserDto
   {
          Id = Guid.NewGuid(),
 FirstName = "John",
                LastName = "Doe",
           Email = "john@example.com",
                Bio = "Test Bio",
     ProfileImageUrl = "https://example.com/image.jpg",
                Location = "New York",
                Website = "https://example.com",
                FollowerCount = 10,
         FollowingCount = 5,
           ConnectionCount = 15,
                IsFollowing = false,
                ConnectionStatus = "Connected",
         CreatedAt = DateTime.UtcNow,
          IsOnline = true
        };

   // Assert
    Assert.NotNull(user);
   Assert.Equal("John", user.FirstName);
       Assert.Equal("Doe", user.LastName);
     Assert.Equal("John Doe", user.FullName);
   Assert.Equal("john@example.com", user.Email);
        }

        [Fact]
        public void PostDto_CanBeCreated_WithAllProperties()
        {
            // Arrange & Act
      var post = new PostDto
   {
     Id = Guid.NewGuid(),
      UserId = Guid.NewGuid(),
       Content = "This is a test post",
       User = new UserDto { FirstName = "John", LastName = "Doe" },
     ImageUrl = "https://example.com/image.jpg",
             LikeCount = 5,
       CommentCount = 2,
           ShareCount = 1,
            IsLikedByUser = false,
             CreatedAt = DateTime.UtcNow
     };

          // Assert
            Assert.NotNull(post);
            Assert.Equal("This is a test post", post.Content);
            Assert.Equal(5, post.LikeCount);
   Assert.NotNull(post.User);
}

      [Fact]
        public void CommentDto_CanBeCreated()
        {
   // Arrange & Act
          var comment = new CommentDto
         {
        Id = Guid.NewGuid(),
            PostId = Guid.NewGuid(),
           UserId = Guid.NewGuid(),
          Content = "Test comment",
      User = new UserDto { FirstName = "Jane", LastName = "Doe" },
    LikeCount = 1,
       IsLikedByUser = false,
          CreatedAt = DateTime.UtcNow
    };

  // Assert
Assert.NotNull(comment);
Assert.Equal("Test comment", comment.Content);
   Assert.Equal(1, comment.LikeCount);
        }

     [Fact]
        public void SearchResultsDto_CanBeCreated()
      {
 // Arrange & Act
        var searchResults = new SearchResultsDto
            {
             Posts = new List<PostDto>
       {
   new PostDto { Id = Guid.NewGuid(), Content = "Post 1" },
         new PostDto { Id = Guid.NewGuid(), Content = "Post 2" }
       },
   Users = new List<UserDto>
                {
        new UserDto { Id = Guid.NewGuid(), FirstName = "John", LastName = "Doe" }
      },
  TotalPostsCount = 2,
                TotalUsersCount = 1,
    CurrentPage = 1,
  PageSize = 20
            };

  // Assert
     Assert.NotNull(searchResults);
    Assert.Equal(2, searchResults.Posts.Count());
            Assert.Single(searchResults.Users);
     Assert.Equal(1, searchResults.TotalPages);
     }

        [Fact]
 public void ConnectionDto_CanBeCreated()
        {
    // Arrange & Act
            var userId = Guid.NewGuid();
            var connectedUserId = Guid.NewGuid();
         var connection = new ConnectionDto
       {
     Id = Guid.NewGuid(),
     UserId = userId,
         ConnectedUserId = connectedUserId,
             Status = "Connected",
    ConnectedUser = new UserDto { Id = connectedUserId, FirstName = "Jane", LastName = "Doe" },
            RequestingUser = new UserDto { Id = userId, FirstName = "John", LastName = "Doe" },
                CreatedAt = DateTime.UtcNow
            };

// Assert
Assert.NotNull(connection);
Assert.Equal("Connected", connection.Status);
            Assert.NotNull(connection.ConnectedUser);
 Assert.NotNull(connection.RequestingUser);
        }

        [Fact]
        public void NotificationDto_CanBeCreated()
        {
    // Arrange & Act
      var notification = new NotificationDto
  {
        Id = Guid.NewGuid(),
    UserId = Guid.NewGuid(),
          Type = "Like",
   Title = "Someone liked your post",
      Message = "John Doe liked your post",
                RelatedEntityId = Guid.NewGuid(),
        RelatedEntityType = "Post",
             SenderUser = new UserDto { FirstName = "John", LastName = "Doe" },
     IsRead = false,
     CreatedAt = DateTime.UtcNow
        };

      // Assert
    Assert.NotNull(notification);
  Assert.Equal("Like", notification.Type);
     Assert.False(notification.IsRead);
        }

     [Fact]
        public void MultiplePostsDto_ListOperations()
  {
      // Arrange & Act
   var posts = new List<PostDto>
   {
        new PostDto { Id = Guid.NewGuid(), Content = "Post 1", LikeCount = 5 },
      new PostDto { Id = Guid.NewGuid(), Content = "Post 2", LikeCount = 10 },
   new PostDto { Id = Guid.NewGuid(), Content = "Post 3", LikeCount = 3 }
    };

     // Assert
            Assert.NotEmpty(posts);
      Assert.Equal(3, posts.Count);
            Assert.Equal("Post 1", posts.First().Content);
            Assert.Equal(10, posts.ElementAt(1).LikeCount);
        }

 [Fact]
        public void FollowDto_CanBeCreated()
        {
    // Arrange & Act
   var followerId = Guid.NewGuid();
     var followingId = Guid.NewGuid();
          var follow = new FollowDto
   {
         Id = Guid.NewGuid(),
       FollowerId = followerId,
                FollowingId = followingId,
     Follower = new UserDto { Id = followerId, FirstName = "John", LastName = "Doe" },
                Following = new UserDto { Id = followingId, FirstName = "Jane", LastName = "Smith" },
              CreatedAt = DateTime.UtcNow
            };

        // Assert
            Assert.NotNull(follow);
          Assert.NotNull(follow.Follower);
  Assert.NotNull(follow.Following);
   Assert.Equal(followerId, follow.FollowerId);
            Assert.Equal(followingId, follow.FollowingId);
        }

        [Fact]
        public void LikeDto_CanBeCreated()
     {
    // Arrange & Act
 var like = new LikeDto
     {
 Id = Guid.NewGuid(),
      PostId = Guid.NewGuid(),
   UserId = Guid.NewGuid(),
           User = new UserDto { FirstName = "John", LastName = "Doe" },
    CreatedAt = DateTime.UtcNow
        };

            // Assert
     Assert.NotNull(like);
          Assert.NotNull(like.User);
       Assert.Equal("John Doe", like.User.FullName);
        }
    }
}
