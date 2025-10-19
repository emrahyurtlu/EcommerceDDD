namespace Ecommerce.Domain.Abstractions;

/// <summary>
/// Base type for DDD entities providing identity-based equality semantics.
/// </summary>
/// <typeparam name="TKey">Type of the entity identifier (e.g., Guid, long, int, string).</typeparam>
public abstract class Entity<TKey> : IEquatable<Entity<TKey>>
{
    /// <summary>
    /// Unique identifier for the entity. Should remain stable for the lifetime of the entity.
    /// </summary>
    public virtual TKey Id { get; protected set; } = default!;

    /// <summary>
    /// Parameterless constructor required by some ORMs (e.g., EF Core proxying).
    /// </summary>
    protected Entity() { }

    /// <summary>
    /// Convenience constructor to set the identifier.
    /// </summary>
    protected Entity(TKey id) => Id = id;

    /// <summary>
    /// Determines whether this entity has not been persisted yet (i.e., its Id equals default(TKey)).
    /// Two transient entities are never considered equal.
    /// </summary>
    public bool IsTransient() =>
        EqualityComparer<TKey>.Default.Equals(Id, default!);

    #region Equality

    /// <summary>
    /// Object-based equality. Uses reference equality short-circuit, exact runtime type check,
    /// transient guards, and then identity comparison via EqualityComparer.
    /// </summary>
    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;

        return Equals(obj as Entity<TKey>);
    }

    /// <summary>
    /// Strongly-typed equality. Two entities are equal if:
    /// - They are the same reference, OR
    /// - They are the same concrete runtime type AND both are non-transient AND their Ids are equal.
    /// </summary>
    public bool Equals(Entity<TKey>? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        if (other.GetType() != GetType()) return false;

        // Do not consider two transient entities equal (even if default Ids match).
        if (IsTransient() || other.IsTransient()) return false;

        return EqualityComparer<TKey>.Default.Equals(Id, other.Id);
    }

    /// <summary>
    /// Hash code consistent with equality semantics:
    /// - For persisted entities, use Id's hash code.
    /// - For transient entities, fall back to base.GetHashCode() to avoid collisions.
    /// </summary>
    public override int GetHashCode() =>
        IsTransient()
            ? base.GetHashCode()
            : EqualityComparer<TKey>.Default.GetHashCode(Id);

    /// <summary>
    /// Equality operator. Handles nulls and uses Equals() for comparison.
    /// </summary>
    public static bool operator ==(Entity<TKey>? left, Entity<TKey>? right)
    {
        if (ReferenceEquals(left, right)) return true;
        if (left is null || right is null) return false;
        return left.Equals(right);
    }

    /// <summary>
    /// Inequality operator. Negates the result of ==.
    /// </summary>
    public static bool operator !=(Entity<TKey>? left, Entity<TKey>? right) => !(left == right);

    #endregion

    /// <summary>
    /// Human-readable representation useful for debugging and logging.
    /// </summary>
    public override string ToString() => $"{GetType().Name} [Id={Id}]";

    /// <summary>
    /// Optional helper to explicitly compare identity with another entity (ignores transient guard).
    /// Prefer Equals() for general comparisons.
    /// </summary>
    public bool SameIdentityAs(Entity<TKey>? other) =>
        other is not null &&
        !IsTransient() &&
        !other.IsTransient() &&
        EqualityComparer<TKey>.Default.Equals(Id, other.Id);

    private readonly List<object> _domainEvents = new();
    public IReadOnlyCollection<object> DomainEvents => _domainEvents.AsReadOnly();
    protected void AddDomainEvent(object @event) => _domainEvents.Add(@event);
    public void ClearDomainEvents() => _domainEvents.Clear();
}
