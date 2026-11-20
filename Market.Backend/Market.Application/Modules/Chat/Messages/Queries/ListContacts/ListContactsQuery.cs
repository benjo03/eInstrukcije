namespace Market.Application.Modules.Chat.Messages.Queries.ListContacts;

/// <summary>
/// The people the logged-in user may message under the reservation rule (a Pending, Approved or Paid reservation between them),
/// ordered by name. Replaces the old "available users" list, which offered every user in the system.
/// </summary>
public sealed class ListContactsQuery : BasePagedQuery<ContactDto>
{
    /// <summary>"Contains" filter on the name.</summary>
    public string? Search { get; init; }
}
