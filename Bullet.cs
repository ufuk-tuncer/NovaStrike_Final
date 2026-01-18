namespace Nova_Strike;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

class Bullet : ResizableSprite 
{
    int speed;

    public Bullet(Texture2D texture, Vector2 position, Color color, int speed) 
        : base(texture, position, color)
    {
        this.speed = speed;
    }

    public override void Update()
    {
        position += new Vector2(0, -1) * speed;
    }

    public override void Draw(SpriteBatch _spriteBatch)
    {
        Rectangle bulletRect = new Rectangle((int)position.X, (int)position.Y, 30, 30);
        _spriteBatch.Draw(texture, bulletRect, color);
    }
}