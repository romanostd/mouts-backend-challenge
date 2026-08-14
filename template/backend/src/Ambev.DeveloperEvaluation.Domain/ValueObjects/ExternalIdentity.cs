namespace Ambev.DeveloperEvaluation.Domain.ValueObjects;

public class ExternalIdentity : IEquatable<ExternalIdentity>
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    private ExternalIdentity()
    {
    }

    public ExternalIdentity(Guid id, string name)
    {
        if (id == Guid.Empty)
            throw new Exceptions.DomainException("External identity id is required");

        if (string.IsNullOrWhiteSpace(name))
            throw new Exceptions.DomainException("External identity name is required");

        Id = id;
        Name = name.Trim();
    }

    public bool Equals(ExternalIdentity? other)
    {
        if (other is null)
            return false;

        return Id == other.Id && Name == other.Name;
    }

    public override bool Equals(object? obj) => Equals(obj as ExternalIdentity);

    public override int GetHashCode() => HashCode.Combine(Id, Name);
}
