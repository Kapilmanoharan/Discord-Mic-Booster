using System;

namespace AudioProject.Services
{
    public class AudioMeter
    {
        public float GetLevel(byte[] buffer)
        {
            double sum = 0;

            for (int i = 0; i < buffer.Length; i += 2)
            {
                short sample =
                    BitConverter.ToInt16(buffer, i);

                sum += sample * sample;
            }

            double rms =
                Math.Sqrt(
                    sum / (buffer.Length / 2));

            return (float)(rms / short.MaxValue);
        }
    }
}