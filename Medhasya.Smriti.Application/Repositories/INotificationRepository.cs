using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Repositories;

public interface INotificationRepository : IRepository<Notification>
{
    Task<IReadOnlyList<Notification>> GetUserNotificationsAsync(
        Guid userId,
    bool unreadOnly = false,
        int page = 1,
        int pageSize = 20);

    Task<int> GetUnreadCountAsync(Guid userId);

    Task MarkAllAsReadAsync(Guid userId);

    Task DeleteAllUserNotificationsAsync(Guid userId);
}
