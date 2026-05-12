using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class fComputer : Form
    {
        public Computer TheComputer; 

        public fComputer(Computer t) 
        {
            InitializeComponent();
            TheComputer = t;
        }

        private void fComputer_Load(object sender, EventArgs e)
        {
            if (TheComputer != null)
            {
                textBox1.Text = TheComputer.Brand;
                textBox2.Text = TheComputer.CPU;
                textBox3.Text = TheComputer.RAM;
                textBox4.Text = TheComputer.StorageGB;
                textBox5.Text = TheComputer.Price;

                chbIsLaptop.Checked = TheComputer.IsLaptop;
                chbHasGPU.Checked = TheComputer.HasDedicatedGPU;
            }
        }

        private void chbIsLaptop_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chbHasGPU_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbBrand_Click(object sender, EventArgs e)
        {

        }

        private void tbCPU_Click(object sender, EventArgs e)
        {

        }

        private void tbRAM_Click(object sender, EventArgs e)
        {

        }

        private void tbStorage_Click(object sender, EventArgs e)
        {

        }

        private void tbPrice_Click(object sender, EventArgs e)
        {

        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            TheComputer.Brand = textBox1.Text.Trim();
            TheComputer.CPU = textBox2.Text.Trim();

            TheComputer.RAM = textBox3.Text.Trim();
            TheComputer.StorageGB = textBox4.Text.Trim();
            TheComputer.Price = textBox5.Text.Trim();

            TheComputer.IsLaptop = chbIsLaptop.Checked;
            TheComputer.HasDedicatedGPU = chbHasGPU.Checked;

            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
