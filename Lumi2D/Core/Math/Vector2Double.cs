using System.Diagnostics.CodeAnalysis;
using Silk.NET.Maths;

namespace Lumi2D.Core.Math;

/// <summary>
/// Represents a 2D vector where each component is a double
/// </summary>
public struct Vector2Double(double x, double y) : IEquatable<Vector2Double>
{
    public Vector2Double(double value) : this(value, value) { }
    /// <summary>
    /// The X component
    /// </summary>
    public double X = x;
    /// <summary>
    /// The Y component
    /// </summary>
    public double Y = y;
    
    public Vector2D<double> Silk => new Vector2D<double>(X, Y);

    /// <summary>
    /// The squared euclidian length of this vector
    /// </summary>
    public double DistanceSquared => (X * X) + (Y * Y);

    /// <summary>
    /// The euclidian length of this vector
    /// </summary>
    public double Distance => System.Math.Sqrt(DistanceSquared);

    /// <inheritdoc cref="Distance"/>
    public double Magnitude => Distance;

    /// <summary>
    /// Returns a normalized (magnitude of 1) version of this vector. This vector is in the same direction. Returns a zero vector if the vector is too small to be normalized
    /// </summary>
    public Vector2Double Normalized()
    {
        double dist = Distance; // calculate distance once
        if (dist == 0) // can't divide by zero and if the distance is zero then this must be a zero vector
        {
            return Zero;
        }

        // assuming vector 3, 4
        double newX = X / dist; // 3 / 5 = 0.6 
        double newY = Y / dist; // 4 / 5 = 0.8
        // sqrt(0.6^2 + 0.8^2) = 1

        return new Vector2Double(newX, newY);
    }
    /// <summary>
    /// Returns a normalized (magnitude of 1) version of this vector.
    /// </summary>
    /// <param name="other">The other vector</param>
    /// <param name="normalize">Whether to normalize both vectors</param>
    public double DotProduct(Vector2Double other, bool normalize = false)
    {
        Vector2Double a = normalize ? Normalized() : this;
        Vector2Double b = normalize ? other.Normalized() : other;

        return (a.X * b.X) + (a.Y * b.Y);
    }

    /// <summary>
    /// Returns the cross product of this vector and another
    /// </summary>
    /// <param name="other">The other vector</param>
    public double Cross(Vector2Double other)
    {
        return (X * other.Y) - (Y * other.X);
    }
    /// <summary>
    /// Returns the cross product of this vector and another with both components equal to other
    /// </summary>
    /// <param name="other">The x and y value of the other vector</param>
    public double Cross(double other) => Cross(One * other);

    /// <summary>
    /// A vector2 with both values as 0.
    /// </summary>
    public static Vector2Double Zero => new Vector2Double(0, 0);
    /// <summary>
    /// A vector2 with both values as 1.
    /// </summary>
    public static Vector2Double One => new Vector2Double(1, 1);
    /// <summary>
    /// A vector2 with both values where X is 1 and Y is 0. Same as <see cref="Right"/>
    /// </summary>
    public static Vector2Double UnitX => new Vector2Double(1, 0);
    /// <summary>
    /// A vector2 with both values where X is 1 and Y is 0. Same as <see cref="UnitX"/>
    /// </summary>
    public static Vector2Double Right => new Vector2Double(1, 0);
    /// <summary>
    /// A vector2 with both values where X is 0 and Y is 1. Same as <see cref="Up"/>
    /// </summary>
    public static Vector2Double UnitY => new Vector2Double(0, 1);
    /// <summary>
    /// A vector2 with both values where X is 0 and Y is 1. Same as <see cref="UnitY"/>
    /// </summary>
    public static Vector2Double Up => new Vector2Double(0, 1);
    
