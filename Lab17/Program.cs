using System;

abstract class Body
{
    public abstract double SurfaceArea();
    public abstract double Volume();
}

class Parallelepiped : Body
{
    double a, b, c;

    public Parallelepiped(double a, double b, double c)
    {
        this.a = a;
        this.b = b;
        this.c = c;
    }

    public override double SurfaceArea()
    {
        return 2 * (a * b + b * c + a * c);
    }

    public override double Volume()
    {
        return a * b * c;
    }
}

class Ball : Body
{
    double r;

    public Ball(double r)
    {
        this.r = r;
    }

    public override double SurfaceArea()
    {
        return 4 * Math.PI * r * r;
    }

    public override double Volume()
    {
        return (4.0 / 3.0) * Math.PI * r * r * r;
    }
}

class Program
{
    static void Main()
    {
        Body p = new Parallelepiped(2, 3, 4);
        Body b = new Ball(5);

        Console.WriteLine("Parallelepiped:");
        Console.WriteLine("Surface Area = " + p.SurfaceArea());
        Console.WriteLine("Volume = " + p.Volume());

        Console.WriteLine();

        Console.WriteLine("Ball:");
        Console.WriteLine("Surface Area = " + b.SurfaceArea());
        Console.WriteLine("Volume = " + b.Volume());
    }
}