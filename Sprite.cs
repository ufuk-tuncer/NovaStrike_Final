using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

class Sprite
{
    public Texture2D texture;
    public Vector2 position;
    public Color color;

    public Sprite(Texture2D texture, Vector2 position, Color color)
    {
        this.texture = texture;
        this.position = position;
        this.color = color;
    }

    public virtual void Draw(SpriteBatch _spriteBatch)
    {
        _spriteBatch.Draw(texture, position, color);
    }

    public virtual void Update()
    {
        
    }

}