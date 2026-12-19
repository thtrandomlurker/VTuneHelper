using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VTuneHelper
{
    public partial class OverlayForm : Form
    {
        public void SetImage(Bitmap? image)
        {
            if (image == null)
                return;
            pictureBox1.Image = image;
            pictureBox1.Width = image.Width;
            pictureBox1.Height = image.Height;
            Width = image.Width;
            Height = image.Height;
        }
        public OverlayForm()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (Parent is MainForm p)
                SetImage(p.CurrentImage);
        }
    }
}
