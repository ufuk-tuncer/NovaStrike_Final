namespace Nova_Strike;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

class Explosion : ResizableSprite
{
    int frame = 0; // Şu anki resim numarası
    float timer = 0;
    Texture2D[] frames;
    public bool IsFinished = false; // Animasyon bitti mi?

    public Explosion(Texture2D[] frames, Vector2 position) 
        : base(frames[0], position, Color.White)
    {
        this.frames = frames;
    }

    public override void Update()
    {
        timer += 0.4f; // Animasyon hızı
        if (timer > 1f)
        {
            frame++;
            timer = 0;
            if (frame >= frames.Length) 
                IsFinished = true; // 9 resim bittiyse silinme vaktidir
            else
                texture = frames[frame]; // Sonraki resme geç
        }
    }

    public override void Draw(SpriteBatch _spriteBatch)
    {
        Rectangle explosionRect = new Rectangle((int)position.X, (int)position.Y, 100, 100);
        _spriteBatch.Draw(texture, explosionRect, color);
    }
}