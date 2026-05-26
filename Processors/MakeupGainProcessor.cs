using System;

namespace AudioProject.Processors
{
    public class MakeupGainProcessor
    {
        private readonly float gain;

        public MakeupGainProcessor(float gain = 1.8f)
        {
            this.gain = gain;
        }

        public byte[] Process(byte[] buffer)
        {
            byte[] output = new byte[buffer.Length];

            for (int i = 0; i < buffer.Length; i += 2)
            {
                short sample =
                    BitConverter.ToInt16(buffer, i);

                float value =
                    sample * gain;

                value =
                    MathF.Min(
                        MathF.Max(
                            value,
                            short.MinValue),
                        short.MaxValue);

                short finalSample =
                    (short)value;

                byte[] bytes =
                    BitConverter.GetBytes(finalSample);

                output[i] = bytes[0];
                output[i + 1] = bytes[1];
            }

            return output;
        }
    }
}