namespace BuildingBlocks.Domain
{
    public abstract class Entity<TId> : IEquatable<Entity<TId>>
    where TId : notnull
    {
        public TId Id { get; protected set; } = default!;

        private bool IsTransient => EqualityComparer<TId>.Default.Equals(Id, default!);

        public bool Equals(Entity<TId>? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            if (GetType() != other.GetType()) return false;

            // Two objects without an id yet are never "the same entity".
            if (IsTransient || other.IsTransient) return false;

            return EqualityComparer<TId>.Default.Equals(Id, other.Id);
        }

        public override bool Equals(object? obj) => Equals(obj as Entity<TId>);

        public override int GetHashCode() =>
            IsTransient ? base.GetHashCode() : HashCode.Combine(GetType(), Id);

        public static bool operator ==(Entity<TId>? left, Entity<TId>? right) =>
            left is null ? right is null : left.Equals(right);

        public static bool operator !=(Entity<TId>? left, Entity<TId>? right) => !(left == right);
    }

}
