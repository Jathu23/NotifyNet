using NotifyNet.Models.Responses;

namespace NotifyNet.Abstractions;

/// <summary>Manage receiver opt-out preferences in NotifyNet_Subscriptions.</summary>
public interface INotifyNetSubscriptionService
{
    /// <summary>Opt a receiver out of a specific channel/type combination.</summary>
    Task OptOutAsync(string receiverId, string? tenantId, int? notificationType, int? channel, CancellationToken ct = default);

    /// <summary>Remove a previous opt-out — receiver will start receiving again.</summary>
    Task OptInAsync(string receiverId, string? tenantId, int? notificationType, int? channel, CancellationToken ct = default);

    /// <summary>Get all opt-out records for a receiver.</summary>
    Task<IReadOnlyList<SubscriptionDto>> GetAsync(string receiverId, string? tenantId, CancellationToken ct = default);
}
