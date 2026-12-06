using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VarCoreStudio
{
    public partial class VarCoreStudio : Form
    {
        public VarCoreStudio()
        {
            InitializeComponent();


        }
        private void ClearPanels()
        {
            homePanel.Visible = false;
            spriteCanvasPanel.Visible = false;
            assetPanel.Visible = false;
            audioPanel.Visible = false;
            converterPanel.Visible = false;
            docPanel.Visible = false;
        }

        private void homeButton_Click(object sender, EventArgs e)
        {
            ClearPanels();
            homePanel.Size = new Size(625, 481);
            homePanel.Visible = true;
        }

        private void spritesButton_Click(object sender, EventArgs e)
        {
            ClearPanels();
            spriteCanvasPanel.Visible = true;
        }

        private void assetButton_Click(object sender, EventArgs e)
        {
            ClearPanels();
            assetPanel.Size = new Size(625, 481);
            assetPanel.Visible = true;
        }

        private void audioButton_Click(object sender, EventArgs e)
        {
            ClearPanels();
            audioPanel.Size = new Size(625, 481);
            audioPanel.Visible = true;
        }

        private void converterButton_Click(object sender, EventArgs e)
        {
            ClearPanels();
            converterPanel.Size = new Size(625, 481);
            converterPanel.Visible = true;
        }

        private void docButton_Click(object sender, EventArgs e)
        {
            ClearPanels();
            docPanel.Size = new Size(625, 481);
            docPanel.Visible = true;
        }

        private void VarCoreStudio_Load(object sender, EventArgs e)
        {
            ClearPanels();
            homePanel.Location = new Point(98, 13);
            spriteCanvasPanel.Location = new Point(98, 13);
            assetPanel.Location = new Point(98, 13);
            audioPanel.Location = new Point(98, 13);
            converterPanel.Location = new Point(98, 13);
            docPanel.Location = new Point(98, 13);

            homePanel.Size = new Size(625, 481);
            spriteCanvasPanel.Size = new Size(625, 481);
            assetPanel.Size = new Size(625, 481);
            audioPanel.Size = new Size(625, 481);
            converterPanel.Size = new Size(625, 481);
            docPanel.Size = new Size(625, 481);
            
            homePanel.Visible = true;
        }
    }
}
