using Ecommerce.Domain.Abstractions;

namespace ECommerce.Domain.Abstractions;

/// <summary>
/// Marker base type for aggregate roots. All modifications must flow through this root.
/// </summary>
public abstract class AggregateRoot<TId> : Entity<TId> { }


