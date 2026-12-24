using Gribland.Enums;

namespace Gribland.Models
{
    public record RgbColor
    (
        byte R,
        byte G,
        byte B
    );

    public record Point
    (
        int X, 
        int Y
    );

    public record TraderSettings(
        TraderType Type,
        RgbColor Color,
        Point Point
    );
}