using Smartin.Jetlag_Server.Models;

namespace Smartin.Jetlag_Server.Services.DataAccess.MongoDB;

public struct MongoColorModel
{
    public float r { get; set; }

    public float g { get; set; }

    public float b { get; set; }

    public MongoColorModel(ColorModel color)
    {
        r = color.R;
        g = color.G;
        b = color.B;
    }

    public ColorModel ToModel()
    {
        return new(r, g, b);
    }
}