using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using New_Flappy_Bird.Content;
using New_Flappy_Bird;
using System.Runtime.CompilerServices;


public class GameOver : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _restartScreenTex;
    private Texture2D _deadFishTex;
    private ScoreManager _scoreManager;
    private float totalTime;
    public GameOver()
    {    
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        _graphics.PreferredBackBufferWidth = 1200;
        _graphics.PreferredBackBufferHeight = 800;
    }
    public ScoreManager ScoreManager
    {
        get { return _scoreManager; }
        set { _scoreManager = value; }
    }
    protected override void LoadContent()
    {
        
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _restartScreenTex = Content.Load<Texture2D>("restartScreen");
        _deadFishTex = Content.Load<Texture2D>("Textures/deadFish");
        _scoreManager.LoadContent(Content);
    }
    protected override void Update(GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        KeyboardState keyboardState = Keyboard.GetState();

        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || keyboardState.IsKeyDown(Keys.Escape))
            Exit();
        totalTime += deltaTime;
        
        if (keyboardState.IsKeyDown(Keys.Space) && totalTime >= 0.62f)
        {
            using var game = new New_Flappy_Bird.Game1();
            game.Run();
            Exit();
        }

    }
    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.White);
        _spriteBatch.Begin();
        _spriteBatch.Draw(_deadFishTex, new Rectangle(175,175,225,225), Color.White);
        _spriteBatch.Draw(_restartScreenTex, new Rectangle(1, 1, 1200, 800), Color.White);
        _scoreManager.DrawGameOver(_spriteBatch);

        _spriteBatch.End();
        base.Draw(gameTime);
    }
}