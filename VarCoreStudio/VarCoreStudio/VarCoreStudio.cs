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
            ResizeControls();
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
            assetPanel.Visible = true;
        }

        private void audioButton_Click(object sender, EventArgs e)
        {
            ClearPanels();
            audioPanel.Visible = true;
        }

        private void converterButton_Click(object sender, EventArgs e)
        {
            ClearPanels();
            converterPanel.Visible = true;
        }

        private void docButton_Click(object sender, EventArgs e)
        {
            ClearPanels();
            docPanel.Visible = true;
        }

        private void VarCoreStudio_Load(object sender, EventArgs e)
        {
            ClearPanels();

            homePanel.Visible = true;
        }

        private void VarCoreStudio_SizeChanged(object sender, EventArgs e)
        {
            ResizeControls();
        }

        private void ResizeControls()
        {
            // Tab Panel Auto Resize
            int tabPanelSize = this.ClientSize.Width / 10;
            tabPanel.Size = new Size(tabPanelSize, this.ClientSize.Height);
            tabPanel.Location = new Point(0, 0);

            // Tab Buttons Auto Resize
            int buttonHeight = this.ClientSize.Height / 20;
            int buttonGap = (this.ClientSize.Height / 1000) + buttonHeight;

            homeButton.Size = new Size(tabPanelSize, buttonHeight);
            homeButton.Location = new Point(0, 0);

            spritesButton.Size = new Size(tabPanelSize, buttonHeight);
            spritesButton.Location = new Point(0, homeButton.Location.Y + buttonGap);

            assetButton.Size = new Size(tabPanelSize, buttonHeight);
            assetButton.Location = new Point(0, spritesButton.Location.Y + buttonGap);

            audioButton.Size = new Size(tabPanelSize, buttonHeight);
            audioButton.Location = new Point(0, assetButton.Location.Y + buttonGap);

            converterButton.Size = new Size(tabPanelSize, buttonHeight);
            converterButton.Location = new Point(0, audioButton.Location.Y + buttonGap);

            docButton.Size = new Size(tabPanelSize, buttonHeight);
            docButton.Location = new Point(0, converterButton.Location.Y + buttonGap);

            // Main Panel Auto Resize
            int mainPanelSize = (this.ClientSize.Width / 10) * 9;

            mainPanel.Size = new Size(mainPanelSize, this.ClientSize.Height);
            mainPanel.Location = new Point(tabPanelSize, 0);

            // Assembly Panel Auto Resize
            int w = mainPanel.ClientSize.Width;
            int h = mainPanel.ClientSize.Height;

            Panel[] panels =
            {
                homePanel,
                spriteCanvasPanel,
                assetPanel,
                audioPanel,
                converterPanel,
                docPanel
            };

            foreach (Panel panel in panels)
            {
                panel.Location = new Point(0, 0);
                panel.Size = new Size(w, h);
            }

            // User Controls Auto Resize
            homeUserControl.Size = homePanel.ClientSize;
            spriteCanvasUserControl.Size = spriteCanvasPanel.ClientSize;
            assetLibUserControl.Size = assetPanel.ClientSize;
        }
    }
}
