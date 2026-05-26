using System;
using NAudio.Wave;

namespace AudioProject.Output
{
    public class DeviceOutput
    {
        private BufferedWaveProvider? buffer;
        private WaveOutEvent? waveOut;

        public void Initialize(
            WaveFormat format,
            string deviceName)
        {
            buffer = new BufferedWaveProvider(format);

            buffer.DiscardOnBufferOverflow = true;

            int deviceId = -1;

            for(int i = 0; i < WaveOut.DeviceCount; i++)
            {
                var capabilities =
                    WaveOut.GetCapabilities(i);

                Console.WriteLine(
                    $"Device {i}: {capabilities.ProductName}");

                if(capabilities.ProductName
                    .Contains(deviceName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    deviceId = i;
                    break;
                }
            }

            if(deviceId == -1)
            {
                throw new Exception(
                    $"Device '{deviceName}' not found");
            }

            waveOut = new WaveOutEvent();

            waveOut.DeviceNumber = deviceId;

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