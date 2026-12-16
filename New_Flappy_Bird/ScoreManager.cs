using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace New_Flappy_Bird
{
    internal class ScoreManager
    {
        private int _score;
        private int _best;
        private SpriteFont _font;
        private Texture2D _silverMedal;
        private Texture2D _bronzeMedal;
        private Texture2D _goldMedal;
        private Texture2D _pixel;
        private KeyboardState _previousKeys;
        private bool _highScoreSaved = false;


        public void Add() //score +1, checks if highscore is beaten, if yes updates and saves new highscore
        {
            _score++;
            if (_score > _best)
            {
                _best = _score;
                SaveHighScore();
            }
        }


        public void Reset() { _score = 0; }


        public void LoadHighScore()
        {
            _best = 0;
            if (File.Exists("highscore.txt"))
            {
                string text = File.ReadAllText("highscore.txt"); //loads previous HS from text file, if file != exist, best score remains at 0
                
                int.TryParse(text, out _best);
            }
        }


        public void SaveHighScore()
        {
            File.WriteAllText("highscore.txt", _score.ToString()); //saves HS to text file, can be remembered when game is closed
        }


        public void LoadContent(ContentManager content)
        {
            _font = content.Load<SpriteFont>("gameFont");
            _bronzeMedal = content.Load<Texture2D>("bronze");
            _silverMedal = content.Load<Texture2D>("silver");
            _goldMedal = content.Load<Texture2D>("gold");
            _pixel = content.Load<Texture2D>("whitePixel");
        }

        
        public void Draw(SpriteBatch spriteBatch)
        {          
            Vector2 position = new Vector2(10, 5);
            spriteBatch.Draw(_pixel, new Rectangle(new Point(0, 0), new Point(80,60)),Color.CornflowerBlue);
            spriteBatch.DrawString(_font, _score.ToString(), position, Color.Black); //displays current score during gameplay
            
        }
        public void DrawGameOver(SpriteBatch spriteBatch)
        {
            spriteBatch.DrawString(_font, "Score: " + _score, new Vector2(200, 325), Color.Black); //draw current score
            spriteBatch.DrawString(_font, "Best: " + _best, new Vector2(200, 400), Color.Black); //draw best score
            spriteBatch.DrawString(_font, "'Space' to try again", new Vector2(600, 350),Color.Black);
            Vector2 medalPosition = new Vector2(400, 350);
            if (_score >= 30)
            {
                spriteBatch.Draw(_goldMedal, medalPosition, Color.White); //assigns and displays medal
            }
            else if (_score >= 20)
            {
                spriteBatch.Draw(_silverMedal, medalPosition, Color.White);
            }
            else if (_score >= 10)
            {
                spriteBatch.Draw(_bronzeMedal, medalPosition, Color.White);
            }

        }

    }
}
//draw medals, 60x60 px, e.g. bronze.png