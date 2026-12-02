using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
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
        public void Add() { _score++;  }
        public void Reset() { _score = 0; }
        public void LoadHighScore() { } //load in 
        public void SaveHighScore() { } //load in
    }
        //window = 480 x 720
        

        //if score <= 10, score = bronze
        //if score >10 && score <= 20, score = silver
        //if score >=30,score = gold
        public void Draw(SpriteBatch spriteBatch)
        {
            //keep score on top of screen & update when bird passed another pipe
            //present gameover creen with current score, highscore and medal earned
        }
} 
