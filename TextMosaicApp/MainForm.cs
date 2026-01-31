using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace TextMosaicApp
{
    public partial class MainForm : Form
    {
        private Bitmap originalImage;
        private Bitmap convertedImage;
        public MainForm() 
        { 
            
           InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.png;*.jpeg;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    originalImage = new Bitmap(ofd.FileName);
                    pictureBox1.Image = originalImage;
                }
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (originalImage == null || string.IsNullOrWhiteSpace(txtText.Text))
            {
                MessageBox.Show("Upload image and enter text first!");
                return;
            }

            string text = txtText.Text;

            // Font size bada rakha (text clear & sharp hoga)
            int fontSize = 12;
            Font font = new Font("Consolas", fontSize, FontStyle.Bold);

            convertedImage = new Bitmap(originalImage.Width, originalImage.Height);

            using (Graphics g = Graphics.FromImage(convertedImage))
            {
                g.Clear(Color.White);
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                int y = 0;
                while (y < originalImage.Height)
                {
                    int x = 0;
                    int charIndex = 0;

                    while (x < originalImage.Width)
                    {
                        if (charIndex >= text.Length) charIndex = 0;
                        char c = text[charIndex];

                        Color pixelColor = originalImage.GetPixel(
                            Math.Min(x, originalImage.Width - 1),
                            Math.Min(y, originalImage.Height - 1));

                        Brush brush = new SolidBrush(pixelColor);

                        g.DrawString(c.ToString(), font, brush, new PointF(x, y));

                        // spacing thoda kam rakha (characters overlap karenge → image clear banegi)
                        x += fontSize - 4;
                        charIndex++;
                    }

                    y += fontSize - 4;
                }
            }

            pictureBox2.Image = convertedImage;




        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (convertedImage == null)
            {
                MessageBox.Show("No converted image to save!");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG Image|*.png";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    convertedImage.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Png);
                    MessageBox.Show("Image saved successfully!");
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            txtText.Clear();
            pictureBox1.Image = null;
            pictureBox2.Image = null;
            originalImage = null;
            convertedImage = null;

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }

}
    

