using Car.Application.Abstractions;
using Car.Application.Messaging;
using Car.Domain.Access;
using Car.Domain.Activity;
using Car.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Car.Application.Dashboard;

/// <summary>
/// Read-only landing page data: counts by stage, my own CARs, and the latest activity.
/// It belongs to no slice, so it may read from all of them but never writes.
/// </summary>
public sealed record GetDashboardQuery;

public sealed record StatusCount(string Status, int Count);

public sealed record QueueItem(Guid Id, string Number, string Title, string Status, string Severity, DateOnly? DueDate, bool IsOverdue);

public sealed record RecentActivity(DateTimeOffset At, string UserName, string CarNumber, string Action, string? OldValue, string? NewValue);

public sealed record DashboardSummary(
    int OpenCars,
    int MyQueue,
    int Overdue,
    int AwaitingVerification,
    int UnreadNotifications,
    IReadOnlyList<StatusCount> ByStatus,
    IReadOnlyList<QueueItem> MyCars,
    IReadOnlyList<RecentActivity> Recent);

public sealed class GetDashboardHandler(IAppDbContext db, ICurrentUser user, TimeProvider clock)
    : ICommandHandler<GetDashboardQuery, DashboardSummary>
{
    private const int ListSize = 5;
    private const int RecentSize = 8;

    public async Task<Result<DashboardSummary>> HandleAsync(GetDashboardQuery query, CancellationToken cancellationToken)
    {
        var me = user.Id;
        if (me is null)
        {
            return Result.Failure<DashboardSummary>(Error.Unauthorized("dashboard.not_signed_in", "Sign in to see the dashboard."));
        }

        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var cars = db.Set<CarRequest>().AsNoTracking();

        var grouped = await cars
            .GroupBy(c => c.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var byStatus = Enum.GetValues<CarStatus>()
            .Select(s => new StatusCount(s.ToString(), grouped.FirstOrDefault(g => g.Status == s)?.Count ?? 0))
            .ToList();

        var open = grouped.Where(g => g.Status is not (CarStatus.Closed or CarStatus.Cancelled)).Sum(g => g.Count);
        var awaiting = grouped.FirstOrDefault(g => g.Status == CarStatus.Verification)?.Count ?? 0;

        var overdue = await cars.CountAsync(
            c => c.DueDate != null && c.DueDate < today && c.Status != CarStatus.Closed && c.Status != CarStatus.Cancelled,
            cancellationToken);

        var mine = cars.Where(c => c.OwnerId == me && c.Status != CarStatus.Closed && c.Status != CarStatus.Cancelled);
        var myCount = await mine.CountAsync(cancellationToken);
        var myRows = await mine
            .OrderBy(c => c.DueDate == null)
            .ThenBy(c => c.DueDate)
            .ThenBy(c => c.Number)
            .Take(ListSize)
            .ToListAsync(cancellationToken);
        var myCars = myRows
            .Select(c => new QueueItem(c.Id, c.Number, c.Title, c.Status.ToString(), c.Severity, c.DueDate, c.DueDate is { } due && due < today))
            .ToList();

        var unread = await db.Set<Notification>().CountAsync(n => n.UserId == me && !n.IsRead, cancellationToken);

        var history = await db.Set<CarHistoryEntry>().AsNoTracking()
            .OrderByDescending(h => h.At)
            .Take(RecentSize)
            .ToListAsync(cancellationToken);
        var carIds = history.Select(h => h.CarId).Distinct().ToList();
        var userIds = history.Select(h => h.UserId).Distinct().ToList();
        var numbers = await cars.Where(c => carIds.Contains(c.Id)).ToDictionaryAsync(c => c.Id, c => c.Number, cancellationToken);
        var names = await db.Set<AppUser>().AsNoTracking().Where(u => userIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.DisplayName, cancellationToken);
        var recent = history
            .Select(h => new RecentActivity(
                h.At,
                names.GetValueOrDefault(h.UserId, h.UserId),
                numbers.GetValueOrDefault(h.CarId, "CAR"),
                h.Action,
                h.OldValue,
                h.NewValue))
            .ToList();

        return Result.Success(new DashboardSummary(open, myCount, overdue, awaiting, unread, byStatus, myCars, recent));
    }
}
