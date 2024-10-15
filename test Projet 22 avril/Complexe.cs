using System;

public class Complex
{
    public double Real { get; set; }
    public double Imaginary { get; set; }

    public Complex(double real, double imaginary)
    {
        Real = real;
        Imaginary = imaginary;
    }

    /// <summary>
    /// Calcule le module du complexe.
    /// </summary>
    public double Magnitude
    {
        get { return Math.Sqrt(Real * Real + Imaginary * Imaginary); }
    }
}
