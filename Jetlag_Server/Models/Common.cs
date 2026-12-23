namespace Smartin.Jetlag_Server.Models;

public struct ColorModel
{
    public float R { get; set; }

    public float G { get; set; }

    public float B { get; set; }

    public ColorModel()
    {
    }

    public ColorModel(float r, float g, float b)
    {
        R = r;
        G = g;
        B = b;
    }
}