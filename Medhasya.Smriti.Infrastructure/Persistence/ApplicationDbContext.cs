using Medhasya.Smriti.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Medhasya.Smriti.Infrastructure.Persistence;

/// <summary>
/// Entity Framework Core DbContext for the Medhasya.Smriti application.
/// Manages all database entities and their relationships including Users, Posts, Comments, Likes, and user profile information.
/// </summary>
public class ApplicationDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the ApplicationDbContext.
    /// </summary>
    /// <param name="options">The DbContext options containing database configuration.</param>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // Core social entities
    /// <summary>Gets or sets the Users table.</summary>
    public DbSet<User> Users => Set<User>();

    // User profile information
    /// <summary>Gets or sets the Experiences table containing user work experience records.</summary>
    public DbSet<Experience> Experiences => Set<Experience>();
    /// <summary>Gets or sets the Educations table containing user education records.</summary>
    public DbSet<Education> Educations => Set<Education>();
    /// <summary>Gets or sets the Skills table containing user skills.</summary>
    public DbSet<Skill> Skills => Set<Skill>();

    // Social network entities
    /// <summary>Gets or sets the Connections table containing connection requests and accepted connections.</summary>
    public DbSet<Connection> Connections => Set<Connection>();

    // Post interaction entities
    /// <summary>Gets or sets the Posts table containing user posts.</summary>
    public DbSet<Post> Posts => Set<Post>();
    /// <summary>Gets or sets the Comments table containing comments on posts.</summary>
    public DbSet<Comment> Comments => Set<Comment>();
    /// <summary>Gets or sets the Likes table containing post and comment likes.</summary>
    public DbSet<Like> Likes => Set<Like>();

    // Notification entities
    /// <summary>Gets or sets the Notifications table containing user notifications.</summary>
    public DbSet<Notification> Notifications => Set<Notification>();

    // Follow entities
    /// <summary>Gets or sets the Follows table containing follow relationships between users.</summary>
    public DbSet<Follow> Follows => Set<Follow>();

    /// <summary>
    /// Configures the database model, including entity mappings and relationships.
    /// </summary>
    /// <param name="modelBuilder">The ModelBuilder used to configure the model.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      base.OnModelCreating(modelBuilder);

        // Configure User entity and relationships
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            // Email must be unique across all users
            entity.HasIndex(u => u.Email).IsUnique();
            // Core user properties are required
            entity.Property(u => u.Email).IsRequired();
            entity.Property(u => u.FirstName).IsRequired();
            entity.Property(u => u.LastName).IsRequired();
        });

        // Configure Connection entity relationships
        // Requester: User who initiated the connection request
        modelBuilder.Entity<Connection>()
            .HasOne(c => c.Requester)
            .WithMany()
            .HasForeignKey(c => c.RequesterId)
            // Restrict deletion to prevent orphaned connection records
            .OnDelete(DeleteBehavior.Restrict);

        // Receiver: User who received the connection request
        modelBuilder.Entity<Connection>()
     .HasOne(c => c.Receiver)
   .WithMany()
            .HasForeignKey(c => c.ReceiverId)
            // Restrict deletion to prevent orphaned connection records
     .OnDelete(DeleteBehavior.Restrict);

        // Configure Notification entity and relationships
        modelBuilder.Entity<Notification>(entity =>
     {
  entity.HasKey(n => n.Id);
   // Sender: User who sends the notification
   entity.HasOne(n => n.Sender)
                .WithMany()
                .HasForeignKey(n => n.SenderId)
      // Restrict deletion to prevent orphaned notification records
         .OnDelete(DeleteBehavior.Restrict);

            // Receiver: User who receives the notification
            entity.HasOne(n => n.Receiver)
          .WithMany()
    .HasForeignKey(n => n.ReceiverId)
  // Restrict deletion to prevent orphaned notification records
         .OnDelete(DeleteBehavior.Restrict);
  });

        // Configure Follow entity relationships
        modelBuilder.Entity<Follow>(entity =>
        {
     entity.HasKey(f => f.Id);

// Follower: User who follows
            entity.HasOne(f => f.Follower)
     .WithMany()
         .HasForeignKey(f => f.FollowerId)
         .OnDelete(DeleteBehavior.Restrict);

            // Following: User being followed
     entity.HasOne(f => f.Following)
    .WithMany()
    .HasForeignKey(f => f.FollowingId)
       .OnDelete(DeleteBehavior.Restrict);

    // Unique constraint to prevent duplicate follows
         entity.HasIndex(f => new { f.FollowerId, f.FollowingId }).IsUnique();
    
    // Indexes for performance
          entity.HasIndex(f => new { f.FollowingId, f.IsActive });
            entity.HasIndex(f => new { f.FollowerId, f.IsActive });
        });

  // Additional configuration for other entities can be added here
    }
}
