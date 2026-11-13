using System;
using UnityEngine;

[Serializable]
public struct GridPos : IEquatable<GridPos>
{
    public int row;
    public int column;
    
    public GridPos(int row, int column)
    {
        this.row = row;
        this.column = column;
    }

    public static GridPos Zero()
    {
        return new GridPos(0, 0);
    }

    public override string ToString()
    {
        return $"({row}, {column})";
    }

    public static bool operator ==(GridPos a, GridPos b)
    {
        return a.row ==  b.row && a.column == b.column;
    }

    public static bool operator !=(GridPos a, GridPos b)
    {
        return a.row != b.row || a.column != b.column;
    }

    public static GridPos operator -(GridPos a, GridPos b)
    {
        return new GridPos(a.row - b.row, a.column - b.column);
    }

    public static GridPos operator +(GridPos a, GridPos b)
    {
        return new GridPos(a.row + b.row, a.column + b.column);
    }

    public static GridPos operator *(GridPos a, int b)
    {
        return new GridPos(a.row * b, a.column * b);
    }

    public bool IsValid()
    {
        return row is >= 0 and < 8 && column is >= 0 and < 8;
    }

    public bool Equals(GridPos other)
    {
        return row == other.row && column == other.column;
    }

    public override bool Equals(object obj)
    {
        return obj is GridPos other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(row, column);
    }
}