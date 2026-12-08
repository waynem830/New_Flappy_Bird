using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Audio;

namespace New_Flappy_Bird.Content
{
    internal class SoundManager
    {
        private SoundEffect _flapSound; //stores the sound effect
        private SoundEffect _scoreSound;
        private SoundEffect _crashSound;

        public void LoadContent(ContentManager content) //loads sound files
        {
            _flapSound = content.Load<SoundEffect>("flap");
            _scoreSound = content.Load<SoundEffect>("score");
            _crashSound = content.Load<SoundEffect>("crash");
        }

        public void PlayFlap() //plays sound
        {
            _flapSound.Play();
        }

        public void PlayScore()
        {
            _scoreSound.Play();
        }

        public void PlayCrash()
        {
            _crashSound.Play();
        }
    }
    //import sound files
}  //open content.mgcb with MGCB editor, edit - add - existing item - find content folder - select flap.wav, score.wav and crash.wav, click build