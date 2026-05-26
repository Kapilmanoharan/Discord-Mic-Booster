using System;
using System.Windows;
using AudioProject.Capture;
using AudioProject.Output;
using AudioProject.Processors;
using AudioProject.Services;
using NAudio.Wave;

namespace AudioProject
{
    public partial class MainWindow : Window
    {
        private AudioCapture capture;
        private DeviceOutput output;
        private GainProcessor gain;
        private AudioMeter meter;
        // private NoiseGateProcessor noiseGate;
        private CompressorProcessor compressor;
        private MakeupGainProcessor makeupGain;
        private LimiterProcessor limiter;
        private VirtualMicOutput virtualMic;

        public MainWindow()
        {
            InitializeComponent();

            capture = new AudioCapture();

            output = new DeviceOutput();

            gain = new GainProcessor(5.0f);

            meter = new AudioMeter();
            
            compressor = new CompressorProcessor(6000,8.0f);

            makeupGain = new MakeupGainProcessor(1.8f);

            limiter = new LimiterProcessor(28000);

            // noiseGate = new NoiseGateProcessor(700);

            virtualMic = new VirtualMicOutput();

            virtualMic.Initialize(
                new WaveFormat(48000,16,1));

            output.Initialize(
                new WaveFormat(
                    48000,
                    16,
                    1),"CABLE Input");

            capture.AudioDataAvailable += data =>
            {
                byte[] processed = gain.Process(data);

                processed = compressor.Process(processed);

                processed = makeupGain.Process(processed);

                processed = limiter.Process(processed);

                float level =
                    meter.GetLevel(processed);

                Dispatcher.Invoke(() =>
                {
                    MicLevelBar.Value =
                        level * 100;
                });

                output.Send(processed);
            };

            capture.Start();
        }

        protected override void OnClosed(
            EventArgs e)
        {
            capture.Stop();
            output.Stop();

            base.OnClosed(e);
        }
    }
}