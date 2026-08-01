using System;

namespace KostasBan.Flow;

/// <summary>
/// Identifies a Flow step in an execution plan.
/// </summary>
public readonly struct FlowStepId : IEquatable<FlowStepId>, IComparable<FlowStepId>
{
    /// <summary>
    /// Creates a new step identifier.
    /// </summary>
    /// <param name="value">A non-empty stable identifier.</param>
    public FlowStepId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Step identifier cannot be empty.", nameof(value));
        }

        Value = value.Trim();
    }

    /// <summary>
    /// Gets the identifier value.
    /// </summary>
    public string Value { get; }

    /// <inheritdoc />
    public int CompareTo(FlowStepId other)
    {
        return string.Compare(Value, other.Value, StringComparison.Ordinal);
    }

    /// <inheritdoc />
    public bool Equals(FlowStepId other)
    {
        return string.Equals(Value, other.Value, StringComparison.Ordinal);
    }

    /// <inheritdoc />
    public override bool Equals(object obj)
    {
        return obj is FlowStepId other && Equals(other);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return StringComparer.Ordinal.GetHashCode(Value);
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return Value;
    }

    /// <summary>
    /// Creates a step identifier from a string.
    /// </summary>
    /// <param name="value">The identifier value.</param>
    public static implicit operator FlowStepId(string value)
    {
        return new FlowStepId(value);
    }
}
