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
        private KeyboardState _previousKeys;
        private bool _highScoreSaved = false;


        public void Add() //score +1, checks if highscore is beaten, if yes updates and saves new highscore
        {
            _score++;
            if (_score > _best)
            {
                _best = _score;
                SaveHighScore(_best);
            }
        }


        public void Reset() { _score = 0; }


        private int LoadHighScore()
        {
            int best = 0;
            if (File.Exists("highscore.txt"))
            {
                string text = File.ReadAllText("highscore.txt"); //loads previous HS from text file, if file != exist, best score remains at 0
                int.TryParse(text, out best);
            }
            return best;
        }


        private void SaveHighScore(int score)
        {
            File.WriteAllText("highscore.txt", score.ToString()); //saves HS to text file, can be remembered when game is closed
        }


        public void LoadContent(ContentManager content)
        {
            _font = content.Load<SpriteFont>("Font");
            _bronzeMedal = content.Load<Texture2D>("bronze");
            _silverMedal = content.Load<Texture2D>("silver");
            _goldMedal = content.Load<Texture2D>("gold");
        }

        
        public void Draw(SpriteBatch spriteBatch)
        {          
            Vector2 position = new Vector2(220, 40);
            spriteBatch.DrawString(_font, _score.ToString(), position, Color.White); //displays current score during gameplay
        }
        public void DrawGameOver(SpriteBatch spriteBatch)
        {
            spriteBatch.DrawString(_font, "Score: " + _score, new Vector2(170, 300), Color.White); //draw current score
            spriteBatch.DrawString(_font, "Best: " + _best, new Vector2(170, 340), Color.White); //draw best score
            if (_score >= 30)
            {
                spriteBatch.Draw(_goldMedal, new Vector2(170, 390), Color.White); //assigns and displays medal
            }
            else if (_score >= 20)
            {
                spriteBatch.Draw(_silverMedal, new Vector2(170, 390), Color.White);
            }
            else if (_score >= 10)
            {
                spriteBatch.Draw(_bronzeMedal, new Vector2(170, 390), Color.White);
            }

        }

    }
}
//draw medals, 60x60 px, e.g. bronze.png