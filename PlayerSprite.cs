using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
namespace Nova_Strike;

class PlayerSprite : ResizableSprite
{
    float speed;
    public PlayerSprite(Texture2D texture, Vector2 position, Color color, float speed) : base(texture, position, color)
    {
        this.speed = speed;
    }

    public override void Draw(SpriteBatch _spriteBatch)
    {
        _spriteBatch.Draw(texture, Rect, color);
    }

    public override void Update()
    {
        if (Keyboard.GetState().IsKeyDown(Keys.Up))
        {
            position += new Vector2(0, -1) * speed;
        }
        if (Keyboard.GetState().IsKeyDown(Keys.Down))
        {
            position += new Vector2(0, 1) * speed;
        }
        if (Keyboard.GetState().IsKeyDown(Keys.Right))
        {
            position += new Vector2(1, 0) * speed;
        }
        if (Keyboard.GetState().IsKeyDown(Keys.Left))
        {
            position += new Vector2(-1, 0) * speed;
        }
        position.X = MathHelper.Clamp(position.X, 0, 800 - 100); 
        position.Y = MathHelper.Clamp(position.Y, 0, 900 - 150);
    }
}