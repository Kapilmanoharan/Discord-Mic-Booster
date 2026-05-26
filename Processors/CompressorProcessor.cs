using System;

namespace AudioProject.Processors
{
    public class CompressorProcessor
    {
        private readonly short threshold;
        private readonly float ratio;

        public CompressorProcessor(
            short threshold = 12000,
            float ratio = 4.0f)
        {
            this.threshold = threshold;
            this.ratio = ratio;
        }

        public byte[] Process(byte[] buffer)
        {
            byte[] output = new byte[buffer.Length];

            for (int i = 0; i < buffer.Length; i += 2)
            {
                short sample =
                    BitConverter.ToInt16(buffer, i);

                int absSample =
                    Math.Abs(sample);

                if (absSample > threshold)
                {
                    int excess =
                        absSample - threshold;

                    excess =
                        (int)(excess / ratio);

                    sample =
                        (short)(
                            Math.Sign(sample) *
                            (threshold + excess));
                }

                byte[] bytes =
                    BitConverter.GetBytes(sample);

                output[i] = bytes[0];
                output[i + 1] = bytes[1];
            }

            return output;
        }
    }
}