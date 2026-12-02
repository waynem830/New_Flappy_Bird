using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace New_Flappy_Bird
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;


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
                pipeList.Add(new Pipe(pipeTop, pipeBottom, pipeGaps*3+pipeGaps*i-200,random.Next(200, 251),random.Next(-300, 301)));
            }
            

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            foreach (Pipe p in pipeList)
            {
                p.Move(pipeGaps);
                //if (p.Collides())//put bird position inside function
                {
                    //Exit();
                }
                
            }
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
            base.Draw(gameTime);
        }
    }
}
