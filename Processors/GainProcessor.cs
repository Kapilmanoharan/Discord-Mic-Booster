using System;

namespace AudioProject.Processors
{
    public class GainProcessor
    {
        private readonly float gainMultiplier;

        public GainProcessor(float gain)
        {
            gainMultiplier = gain;
        }

        public byte[] Process(byte[] buffer)
        {
            byte[] output = new byte[buffer.Length];

            for (int i = 0; i < buffer.Length; i += 2)
            {
                short sample =
                    BitConverter.ToInt16(buffer, i);

                float amplified =
                    sample * gainMultiplier;

                amplified =
                    MathF.Min(
                        MathF.Max(
                            amplified,
                            short.MinValue),
                        short.MaxValue);

                short finalSample =
                    (short)amplified;

                byte[] bytes =
                    BitConverter.GetBytes(finalSample);

                output[i] = bytes[0];
                output[i + 1] = bytes[1];
            }

            return output;
        }
    }
}