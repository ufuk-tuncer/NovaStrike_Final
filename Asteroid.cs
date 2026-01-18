using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

class Asteroid : MovingSprites
{
    // int speed yerine float speed yaptık ki Game1'den gelen küsuratlı hızı kabul etsin
    public Asteroid(Texture2D texture, Vector2 position, Color color, float speed) 
        : base(texture, position, color, (int)speed) 
    {
    }
}