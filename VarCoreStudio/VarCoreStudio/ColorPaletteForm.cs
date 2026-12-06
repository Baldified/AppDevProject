using System.Drawing;
using System.Windows.Forms;

namespace VarCoreStudio
{
    public partial class ColorPaletteForm : Form
    {
        public Color SelectedColor => preview.BackColor;

        public ColorPaletteForm()
        {
            InitializeComponent();
            palette.ColorSelected += (sender, color) => preview.BackColor = color;
        }

        public ColorPaletteForm(Color currentColor) : this()
        {
            preview.BackColor = currentColor;
        }
    }
}
