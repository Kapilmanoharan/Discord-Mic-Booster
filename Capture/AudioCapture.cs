using NAudio.Wave;

namespace AudioProject.Capture
{
    public class AudioCapture
    {
        private WaveInEvent? waveIn;

        public event Action<byte[]>? AudioDataAvailable;

        public void Start()
        {
            waveIn = new WaveInEvent();

            waveIn.WaveFormat = new WaveFormat(
                48000,
                16,
                1
            );

            waveIn.BufferMilliseconds = 5;

            waveIn.NumberOfBuffers = 2;

            waveIn.DataAvailable += (sender, e) =>
            {
                byte[] buffer = new byte[e.BytesRecorded];

                Array.Copy(
                    e.Buffer,
                    buffer,
                    e.BytesRecorded
                );

                AudioDataAvailable?.Invoke(buffer);
            };

            waveIn.StartRecording();
        }

        public void Stop()
        {
            waveIn?.StopRecording();
            waveIn?.Dispose();
        }
    }
}