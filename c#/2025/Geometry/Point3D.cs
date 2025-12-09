using System.Numerics;

public class Point3D<TCoord> : IEquatable<Point3D<TCoord>>
    where TCoord : INumber<TCoord>
{
    public TCoord X { get; }
    public TCoord Y { get; }
    public TCoord Z { get; }

    public Point3D(TCoord x, TCoord y, TCoord z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public double Distance(Point3D<TCoord> other) => Math.Sqrt(Math.Pow(double.CreateChecked(X - other.X), 2) + Math.Pow(double.CreateChecked(Y - other.Y), 2) + Math.Pow(double.CreateChecked(Z - other.Z), 2));

    public bool Equals(Point3D<TCoord>? other)
    {
        if (other == null) return false;
        return X == other.X && Y == other.Y && Z == other.Z;
    }

    public override bool Equals(object? obj) => Equals(obj as Point3D<TCoord>);

    public override int GetHashCode() => HashCode.Combine(X, Y, Z);

    public override string ToString() => $"({X}, {Y}, {Z})";
}
