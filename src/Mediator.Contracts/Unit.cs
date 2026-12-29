using System;
using System.Threading.Tasks;

namespace Light.Mediator
{
    /// <summary>Represents the absence of a value, for requests that return nothing.</summary>
    public readonly struct Unit : IEquatable<Unit>
    {
        /// <summary>The only <see cref="Unit"/> value.</summary>
        public static readonly Unit Value = default;
        /// <summary>A completed task that returns <see cref="Value"/>.</summary>
        public static readonly Task<Unit> Task = System.Threading.Tasks.Task.FromResult(Value);

        /// <inheritdoc/>
        public bool Equals(Unit other) => true;
        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is Unit;
        /// <inheritdoc/>
        public override int GetHashCode() => 0;
        /// <inheritdoc/>
        public override string ToString() => "()";

        /// <summary>Always <see langword="true"/>: all <see cref="Unit"/> values are equal.</summary>
        public static bool operator ==(Unit left, Unit right) => left.Equals(right);
        /// <summary>Always <see langword="false"/>: all <see cref="Unit"/> values are equal.</summary>
        public static bool operator !=(Unit left, Unit right) => !left.Equals(right);
    }
}
