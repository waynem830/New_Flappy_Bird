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
        private const float FlapSpeed = 5;
        private float velocityY;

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
        }

        public void GravityFunc(float flapBreak)
        {
            velocityY += Gravity*flapBreak;
            _position.Y += velocityY;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            Rectangle _hitbox = new Rectangle((int)_position.X, (int)_position.Y, 25, 25);
            Vector2 origin = new Vector2(_position.X, _position.Y );
            spriteBatch.Draw(_sheet, _hitbox, Color.White);
        }
    }
}