    /// <summary>
    /// Converts a Vector2 to a Vector2Double
    /// </summary>
    public static implicit operator Vector2Double(Vector2 v) => new Vector2Double(v.X, v.Y);
    /// <summary>
    /// Converts a Vector2Int to a Vector2Double
    /// </summary>
    public static implicit operator Vector2Double(Vector2Int v) => new Vector2Double(v.X, v.Y);
    /// <summary>
    /// Divides two vectors
    /// </summary>
    public static Vector2Double operator / (Vector2Double a, Vector2Double b) => new Vector2Double(a.X / b.X, a.Y / b.Y);
    /// <summary>
    /// Divides a vector
    /// </summary>
    public static Vector2Double operator / (Vector2Double a, double b) => new Vector2Double(a.X / b, a.Y / b);
    /// <summary>
    /// Divides a vector
    /// </summary>
    public static Vector2Double operator / (double a, Vector2Double b) => new Vector2Double(a / b.X, a / b.Y);
    /// <summary>
    /// Multiplies two vectors
    /// </summary>
    public static Vector2Double operator * (Vector2Double a, Vector2Double b) => new Vector2Double(a.X * b.X, a.Y * b.Y);
    /// <summary>
    /// Multiplies a vector
    /// </summary>
    public static Vector2Double operator * (Vector2Double a, double b) => new Vector2Double(a.X * b, a.Y * b);
    /// <summary>
    /// Multiplies a vector
    /// </summary>
    public static Vector2Double operator * (double a, Vector2Double b) => new Vector2Double(a * b.X, a * b.Y);
    /// <summary>
    /// Adds two vectors
    /// </summary>
    public static Vector2Double operator + (Vector2Double a, Vector2Double b) => new Vector2Double(a.X + b.X, a.Y + b.Y);
    /// <summary>
    /// Adds to a vector
    /// </summary>
    public static Vector2Double operator + (Vector2Double a, double b) => new Vector2Double(a.X + b, a.Y + b);
    /// <summary>
    /// Adds to a vector
    /// </summary>
    public static Vector2Double operator + (double a, Vector2Double b) => new Vector2Double(a + b.X, a + b.Y);
    /// <summary>
    /// Subtracts two vectors
    /// </summary>
    public static Vector2Double operator - (Vector2Double a, Vector2Double b) => new Vector2Double(a.X - b.X, a.Y - b.Y);
    /// <summary>
    /// Subtracts from a vector
    /// </summary>
    public static Vector2Double operator - (Vector2Double a, double b) => new Vector2Double(a.X - b, a.Y - b);
    /// <summary>
    /// Subtracts from a vector
    /// </summary>
    public static Vector2Double operator - (double a, Vector2Double b) => new Vector2Double(a - b.X, a - b.Y);

    /// <summary>
    /// Checks equality between two vectors.
    /// </summary>
    public static bool operator == (Vector2Double a, Vector2Double b) => a.Equals(b);

    /// <summary>
    /// Checks unequality between two vectors.
    /// </summary>
    public static bool operator !=(Vector2Double a, Vector2Double b) => !(a == b);

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        if (obj is Vector2Double v) return this.Equals(v);
        return false;
    }

    /// <summary>
    /// Checks if both vectors are the same.
    /// </summary>
    public bool Equals(Vector2Double other)
    {
        return System.Math.Abs(X - other.X) < 0.000000000000001 && System.Math.Abs(Y - other.Y) < 0.000000000000001;
    }

    /// <summary>
    /// Gets the hash code of X and Y combined.
    /// </summary>
    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y);
    }

    /// <summary>
    /// Rotate the vector by angle radians. Does not modify this vector, but returns a new one.
    /// </summary>
    /// <returns>The rotated vector.</returns>
    public Vector2Double Rotate(double angle)
    {
        double x = System.Math.Cos(angle) * X - System.Math.Sin(angle) * Y;
        double y = System.Math.Sin(angle) * X + System.Math.Cos(angle) * Y;
        return new Vector2Double(x, y);
    }

    public override string ToString()
    {
        return $"({X}, {Y})";
    }
}