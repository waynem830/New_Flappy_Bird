using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using New_Flappy_Bird.Content;

namespace New_Flappy_Bird
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private enum GameState
        {
            Ready,
            Playing,
            GameOver
        }
        private GameState _state = GameState.Ready;
        private KeyboardState _previousKeys;
        private SpriteFont _gameFont;
        private SpriteFont _GameFont;
        // TEXTURES
        private Texture2D _fishTex;
        private Texture2D _startTex;
        //
        private Bird _birdObj;
        private KeyboardState _previousKeyboardState;
        private float _flapBreak;

        private KeyboardState KeyboardState => Keyboard.GetState();
        private SoundManager _soundManager;
        private bool _hasCrashed;

        private Texture2D pipeTop, pipeBottom;
        private List<Pipe> pipeList = new List<Pipe>();
        private int pipeGaps = 700;



        public Random random = new Random();
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            _graphics.PreferredBackBufferWidth = 1200;
            _graphics.PreferredBackBufferHeight = 800;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            _graphics.PreferredBackBufferWidth = 1200;
            _graphics.PreferredBackBufferHeight = 800;
            _graphics.ApplyChanges();

            //pipeList.Add(new Pipe(pipeTop, pipeBottom, 50, 100, 100));

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _gameFont = Content.Load<SpriteFont>("GameFont");
            pipeTop = Content.Load<Texture2D>("Textures/pipetop");
            pipeBottom = Content.Load<Texture2D>("Textures/pipebottom");
            for (int i = 0; i < 3; i++)
            {
                pipeList.Add(new Pipe(pipeTop, pipeBottom, pipeGaps*3+pipeGaps*i-200,random.Next(200, 251),random.Next(-300, 301), random.Next(0,7)));
            }
            _fishTex = Content.Load<Texture2D>("Textures/fish");
            _startTex = Content.Load<Texture2D>("startScreenTex");
            _birdObj = new Bird(_fishTex, new Vector2(100, 100));
            _soundManager = new SoundManager();
            _soundManager.LoadContent(Content);


            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            KeyboardState keyboardState = Keyboard.GetState();

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || keyboardState.IsKeyDown(Keys.Escape))
                Exit();
            if (_flapBreak <= 0.7f)
            {
                _flapBreak += 0.1f;
            }

            if (KeyboardState.IsKeyDown(Keys.Space) && _previousKeyboardState.IsKeyUp(Keys.Space))
            {
                _birdObj.Flap();
                _soundManager.PlayFlap();
                _flapBreak = 0;
            }

            _birdObj.GravityFunc(_flapBreak);

            foreach (Pipe p in pipeList)
            {
                p.Move(pipeGaps);
                if (p.Collides(_birdObj.PositionA()))//put bird position inside function
                {
                    if (!_hasCrashed)
                    {

                        _hasCrashed = true;
                        _soundManager.PlayCrash();
                        _state = GameState.GameOver;

                    }

                }

                if (_state == GameState.Ready)
                {
                    if (keyboardState.IsKeyDown(Keys.Space) && _previousKeyboardState.IsKeyUp(Keys.Space))
                    {
                        _state = GameState.Playing;
                    }
                }
                else if (_state == GameState.Playing)
                {
                    // Update game logic here
                    if (keyboardState.IsKeyDown(Keys.Space) && _previousKeyboardState.IsKeyUp(Keys.Space))
                    {
                        _birdObj.Flap();
                        _soundManager.PlayFlap();
                        _flapBreak = 0;
                    }

                }


                else if (_state == GameState.GameOver)
                {
                    // Handle game over state here
                    if (keyboardState.IsKeyDown(Keys.Space) && _previousKeyboardState.IsKeyUp(Keys.Space))
                    {
                        // Reset game state and variables here
                        _state = GameState.Ready;
                        _hasCrashed = false;
                        _birdObj = new Bird(_fishTex, new Vector2(100, 100));
                        pipeList.Clear();
                        for (int i = 0; i < 3; i++)
                        {
                            pipeList.Add(new Pipe(pipeTop, pipeBottom, pipeGaps * 3 + pipeGaps * i - 200, random.Next(200, 251), random.Next(-300, 301), random.Next(0, 7)));
                        }
                    }

                }
            }

            _previousKeyboardState = keyboardState;


                base.Update(gameTime);
            
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();
            foreach (Pipe p in pipeList)
            {
                p.Draw(_spriteBatch);
            }

                _spriteBatch.End();
                _spriteBatch.Begin();
                _birdObj.Draw(_spriteBatch);
                _spriteBatch.End();
            

            if (_state == GameState.Ready)
            {
                GraphicsDevice.Clear(Color.CornflowerBlue);

                Vector2 startPosition = new Vector2((GraphicsDevice.Viewport.Width - _startTex.Width) / 2, (GraphicsDevice.Viewport.Height - _startTex.Height) / 2);
                _spriteBatch.Begin();
                _spriteBatch.Draw(_startTex, startPosition, Color.White);
                _spriteBatch.End();
            }
            else if (_state == GameState.Playing)
            {
                // Draw game elements here
                

                Vector2 position = new Vector2(10, 10);
                _spriteBatch.Begin();
                _spriteBatch.DrawString(_gameFont, "Score: 0", position, Color.White);
                _spriteBatch.End();


            }
            else if (_state == GameState.GameOver)
            {
                // Draw game over screen here
                GraphicsDevice.Clear(Color.DarkSlateGray);

                string message = "Game Over!";
                Vector2 size = _gameFont.MeasureString(message);

                Vector2 position = new Vector2((GraphicsDevice.Viewport.Width - size.X) / 2, (GraphicsDevice.Viewport.Height - size.Y) / 2);
                _spriteBatch.Begin();
                _spriteBatch.DrawString(_gameFont, message, position, Color.White);
                _spriteBatch.End();
            }

            base.Draw(gameTime);
        }
    }
}
