using Microsoft.Xna.Framework.Graphics;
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
        private const float SkyFactor = f;
        private const float HillsFactor = f;

        public void Update(float dt)
        {
            _skyX -= Settings.scrollSpeed * SkyFactor * dt;
            _hillsX -= Settings.ScrollSpeed * HillsFactor * dt;
            //jump back if moved a whole width
        }
        public void Draw(SpriteBatch spriteBatch)
        {

        }
    }
}
