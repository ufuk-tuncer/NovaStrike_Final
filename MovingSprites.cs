using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

class MovingSprites : ResizableSprite
{
    public float speed;
    public MovingSprites(Texture2D texture, Vector2 position, Color color, int speed) : base(texture, position, color)
    {
        this.speed = speed;
    }

    public override void Update()
    {
        position += new Vector2(0, 1) * speed;
    }
}