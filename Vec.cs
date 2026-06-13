namespace TheAdventure;

public readonly record struct Vec(double X, double Y)
{
    public static Vec Zero => new(0, 0);

    public static Vec operator +(Vec a, Vec b) => new(a.X + b.X, a.Y + b.Y);

    public static Vec operator -(Vec a, Vec b) => new(a.X - b.X, a.Y - b.Y);

    public static Vec operator *(Vec a, double k) => new(a.X * k, a.Y * k);

    public double Length()
    {
        return Math.Sqrt(X * X + Y * Y);
    }

    public Vec Normalized()
    {
        var len = Length();
        if (len <= 0.0001)
        {
            return Zero;
        }

        return new Vec(X / len, Y / len);
    }

    public double Distance(Vec other)
    {
        return (this - other).Length();
    }

    public double Dot(Vec other)
    {
        return X * other.X + Y * other.Y;
    }
}
