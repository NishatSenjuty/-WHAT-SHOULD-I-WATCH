namespace WhatShouldIWatch.Domain.Common;

/// <summary>Base type for entities with an integer identity key.</summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
}

/// <summary>Entity with UTC audit timestamps. Values are set by the persistence layer, never by callers.</summary>
public abstract class AuditableEntity : BaseEntity, IAuditable
{
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public interface IAuditable
{
    DateTime CreatedAt { get; set; }
    DateTime? UpdatedAt { get; set; }
}

/// <summary>Marks a row that belongs to exactly one user. Queries for these must always filter by UserId.</summary>
public interface IUserOwned
{
    string UserId { get; set; }
}
