using System.Drawing;
using System.Windows.Forms;

namespace VarCoreStudio
{
    partial class AudioEditor
    {
        private TableLayoutPanel layout;
        private Button open;
        private Label fileLabel;
        private PictureBox waveform;
        private Label startLabel;
        private NumericUpDown start;
        private Label endLabel;
        private NumericUpDown end;
        private Button play;
        private Button export;

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AudioEditor));
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.open = new System.Windows.Forms.Button();
            this.fileLabel = new System.Windows.Forms.Label();
            this.waveform = new System.Windows.Forms.PictureBox();
            this.startLabel = new System.Windows.Forms.Label();
            this.start = new System.Windows.Forms.NumericUpDown();
            this.endLabel = new System.Windows.Forms.Label();
            this.end = new System.Windows.Forms.NumericUpDown();
            this.play = new System.Windows.Forms.Button();
            this.export = new System.Windows.Forms.Button();
            this.layout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.waveform)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.start)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.end)).BeginInit();
            this.SuspendLayout();
            // 
            // layout
            // 
            resources.ApplyResources(this.layout, "layout");
            this.layout.Controls.Add(this.open, 0, 0);
            this.layout.Controls.Add(this.fileLabel, 1, 0);
            this.layout.Controls.Add(this.waveform, 0, 1);
            this.layout.Controls.Add(this.startLabel, 0, 2);
            this.layout.Controls.Add(this.start, 1, 2);
            this.layout.Controls.Add(this.endLabel, 0, 3);
            this.layout.Controls.Add(this.end, 1, 3);
            this.layout.Controls.Add(this.play, 0, 4);
            this.layout.Controls.Add(this.export, 1, 4);
            this.layout.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.layout.Name = "layout";
            // 
            // open
            // 
            resources.ApplyResources(this.open, "open");
            this.open.Name = "open";
            this.open.Click += new System.EventHandler(this.OpenAudio);
            // 
            // fileLabel
            // 
            resources.ApplyResources(this.fileLabel, "fileLabel");
            this.fileLabel.Name = "fileLabel";
            // 
            // waveform
            // 
            resources.ApplyResources(this.waveform, "waveform");
            this.waveform.BackColor = System.Drawing.Color.White;
            this.layout.SetColumnSpan(this.waveform, 2);
            this.waveform.Name = "waveform";
            this.waveform.TabStop = false;
            this.waveform.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BeginSeek);
            this.waveform.MouseMove += new System.Windows.Forms.MouseEventHandler(this.DragSeek);
            this.waveform.MouseUp += new System.Windows.Forms.MouseEventHandler(this.EndSeek);
            // 
            // startLabel
            // 
            resources.ApplyResources(this.startLabel, "startLabel");
            this.startLabel.Name = "startLabel";
            // 
            // start
            // 
            resources.ApplyResources(this.start, "start");
            this.start.DecimalPlaces = 3;
            this.start.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.start.Maximum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.start.Name = "start";
            this.start.ValueChanged += new System.EventHandler(this.SelectionChanged);
            // 
            // endLabel
            // 
            resources.ApplyResources(this.endLabel, "endLabel");
            this.endLabel.Name = "endLabel";
            // 
            // end
            // 
            resources.ApplyResources(this.end, "end");
            this.end.DecimalPlaces = 3;
            this.end.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.end.Maximum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.end.Name = "end";
            this.end.ValueChanged += new System.EventHandler(this.SelectionChanged);
            // 
            // play
            // 
            resources.ApplyResources(this.play, "play");
            this.play.Name = "play";
            this.play.Click += new System.EventHandler(this.PlayOrPause);
            // 
            // export
            // 
            resources.ApplyResources(this.export, "export");
            this.export.Name = "export";
            this.export.Click += new System.EventHandler(this.ExportWav);
            // 
            // AudioEditor
            // 
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.layout);
            this.Name = "AudioEditor";
            this.VisibleChanged += new System.EventHandler(this.AudioEditor_VisibleChanged);
            this.layout.ResumeLayout(false);
            this.layout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.waveform)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.start)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.end)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
