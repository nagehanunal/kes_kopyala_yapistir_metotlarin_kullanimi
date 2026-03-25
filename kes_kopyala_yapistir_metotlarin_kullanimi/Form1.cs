using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kes_kopyala_yapistir_metotlarin_kullanimi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnKes_Click(object sender, EventArgs e)
        {
            if (textBox1.SelectionLength > 0)
            {
                textBox1.Cut();
            }
            else
            {
                MessageBox.Show("Lütfen kesilecek metni seçin");
            }
        }

        private void btnKopyala_Click(object sender, EventArgs e)
        {
            textBox1.Copy();
        }

        private void btnYapistir_Click(object sender, EventArgs e)
        {
            textBox1.Paste();
        }

        private void btnTumunuSil_Click(object sender, EventArgs e)
        {
            textBox1.SelectAll();
            textBox1.Clear();
        }

        private void btnGeriAl_Click(object sender, EventArgs e)
        {
            textBox1.Undo();
        }
    }
}
