using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SeaBattle.Audio
{
    public class SoundManager
    {
        private static SoundPlayer musicPlayer;
        private string soundFolder = "Sounds";

        [DllImport("winmm.dll", CharSet = CharSet.Auto)]
        private static extern int mciSendString(
            string command,
            StringBuilder returnValue,
            int returnLength,
            IntPtr callback);

        [DllImport("winmm.dll", CharSet = CharSet.Auto)]
        private static extern int mciGetErrorString(
            int errorCode,
            StringBuilder errorText,
            int errorTextSize);

        private static bool musicPlaying = false;

        // Выполнение команды MCI
        private void SendCommand(string command)
        {
            mciSendString(command, null, 0, IntPtr.Zero);
        }

        // Показ ошибки Windows
        private void ShowError(int code)
        {
            StringBuilder error = new StringBuilder(256);
            mciGetErrorString(code, error, error.Capacity);

            MessageBox.Show(error.ToString());
        }

        // Фоновая музыка
        public void PlayMusic()
        {
            //string path = Path.Combine(
            //    AppDomain.CurrentDomain.BaseDirectory,
            //    soundFolder,
            //    "more.wav");

            //if (!File.Exists(path))
            //{
            //    MessageBox.Show("Не найден файл:\n" + path);
            //    return;
            //}

            //if (musicPlayer != null)
            //    return;

            //try
            //{
            //    musicPlayer = new SoundPlayer(path);
            //    musicPlayer.Load();
            //    musicPlayer.PlayLooping();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Ошибка музыки: " + ex.Message);
            //}
        }

        // Остановка музыки
        public void StopMusic()
        {
            if (musicPlayer != null)
            {
                musicPlayer.Stop();
                musicPlayer.Dispose();
                musicPlayer = null;
            }
        }

        // Отдельные звуковые эффекты
        public void PlaySound(string fileName)
        {
            string path = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                soundFolder,
                fileName);

            if (!File.Exists(path))
                return;

            string alias = "sound" + Guid.NewGuid().ToString("N");

            int result = mciSendString(
                "open \"" + path + "\" type waveaudio alias " + alias,
                null, 0, IntPtr.Zero);

            if (result != 0)
                return;

            result = mciSendString(
                "play " + alias + " notify",
                null, 0, IntPtr.Zero);

            if (result != 0)
            {
                SendCommand("close " + alias);
            }
        }

        //public void PlayShot()
        //{
        //    PlaySound("vistrel.wav");
        //}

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