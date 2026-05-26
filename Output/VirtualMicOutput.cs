using NAudio.Wave;

namespace AudioProject.Output
{
    public class VirtualMicOutput
    {
        private BufferedWaveProvider? buffer;
        private WaveOutEvent? waveOut;

        public void Initialize(WaveFormat format)
        {
            buffer = new BufferedWaveProvider(format);

            buffer.DiscardOnBufferOverflow = true;

            waveOut = new WaveOutEvent();

            waveOut.Init(buffer);

            waveOut.Play();
        }

        public void Send(byte[] data)
        {
            buffer?.AddSamples(
                data,
                0,
                data.Length);
        }

        public void Stop()
        {
            waveOut?.Stop();
            waveOut?.Dispose();
        }
    }
}