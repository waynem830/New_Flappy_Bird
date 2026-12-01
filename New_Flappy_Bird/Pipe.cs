using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace New_Flappy_Bird
{
    internal class Pipe
    {
        private Texture2D _pipeTop, _pipeBottom;
        private int _moveSpeed = 7;
        private float _xPos;
        private int _gapSize, _middleOffset;

        public Random random = new Random();
        public Pipe(){ }

        public Pipe(Texture2D pipeTop, Texture2D pipeBottom, float xPos, int gapSize, int middleOffset)
        {
            _pipeTop = pipeTop;
            _pipeBottom = pipeBottom;
            _xPos = xPos;
            _gapSize = gapSize;
            _middleOffset = middleOffset;
        }
        public void Draw(SpriteBatch spritebatch)
        {
            spritebatch.Draw(_pipeTop, new Vector2(_xPos, -370-_gapSize/2+_middleOffset), Color.White);
            spritebatch.Draw(_pipeBottom, new Vector2(_xPos,380+_gapSize/2+_middleOffset), Color.White);
        }
        public void Move(int pipeGaps)
        {
            _xPos -= _moveSpeed;
            if (_xPos <= -200)
            {
                _xPos = pipeGaps*3-200;
                _gapSize = random.Next(200, 251);
                _middleOffset = random.Next(-300, 301);
            }
        }
    }
}
