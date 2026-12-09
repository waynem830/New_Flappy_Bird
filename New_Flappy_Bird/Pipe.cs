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
        private int _gapSize, _middleOffset, _topPipeY, _bottomPipeY;
        private bool moving;
        private bool movingUp;

        public Random random = new Random();
        public Pipe(){ }

        public Pipe(Texture2D pipeTop, Texture2D pipeBottom, float xPos, int gapSize, int middleOffset, int movingint)
        {
            _pipeTop = pipeTop;
            _pipeBottom = pipeBottom;
            _xPos = xPos;
            _gapSize = gapSize;

            if (movingint == 0)
            {
                moving = true;
                _middleOffset = middleOffset / 2;
            }
            else
            {
                _middleOffset = middleOffset;
            
            }
            
            
            _topPipeY = -370 - _gapSize / 2 + _middleOffset;
            _bottomPipeY = 380 + _gapSize / 2 + _middleOffset;
            
        }
        public void Draw(SpriteBatch spritebatch)
        {
            spritebatch.Draw(_pipeTop, new Vector2(_xPos, _topPipeY), Color.White);
            spritebatch.Draw(_pipeBottom, new Vector2(_xPos,_bottomPipeY), Color.White);
        }
        public void Move(int pipeGaps)
        {
            _xPos -= _moveSpeed;
            if (moving)
            {
                if (_bottomPipeY >= 700)
                {
                    movingUp = true;
                }
                else if (_bottomPipeY + _gapSize <= 500)
                {
                    movingUp = false;
                }
                if (!movingUp)
                {
                    _topPipeY += 2;
                    _bottomPipeY += 2;
                }
                else if (movingUp)
                {
                    _topPipeY  -= 2;
                    _bottomPipeY -= 2;
                }
            }
            if (_xPos <= -200)
            {
                _xPos = pipeGaps * 3 - 200;
                _gapSize = random.Next(200, 251);
                _middleOffset = random.Next(-300, 301);
                if (random.Next(0,7) == 0)
                {
                    moving = true;
                }
                else
                {
                    moving = false;
                }
            }
        }
        public bool Collides(Vector2 birdPos)
        {
            bool collision = false;
            //is left side of the bird behind the left side of the pipe
            //is the right side of the bird ahead of th right side of the pipe
            if (birdPos.X <= _xPos + 120 && birdPos.X + 1 >= _xPos)
            {
                //is the bottom of the bird below the top of the bottom pipe
                //is the top of the bird above the bottom of the top pipe
                if (birdPos.Y +1 > _bottomPipeY || birdPos.Y < _bottomPipeY - _gapSize)
                {
                    collision = true;
                }
            }
            return collision;
        }
    }
}
