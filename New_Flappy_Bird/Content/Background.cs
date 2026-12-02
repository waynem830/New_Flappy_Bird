using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework;
using SharpDX.XAudio2;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace New_Flappy_Bird.Content
{
    internal class Background
    {
        private Texture2D _sky;
        private Texture2D _hills;
        private float _skyX;
        private float _hillsX;
        private const float SkyFactor = 0.2f; //20% speed
        private const float HillsFactor = 0.5f; //50% speed

        internal static class Settings
        {
            public const float ScrollSpeed = 100f;
        }


        public void LoadContent(ContentManager content) //loads images into game
        {
            _sky = content.Load<Texture2D>("sky");
            _hills = content.Load<Texture2D>("hills");
        }

        public void Update(float dt)
        {
            _skyX -= Settings.ScrollSpeed * SkyFactor * dt; //gets scroll speed & makes scroll speed consistent across different computers
            _hillsX -= Settings.ScrollSpeed * HillsFactor * dt;
            if (_skyX <= -_sky.Width) //reset image position after it has moved off screen
            {
                _skyX += _sky.Width;
            }
            if (_hillsX <= _hills.Width)
            {
                _hillsX += _hills.Width;
            }
            //jump back if moved a whole width
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_sky, new Vector2(_skyX, 0), Color.White);
            spriteBatch.Draw(_sky, new Vector2(_skyX + _sky.Width, 0), Color.White); //2 copies of image drawn, scrolls seamlessly
            spriteBatch.Draw(_hills, new Vector2(_hillsX, 0), Color.White);
            spriteBatch.Draw(_hills, new Vector2(_hillsX + _hills.Width, 0), Color.White);
        }
    }
}
//draw sky and hills images- width 480 px, height 720 px
//save images as sky.png and hills.png
//put into content folder
//go to content/mgcb - add - existing item - select the files - build
