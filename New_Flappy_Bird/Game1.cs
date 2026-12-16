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
        // TEXTURES
        private Texture2D _fishTex;
        private Texture2D _startTex;
        //
        private Bird _birdObj;
        private KeyboardState _previousKeyboardState;
        private float _flapBreak;
        private SoundManager _soundManager;
        private ScoreManager _scoreManager = new ScoreManager();
        private bool _hasCrashed;


        private Texture2D pipeTop, pipeBottom;
        private List<Pipe> pipeList = new List<Pipe>();
        private int pipeGaps = 700;


        private Background background = new Background();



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

            _scoreManager.LoadHighScore();
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            pipeTop = Content.Load<Texture2D>("Textures/pipetop");
            pipeBottom = Content.Load<Texture2D>("Textures/pipebottom");
            for (int i = 0; i < 3; i++)
            {
                pipeList.Add(new Pipe(pipeTop, pipeBottom, pipeGaps*3+pipeGaps*i-200));
            }
            _fishTex = Content.Load<Texture2D>("Textures/fish");
            _startTex = Content.Load<Texture2D>("startScreenTex");
            _birdObj = new Bird(_fishTex, new Vector2(100, 100));
            _soundManager = new SoundManager();
            _soundManager.LoadContent(Content);
            background.LoadContent(Content);
          
            _scoreManager.LoadContent(Content);

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            KeyboardState keyboardState = Keyboard.GetState();

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || keyboardState.IsKeyDown(Keys.Escape))

                Exit();

            if (_state == GameState.Ready)
            {
                if (keyboardState.IsKeyDown(Keys.Space) && _previousKeyboardState.IsKeyUp(Keys.Space))
                {
                    _state = GameState.Playing;               
                }
            }




            else if (_state == GameState.Playing)
            {
                if (_flapBreak <= 0.7f)
                {
                    _flapBreak += 0.1f;
                }

                if (keyboardState.IsKeyDown(Keys.Space) && _previousKeyboardState.IsKeyUp(Keys.Space))
                {
                    _birdObj.Flap();
                    _soundManager.PlayFlap();
                    _flapBreak = 0;
                }

                _previousKeyboardState = keyboardState;
                _birdObj.GravityFunc(_flapBreak);
                background.Update(0f);

                foreach (Pipe p in pipeList)
                {
                    p.Move(pipeGaps);
                    if (p.Collides(_birdObj.PositionA()))
                    {
                        _hasCrashed = true;
                        _soundManager.PlayCrash();
                        _state = GameState.GameOver;

                    }
                    if (p.Cleared(_birdObj.PositionA()))
                    {
                        _scoreManager.Add();
                    }
                }
            }




            else if (_state == GameState.GameOver)
            {
                // Handle game over state here
                _scoreManager.SaveHighScore();
                
                
                if (keyboardState.IsKeyDown(Keys.Enter) && _previousKeyboardState.IsKeyUp(Keys.Enter))
                {
                    using var gameuh = new Game();
                    gameuh.Run();
                    Exit();
                    _scoreManager.Reset();
                }
            }

            KeyboardState keys = Keyboard.GetState();


            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            background.Draw(_spriteBatch);
            
            if (_state == GameState.Ready)
            {
                _birdObj.Draw(_spriteBatch);
            }

            else if (_state == GameState.Playing)
            {
                

                foreach (Pipe p in pipeList)
                {
                    p.Draw(_spriteBatch);
                }
                _birdObj.Draw(_spriteBatch);
                _scoreManager.Draw(_spriteBatch);
            }
            else if (_state == GameState.GameOver)
            {

                _scoreManager.DrawGameOver(_spriteBatch);
                

                
            }


            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
