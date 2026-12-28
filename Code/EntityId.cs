using UnityEngine;

public struct EntityId
{
    public readonly int value;

    public EntityId(int value)
    {
        this.value = value;
    }

    public static implicit operator int(EntityId id) => id.value;
    public static implicit operator EntityId(int value) => new EntityId(value);

    public override bool Equals(object obj) => obj is EntityId other && value == other.value;
    public override int GetHashCode() => value;
    public bool Equals(EntityId other) => value == other.value;

    public static bool operator ==(EntityId left, EntityId right) => left.value == right.value;
    public static bool operator !=(EntityId left, EntityId right) => left.value != right.value;

    public override string ToString() => value.ToString();
}

public static class EntityIdExtensions
{
    public static EntityId GetEntityId(this UnityEngine.Object obj)
    {
        if (obj == null) return new EntityId(0);
        return new EntityId(obj.GetInstanceID());
    }
}
