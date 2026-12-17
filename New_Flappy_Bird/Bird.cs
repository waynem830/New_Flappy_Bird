using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace New_Flappy_Bird
{
    public class Bird // Buford
    {
        private Texture2D _sheet;
        private Vector2 _position;
        private const float Gravity = 0.5f;
        private const float FlapSpeed = 6.25f;
        private float velocityY;
        private float _rotation = -45;
        private float rotvel;

        public Bird(Texture2D sheet, Vector2 position)
        {
            _sheet = sheet;
            _position = position;
        }

        public Vector2 PositionA()
        {
            return _position;
        }
        public void Flap()
        {
            velocityY = -FlapSpeed;
            _rotation = -45;
        }

        public void GravityFunc(float flapBreak)
        {
            velocityY += Gravity*flapBreak;
            _position.Y += velocityY;
            if(_rotation < -43.4)
            {
                rotvel = Gravity*0.08f;
                _rotation +=  rotvel;
            }
            

        }

        public void Draw(SpriteBatch spriteBatch)
        {
            Rectangle _hitbox = new Rectangle((int)_position.X, (int)_position.Y, 25, 25);
            Vector2 origin = new Vector2(_position.X, _position.Y );
            spriteBatch.Draw(_sheet, new Vector2(_hitbox.X, _hitbox.Y), null, Color.White, _rotation, new Vector2(0, 0), new Vector2(1.12f, 1.12f), SpriteEffects.None, 0f);
        }   //void SpriteBatch.Draw(Texture2D texture, Rectangle destinationRectangle, Rectangle? sourceRectangle, Color color, float rotation, Vector2 origin, SpriteEffects effects, float layerDepth)
    }
}
