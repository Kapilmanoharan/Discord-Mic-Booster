using System;

namespace AudioProject.Processors
{
    public class LimiterProcessor
    {
        private readonly short limit;

        public LimiterProcessor(short limit = 28000)
        {
            this.limit = limit;
        }

        public byte[] Process(byte[] buffer)
        {
            byte[] output = new byte[buffer.Length];

            for (int i = 0; i < buffer.Length; i += 2)
            {
                short sample = BitConverter.ToInt16(buffer, i);

                if (sample > limit)
                    sample = limit;

                if (sample < -limit)
                    sample = (short)-limit;

                byte[] bytes =
                    BitConverter.GetBytes(sample);

                output[i] = bytes[0];
                output[i + 1] = bytes[1];
            }

            return output;
        }
    }
}