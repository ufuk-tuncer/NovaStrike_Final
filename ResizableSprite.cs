using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

class ResizableSprite : Sprite
{
    public Rectangle Rect
    {
        get
        {
           return new Rectangle(
            (int)position.X,
            (int)position.Y,
            100,
            100
           );
        }
    }
    public ResizableSprite(Texture2D texture, Vector2 position, Color color) : base(texture, position, color)
    {
    }

    public override void Draw(SpriteBatch _spriteBatch)
    {
        _spriteBatch.Draw(texture, Rect, color);
    }


}