using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using New_Flappy_Bird.Content;


public class GameOver : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _restartScreenTex;
    private Texture2D _deadFishTex;
    public GameOver()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        _graphics.PreferredBackBufferWidth = 1200;
        _graphics.PreferredBackBufferHeight = 800;
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _restartScreenTex = Content.Load<Texture2D>("restartScreen");
        _deadFishTex = Content.Load<Texture2D>("Textures/deadFish");
    }
    protected override void Update(GameTime gameTime)
    {
        KeyboardState keyboardState = Keyboard.GetState();

        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || keyboardState.IsKeyDown(Keys.Escape))
            Exit();

        if (keyboardState.IsKeyDown(Keys.Space))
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
        _spriteBatch.Draw(_deadFishTex, new Rectangle(175,250,225,225), Color.White);
        _spriteBatch.Draw(_restartScreenTex, new Rectangle(1, 1, 1200, 800), Color.White);
        _spriteBatch.End();
        base.Draw(gameTime);
    }
}