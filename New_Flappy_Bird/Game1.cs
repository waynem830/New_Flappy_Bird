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
        private Texture2D _apple;
        private Texture2D _startTex;
        //
        private Bird _birdObj;
        private KeyboardState _previousKeyboardState;
        private float _flapBreak;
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
            pipeTop = Content.Load<Texture2D>("Textures/pipetop");
            pipeBottom = Content.Load<Texture2D>("Textures/pipebottom");
            for (int i = 0; i < 3; i++)
            {
                pipeList.Add(new Pipe(pipeTop, pipeBottom, pipeGaps*3+pipeGaps*i-200,random.Next(200, 251),random.Next(-300, 301), random.Next(0,7)));
            }
            
            _apple = Content.Load<Texture2D>("appleTex");
            _startTex = Content.Load<Texture2D>("startScreenTex");
            _birdObj = new Bird(_apple, new Vector2(100, 100));
            _soundManager = new SoundManager();
            _soundManager.LoadContent(Content);


            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            KeyboardState keyboardState = Keyboard.GetState();

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || keyboardState.IsKeyDown(Keys.Escape))
                Exit();
            if(_flapBreak <= 0.7f)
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
            // TODO: Add your update logic here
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
              
                 
            }
            else if (_state == GameState.GameOver)
            {
                // Handle game over state here
                Exit();
            }

            KeyboardState keys = Keyboard.GetState();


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

            base.Draw(gameTime);
        }
    }
}
