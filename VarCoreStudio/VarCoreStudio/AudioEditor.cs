using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace VarCoreStudio
{
    public partial class AudioEditor : UserControl
    {
        private string filePath;
        private AudioFileReader reader;
        private WaveOutEvent player;
        private readonly Timer playbackTimer = new Timer { Interval = 40 };
        private decimal currentSeconds;
        private decimal playbackStartSeconds;
        private bool dragging;
        private bool resumeAfterDrag;

        public AudioEditor()
        {
            InitializeComponent();
            waveform.Paint += DrawTimeMarkers;
            playbackTimer.Tick += UpdatePlaybackPosition;
            SelectionChanged(this, EventArgs.Empty);
        }

        private void AudioEditor_VisibleChanged(object sender, EventArgs e)
        {
            if (!Visible)
            {
                dragging = false;
                resumeAfterDrag = false;
                StopPreview();
            }
        }
        private void OpenAudio(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Audio files|*.wav;*.mp3";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    using (AudioFileReader audio =
                        new AudioFileReader(dialog.FileName))
                    {
                        DrawWaveform(audio);
                        StopPreview();

                        filePath = dialog.FileName;
                        fileLabel.Text = Path.GetFileName(filePath);

                        start.Value = 0;

                        decimal duration =
                            (decimal)audio.TotalTime.TotalSeconds;

                        start.Maximum = end.Maximum =
                            Math.Ceiling(duration * 1000) / 1000;

                        end.Value = end.Maximum;
                    }

                    SelectionChanged(this, EventArgs.Empty);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void DrawWaveform(AudioFileReader audio)
        {
            int width = Math.Max(1, waveform.ClientSize.Width);
            int height = Math.Max(1, waveform.ClientSize.Height);
            float[] peaks = new float[width];
            float[] samples = new float[4096 * audio.WaveFormat.Channels];
            long totalSamples = Math.Max(1, audio.Length / sizeof(float));
            long sampleIndex = 0;
            int count;

            while ((count = audio.Read(samples, 0, samples.Length)) > 0)
            {
                for (int i = 0; i < count; i++)
                {
                    int column = (int)Math.Min(width - 1, sampleIndex * width / totalSamples);
                    peaks[column] = Math.Max(peaks[column], Math.Abs(samples[i]));
                    sampleIndex++;
                }
            }

            Bitmap image = new Bitmap(width, height);
            int middle = height / 2;
            using (Graphics graphics = Graphics.FromImage(image))
            {
                graphics.Clear(Color.White);
                graphics.DrawLine(Pens.LightGray, 0, middle, width - 1, middle);
                for (int x = 0; x < width; x++)
                {
                    int amplitude = (int)Math.Round(Math.Min(1f, peaks[x]) * middle);
                    if (amplitude > 0)
                        graphics.DrawLine(Pens.SteelBlue, x, middle - amplitude, x, middle + amplitude);
                }
            }

            Image previousImage = waveform.Image;
            waveform.Image = image;
            if (previousImage != null)
                previousImage.Dispose();
        }

        private void SelectionChanged(object sender, EventArgs e)
        {
            StopPreview();

            bool hasFile = filePath != null;
            

            start.Enabled = hasFile;
            end.Enabled = hasFile;

            play.Enabled =
                hasFile && end.Value > start.Value;
            export.Enabled = play.Enabled;
            SetPlaybackTime(start.Value);
        }

        private ISampleProvider GetSelection(AudioFileReader audio, decimal from)
        {
            audio.CurrentTime =
                TimeSpan.FromSeconds((double)from);

            return new OffsetSampleProvider(audio)
            {
                Take = TimeSpan.FromSeconds(
                    (double)(end.Value - from))
            };
        }

        private void PlayOrPause(object sender, EventArgs e)
        {
            try
            {
                if (player == null)
                {
                    if (currentSeconds >= end.Value)
                        currentSeconds = start.Value;
                    playbackStartSeconds = currentSeconds;
                    reader = new AudioFileReader(filePath);
                    player = new WaveOutEvent();

                    player.Init(GetSelection(reader, playbackStartSeconds));
                    player.PlaybackStopped += PlaybackFinished;
                }

                if (player.PlaybackState == PlaybackState.Playing)
                {
                    player.Pause();
                    playbackTimer.Stop();
                    UpdatePlaybackPosition(this, EventArgs.Empty);
                    play.Text = "Resume";
                }
                else
                {
                    player.Play();
                    playbackTimer.Start();
                    play.Text = "Pause";
                }
            }
            catch (Exception ex)
            {
                StopPreview();
                MessageBox.Show(ex.Message);
            }
        }

        private void PlaybackFinished(object sender, StoppedEventArgs e)
        {
            if (sender != player)
                return;

            StopPreview();
            if (e.Exception == null)
                SetPlaybackTime(end.Value);

            if (e.Exception != null)
                MessageBox.Show(e.Exception.Message);
        }

        private void StopPreview()
        {
            playbackTimer.Stop();
            if (player != null)
            {
                player.PlaybackStopped -= PlaybackFinished;
                player.Dispose();
                player = null;
            }

            if (reader != null)
            {
                reader.Dispose();
                reader = null;
            }

            play.Text = "Play";
        }

        private void ExportWav(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "WAV audio|*.wav";

                dialog.FileName =
                    Path.GetFileNameWithoutExtension(filePath)
                    + "-clip.wav";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                if (string.Equals(dialog.FileName, filePath,
                    StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Choose a different file name.");
                    return;
                }

                try
                {
                    using (AudioFileReader audio =
                        new AudioFileReader(filePath))
                    {
                        WaveFileWriter.CreateWaveFile16(
                            dialog.FileName,
                            GetSelection(audio, start.Value));
                    }

                    MessageBox.Show("Audio exported successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void UpdatePlaybackPosition(object sender, EventArgs e)
        {
            if (player == null) return;
            long bytesPlayed = player.GetPosition();
            int bytesPerSecond = player.OutputWaveFormat.AverageBytesPerSecond;
            decimal secondsPlayed = (decimal)bytesPlayed / bytesPerSecond;
            SetPlaybackTime(playbackStartSeconds + secondsPlayed);
        }

        private void SetPlaybackTime(decimal seconds)
        {
            currentSeconds = Math.Max(start.Value, Math.Min(seconds, end.Value));
            waveform.Invalidate();
        }

        private void DrawTimeMarkers(object sender, PaintEventArgs e)
        {
            decimal totalSeconds = end.Maximum;
            if (waveform.Image == null || totalSeconds == 0)
                return;

            int lastPixel = waveform.ClientSize.Width - 1;
            int bottom = waveform.ClientSize.Height - 1;
            decimal pixelsPerSecond = lastPixel / totalSeconds;

            int startX = (int)(start.Value * pixelsPerSecond);
            int endX = (int)(end.Value * pixelsPerSecond);
            int playbackX = (int)(currentSeconds * pixelsPerSecond);

            e.Graphics.DrawLine(Pens.Green, startX, 0, startX, bottom);
            e.Graphics.DrawLine(Pens.Red, endX, 0, endX, bottom);
            e.Graphics.DrawLine(Pens.DarkOrange, playbackX, 0, playbackX, bottom);

            string time = currentSeconds.ToString("0.00") + " s";
            int labelWidth = TextRenderer.MeasureText(time, Font).Width;
            int labelX = Math.Min(playbackX + 2, waveform.ClientSize.Width - labelWidth);
            Point labelLocation = new Point(Math.Max(0, labelX), 0);
            TextRenderer.DrawText(e.Graphics, time, Font, labelLocation, Color.Black, Color.White);
        }

        private void MovePlayhead(int mouseX)
        {
            int lastPixel = waveform.ClientSize.Width - 1;
            if (lastPixel <= 0)
                return;

            decimal seconds = mouseX * end.Maximum / lastPixel;
            SetPlaybackTime(seconds);
        }
        private void BeginSeek(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || !play.Enabled) return;
            resumeAfterDrag = player != null && player.PlaybackState == PlaybackState.Playing;
            StopPreview();
            dragging = true;
            waveform.Capture = true;
            MovePlayhead(e.X);
        }

        private void DragSeek(object sender, MouseEventArgs e)
        {
            if (dragging) MovePlayhead(e.X);
        }

        private void EndSeek(object sender, MouseEventArgs e)
        {
            if (!dragging || e.Button != MouseButtons.Left) return;
            MovePlayhead(e.X);
            dragging = false;
            waveform.Capture = false;
            if (resumeAfterDrag && currentSeconds < end.Value)
                PlayOrPause(this, EventArgs.Empty);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                StopPreview();
                playbackTimer.Dispose();
                if (waveform.Image != null)
                {
                    waveform.Image.Dispose();
                    waveform.Image = null;
                }
            }

            base.Dispose(disposing);
        }
    }
}
