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

        private const float SkyFactor = 0.2f;
        private const float HillsFactor = 0.5f;

        private const float MoveSpeed = 7f;

        public void LoadContent(ContentManager content)
        {
            _sky = content.Load<Texture2D>("sky");
            _hills = content.Load<Texture2D>("hills");
        }

        public void Update(float dt)
        {
            _skyX -= MoveSpeed * SkyFactor;
            _hillsX -= MoveSpeed * HillsFactor;

            if (_skyX <= -_sky.Width)
            {
                _skyX += _sky.Width;
            }

            if (_hillsX <= -_hills.Width)
            {
                _hillsX += _hills.Width;
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_sky, new Vector2(_skyX, 0), Color.White);
            spriteBatch.Draw(_sky, new Vector2(_skyX + _sky.Width, 0), Color.White);

            spriteBatch.Draw(_hills, new Vector2(_hillsX, 0), Color.White);
            spriteBatch.Draw(_hills, new Vector2(_hillsX + _hills.Width, 0), Color.White);
        }
    }
}



