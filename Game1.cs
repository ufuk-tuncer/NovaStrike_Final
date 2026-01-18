using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace Nova_Strike;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    Texture2D blue_space_dust;
    Texture2D blue_planet;
    Texture2D red_planet;

    PlayerSprite ship; 
    Texture2D shipTexture;

    Random rnd = new Random();
    List<Asteroid> asteroidList = new List<Asteroid>(); // Asteroidleri tutacak liste
    float spawnTimer = 0;
    float fireTimer = 0; 
    Texture2D[] asteroidTextures = new Texture2D[4];

    Texture2D bulletTexture;
    List<Bullet> bulletList = new List<Bullet>();

    Texture2D[] explosionTextures = new Texture2D[9];
    List<Explosion> explosionList = new List<Explosion>();

    Song backgroundMusic;

    SpriteFont scoreFont;

    Texture2D playButtonTexture;
    int gameState = 0;

    Texture2D gameOverTexture;
    int score = 0;
    bool isGameOver = false;

    float asteroidSpeed = 3f;


    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        _graphics.PreferredBackBufferWidth = 800;
        _graphics.PreferredBackBufferHeight = 900;
        _graphics.ApplyChanges();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        blue_space_dust = Content.Load<Texture2D>("blue_space_dust");
        blue_planet = Content.Load<Texture2D>("blue_planet");
        red_planet = Content.Load<Texture2D>("red_planet");

        asteroidTextures[0] = Content.Load<Texture2D>("asteroid_1");
        asteroidTextures[1] = Content.Load<Texture2D>("asteroid_2");
        asteroidTextures[2] = Content.Load<Texture2D>("asteroid_3");
        asteroidTextures[3] = Content.Load<Texture2D>("asteroid_4");
        shipTexture = Content.Load<Texture2D>("ship");
        ship = new PlayerSprite(shipTexture, new Vector2(350, 750), Color.White, 5f);

        bulletTexture = Content.Load<Texture2D>("bsg_shot");

        for (int i = 0; i < 9; i++)
        {
            explosionTextures[i] = Content.Load<Texture2D>("explode_" + (i + 1));
        }

        backgroundMusic = Content.Load<Song>("Background_Music");
        MediaPlayer.Play(backgroundMusic);
        MediaPlayer.IsRepeating = true;
        MediaPlayer.Volume = 0.5f;

        scoreFont = Content.Load<SpriteFont>("Deltha");

        playButtonTexture = Content.Load<Texture2D>("Play");
        gameOverTexture = Content.Load<Texture2D>("GameOver");
        
    }

    protected override void Update(GameTime gameTime)
    {
        spawnTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        fireTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
        Exit();

        if (gameState == 0)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.B))
            {
                gameState = 1;
            }
            return;
        }

        if (isGameOver)
        {
            if (MediaPlayer.State == MediaState.Playing) MediaPlayer.Stop();

            if (Keyboard.GetState().IsKeyDown(Keys.R))
            {
                isGameOver = false;
                score = 0;
                asteroidList.Clear();
                bulletList.Clear();
                ship.position = new Vector2(350, 750);
                MediaPlayer.Play(backgroundMusic);
                gameState = 0;
            }

            return;
        }

    // 2. ASTEROID ÜRETİMİ (Mevcut if bloğun kalsın)
        if (spawnTimer > 0.7f) 
        {
            int xPos = rnd.Next(0, 700); 
            int textureIndex = rnd.Next(0, 4); 

            asteroidSpeed = 3f + (score / 20);
            asteroidList.Add(new Asteroid(asteroidTextures[textureIndex], new Vector2(xPos, -100), Color.White, asteroidSpeed));
        
            spawnTimer = 0;
        }

        foreach (var bullet in bulletList)
        {
            bullet.Update();
        }

        for (int i = 0; i < explosionList.Count; i++)
        {
            explosionList[i].Update();
            if (explosionList[i].IsFinished) explosionList.RemoveAt(i);
        }

    // 3. HAREKET DÖNGÜSÜ (Bu kalsın, asteroidleri aşağı yürüten kısım burası)
        foreach (var asteroid in asteroidList)
        {
            asteroid.Update();
            if (ship.Rect.Intersects(asteroid.Rect))
            {
                isGameOver = true;
                break;
            }
            
        }
        if (Keyboard.GetState().IsKeyDown(Keys.Space) && fireTimer > 0.2f)
        {
            Vector2 startPos = new Vector2(ship.position.X + 35, ship.position.Y);
            bulletList.Add(new Bullet(bulletTexture, startPos, Color.White, 15));
            fireTimer = 0;
        }

        for (int i = 0; i < bulletList.Count; i++)
        {
            for (int j = 0; j < asteroidList.Count; j++)
            {
                if (bulletList[i].Rect.Intersects(asteroidList[j].Rect))
                {
                    explosionList.Add(new Explosion(explosionTextures, asteroidList[j].position));

                    score += 1;
                    
                    asteroidList.RemoveAt(j);
                    bulletList.RemoveAt(i);
                    i--;
                    break;
                }
            }
        }

        ship.Update();

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin();

        if (gameState == 0)
        {
            _spriteBatch.Draw(blue_space_dust, new Rectangle(0, 0, 800, 900), Color.White);
            _spriteBatch.Draw(playButtonTexture, new Rectangle(100, 300, 600, 200), Color.White);
        }

        else
        {

            _spriteBatch.Draw(blue_space_dust, new Rectangle(0, 0, 800, 900), Color.White);
            _spriteBatch.Draw(blue_planet, new Rectangle(100, 200, 500, 500), Color.White);
            _spriteBatch.Draw(red_planet, new Rectangle(500, 350, 300, 300), Color.White);

             foreach (var asteroid in asteroidList)
            {
                asteroid.Draw(_spriteBatch);
            }

            ship.Draw(_spriteBatch);

            foreach (var bullet in bulletList)
            {
                bullet.Draw(_spriteBatch);
            }

            foreach (var exp in explosionList)
            {
                exp.Draw(_spriteBatch);
            }

            _spriteBatch.DrawString(scoreFont, "NOVA STRIKE", new Vector2(15, 15), Color.Cyan);
            _spriteBatch.DrawString(scoreFont, " 0000 " + score, new Vector2(500, 10), Color.PaleGreen);

            if (isGameOver)
            {
                _spriteBatch.Draw(gameOverTexture, new Rectangle(100, 300, 600, 200), Color.White);
            }
        }

        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
