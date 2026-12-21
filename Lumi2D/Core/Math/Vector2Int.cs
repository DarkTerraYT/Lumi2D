using System.Diagnostics.CodeAnalysis;
using Silk.NET.Maths;

namespace Lumi2D.Core.Math;

/// <summary>
/// Represents a 2D vector where each component is an integer.
/// </summary>
public struct Vector2Int(int x, int y) : IEquatable<Vector2Int>
{
    public Vector2Int(int value) : this(value, value) { }
    /// <summary>
    /// The X component
    /// </summary>
    public int X = x;
    /// <summary>
    /// The Y component
    /// </summary>
    public int Y = y;
    
    public Vector2D<int> Silk => new Vector2D<int>(X, Y);

    /// <summary>
    /// The squared euclidian length of this vector
    /// </summary>
    public int DistanceSquared => (X * X) + (Y * Y);

    /// <summary>
    /// The euclidian length of this vector
    /// </summary>
    public float Distance => MathF.Sqrt(DistanceSquared);

    /// <inheritdoc cref="Distance"/>
    public float Magnitude => Distance;

    /// <summary>
    /// Returns a normalized (magnitude of 1) version of this vector. This vector is in the same direction. Returns a zero vector if the vector is too small to be normalized
    /// </summary>
    public Vector2 Normalized()
    {
        float dist = Distance; // calculate distance once
        if (dist == 0) // can't divide by zero and if the distance is zero then this must be a zero vector
        {
            return Zero;
        }

        // assuming vector 3, 4
        float newX = X / dist; // 3 / 5 = 0.6 
        float newY = Y / dist; // 4 / 5 = 0.8
        // sqrt(0.6^2 + 0.8^2) = 1

        return new Vector2(newX, newY);
    }
    /// <summary>
    /// Returns a normalized (magnitude of 1) version of this vector.
    /// </summary>
    /// <param name="other">The other vector</param>
    /// <param name="normalize">Whether to normalize both vectors</param>
    public float DotProduct(Vector2Int other, bool normalize = false)
    {
        Vector2 a = normalize ? Normalized() : this;
        Vector2 b = normalize ? other.Normalized() : other;

        return (a.X * b.X) + (a.Y * b.Y);
    }

    /// <summary>
    /// Returns the cross product of this vector and another
    /// </summary>
    /// <param name="other">The other vector</param>
    public float Cross(Vector2Int other)
    {
        return (X * other.Y) - (Y * other.X);
    }
    /// <summary>
    /// Returns the cross product of this vector and another with both components equal to other
    /// </summary>
    /// <param name="other">The x and y value of the other vector</param>
    public float Cross(int other) => Cross(One * other);

    /// <summary>
    /// A vector2 with both values as 0.
    /// </summary>
    public static Vector2Int Zero => new Vector2Int(0, 0);
    /// <summary>
    /// A vector2 with both values as 1.
    /// </summary>
    public static Vector2Int One => new Vector2Int(1, 1);
    /// <summary>
    /// A vector2 with both values where X is 1 and Y is 0. Same as <see cref="Right"/>
    /// </summary>
    public static Vector2Int UnitX => new Vector2Int(1, 0);
    /// <summary>
    /// A vector2 with both values where X is 1 and Y is 0. Same as <see cref="UnitX"/>
    /// </summary>
    public static Vector2Int Right => new Vector2Int(1, 0);
    /// <summary>
    /// A vector2 with both values where X is 0 and Y is 1. Same as <see cref="Up"/>
    /// </summary>
    public static Vector2Int UnitY => new Vector2Int(0, 1);
    /// <summary>
    /// A vector2 with both values where X is 0 and Y is 1. Same as <see cref="UnitY"/>
    /// </summary>
    public static Vector2Int Up => new Vector2Int(0, 1);
    
    /// <summary>
    /// Converts a Vector2Double to a Vector2Int
    /// </summary>
    public static implicit operator Vector2Int(Vector2Double v) => new Vector2Int((int)v.X, (int)v.Y);
    /// <summary>
    /// Converts a Vector2 to a Vector2Int
    /// </summary>
    public static implicit operator Vector2Int(Vector2 v) => new Vector2Int((int)v.X, (int)v.Y);
    
    /// <summary>
    /// Divides two vectors
    /// </summary>
    public static Vector2Int operator / (Vector2Int a, Vector2Int b) => new Vector2Int(a.X / b.X, a.Y / b.Y);
    /// <summary>
    /// Divides a vector
    /// </summary>
    public static Vector2Int operator / (Vector2Int a, int b) => new Vector2Int(a.X / b, a.Y / b);
    /// <summary>
    /// Divides a vector
    /// </summary>
    public static Vector2Int operator / (int a, Vector2Int b) => new Vector2Int(a / b.X, a / b.Y);
    /// <summary>
    /// Multiplies two vectors
    /// </summary>
    public static Vector2Int operator * (Vector2Int a, Vector2Int b) => new Vector2Int(a.X * b.X, a.Y * b.Y);
    /// <summary>
    /// Multiplies a vector
    /// </summary>
    public static Vector2Int operator * (Vector2Int a, int b) => new Vector2Int(a.X * b, a.Y * b);
    /// <summary>
    /// Multiplies a vector
    /// </summary>
    public static Vector2Int operator * (int a, Vector2Int b) => new Vector2Int(a * b.X, a * b.Y);
    /// <summary>
    /// Adds two vectors
    /// </summary>
    public static Vector2Int operator + (Vector2Int a, Vector2Int b) => new Vector2Int(a.X + b.X, a.Y + b.Y);
    /// <summary>
    /// Adds to a vector
    /// </summary>
    public static Vector2Int operator + (Vector2Int a, int b) => new Vector2Int(a.X + b, a.Y + b);
    /// <summary>
    /// Adds to a vector
    /// </summary>
    public static Vector2Int operator + (int a, Vector2Int b) => new Vector2Int(a + b.X, a + b.Y);
    /// <summary>
    /// Subtracts two vectors
    /// </summary>
    public static Vector2Int operator - (Vector2Int a, Vector2Int b) => new Vector2Int(a.X - b.X, a.Y - b.Y);
    /// <summary>
    /// Subtracts from a vector
    /// </summary>
    public static Vector2Int operator - (Vector2Int a, int b) => new Vector2Int(a.X - b, a.Y - b);
    /// <summary>
    /// Subtracts from a vector
    /// </summary>
    public static Vector2Int operator - (int a, Vector2Int b) => new Vector2Int(a - b.X, a - b.Y);

    /// <summary>
    /// Checks equality between two vectors.
    /// </summary>
    public static bool operator == (Vector2Int a, Vector2Int b) => a.Equals(b);

    /// <summary>
    /// Checks unequality between two vectors.
    /// </summary>
    public static bool operator !=(Vector2Int a, Vector2Int b) => !(a == b);

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        if (obj is Vector2Int v) return this.Equals(v);
        return false;
    }

    /// <summary>
    /// Checks if both vectors are the same.
    /// </summary>
    public bool Equals(Vector2Int other)
    {
        return X == other.X && Y == other.Y;
    }

    /// <summary>
    /// Gets the hash code of X and Y combined.
    /// </summary>
    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y);
    }

    public override string ToString()
    {
        return $"({X}, {Y})";
    }
}