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
            this.layout.ColumnCount = 2;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.Controls.Add(this.open, 0, 0);
            this.layout.Controls.Add(this.fileLabel, 1, 0);
            this.layout.Controls.Add(this.waveform, 0, 1);
            this.layout.Controls.Add(this.startLabel, 0, 2);
            this.layout.Controls.Add(this.start, 1, 2);
            this.layout.Controls.Add(this.endLabel, 0, 3);
            this.layout.Controls.Add(this.end, 1, 3);
            this.layout.Controls.Add(this.play, 0, 4);
            this.layout.Controls.Add(this.export, 1, 4);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.layout.Location = new System.Drawing.Point(0, 0);
            this.layout.Name = "layout";
            this.layout.Padding = new System.Windows.Forms.Padding(12);
            this.layout.RowCount = 5;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 106F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.Size = new System.Drawing.Size(625, 481);
            this.layout.TabIndex = 0;
            // 
            // open
            // 
            this.open.AutoSize = true;
            this.open.Location = new System.Drawing.Point(15, 15);
            this.open.Name = "open";
            this.open.Size = new System.Drawing.Size(75, 23);
            this.open.TabIndex = 0;
            this.open.Text = "Open audio";
            this.open.Click += new System.EventHandler(this.OpenAudio);
            // 
            // fileLabel
            // 
            this.fileLabel.AutoSize = true;
            this.fileLabel.Location = new System.Drawing.Point(99, 12);
            this.fileLabel.Name = "fileLabel";
            this.fileLabel.Size = new System.Drawing.Size(109, 13);
            this.fileLabel.TabIndex = 1;
            this.fileLabel.Text = "No audio file selected";
            // 
            // waveform
            // 
            this.waveform.AccessibleName = "Audio waveform";
            this.waveform.BackColor = System.Drawing.Color.White;
            this.layout.SetColumnSpan(this.waveform, 2);
            this.waveform.Dock = System.Windows.Forms.DockStyle.Fill;
            this.waveform.Location = new System.Drawing.Point(15, 44);
            this.waveform.Name = "waveform";
            this.waveform.Size = new System.Drawing.Size(595, 100);
            this.waveform.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.waveform.TabIndex = 2;
            this.waveform.TabStop = false;
            this.waveform.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BeginSeek);
            this.waveform.MouseMove += new System.Windows.Forms.MouseEventHandler(this.DragSeek);
            this.waveform.MouseUp += new System.Windows.Forms.MouseEventHandler(this.EndSeek);
            // 
            // startLabel
            // 
            this.startLabel.AutoSize = true;
            this.startLabel.Location = new System.Drawing.Point(15, 147);
            this.startLabel.Name = "startLabel";
            this.startLabel.Size = new System.Drawing.Size(78, 13);
            this.startLabel.TabIndex = 3;
            this.startLabel.Text = "Start (seconds)";
            // 
            // start
            // 
            this.start.DecimalPlaces = 3;
            this.start.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.start.Location = new System.Drawing.Point(99, 150);
            this.start.Maximum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.start.Name = "start";
            this.start.Size = new System.Drawing.Size(120, 20);
            this.start.TabIndex = 4;
            this.start.ValueChanged += new System.EventHandler(this.SelectionChanged);
            // 
            // endLabel
            // 
            this.endLabel.AutoSize = true;
            this.endLabel.Location = new System.Drawing.Point(15, 173);
            this.endLabel.Name = "endLabel";
            this.endLabel.Size = new System.Drawing.Size(75, 13);
            this.endLabel.TabIndex = 5;
            this.endLabel.Text = "End (seconds)";
            // 
            // end
            // 
            this.end.DecimalPlaces = 3;
            this.end.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.end.Location = new System.Drawing.Point(99, 176);
            this.end.Maximum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.end.Name = "end";
            this.end.Size = new System.Drawing.Size(120, 20);
            this.end.TabIndex = 6;
            this.end.ValueChanged += new System.EventHandler(this.SelectionChanged);
            // 
            // play
            // 
            this.play.Location = new System.Drawing.Point(15, 202);
            this.play.Name = "play";
            this.play.Size = new System.Drawing.Size(75, 23);
            this.play.TabIndex = 7;
            this.play.Text = "Play";
            this.play.Click += new System.EventHandler(this.PlayOrPause);
            // 
            // export
            // 
            this.export.AutoSize = true;
            this.export.Location = new System.Drawing.Point(99, 202);
            this.export.Name = "export";
            this.export.Size = new System.Drawing.Size(75, 23);
            this.export.TabIndex = 8;
            this.export.Text = "Export WAV";
            this.export.Click += new System.EventHandler(this.ExportWav);
            // 
            // AudioEditor
            // 
            this.Controls.Add(this.layout);
            this.Name = "AudioEditor";
            this.Size = new System.Drawing.Size(625, 481);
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
