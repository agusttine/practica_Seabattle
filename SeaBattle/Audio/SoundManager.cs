using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle.Audio
{
    public class SoundManager
    {
        private string soundFolder = "Sounds";

        public void PlaySound(string fileName)
        {
            string path = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                soundFolder,
                fileName);

            if (File.Exists(path))
            {
                SoundPlayer player = new SoundPlayer(path);
                player.Play();
            }
        }

        public void PlayShot()
        {
            PlaySound("vistrel.wav");
        }

        public void PlayHit()
        {
            PlaySound("shot.wav");
        }

        public void PlayMiss()
        {
            PlaySound("promah.wav");
        }

        public void PlayDestroy()
        {
            PlaySound("popadanie.wav");
        }

        public void PlayWin()
        {
            PlaySound("victory.wav");
        }

        public void PlayLose()
        {
            PlaySound("sad-trombone.wav");
        }
    }
}
