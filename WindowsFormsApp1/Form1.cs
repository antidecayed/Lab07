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
    public partial class fMain : Form
    {
        public fMain()
        {
            InitializeComponent();
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void bindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void fMain_Load(object sender, EventArgs e)
        {
            gvComputers.AutoGenerateColumns = false;
            gvComputers.AllowUserToAddRows = false;

            bindSrcComputers.DataSource = typeof(Computer);

            DataGridViewColumn column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = "Brand";
            column.Name = "Марка";
            gvComputers.Columns.Add(column);

            column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = "CPU";
            column.Name = "Процесор";
            gvComputers.Columns.Add(column);

            column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = "RAM";
            column.Name = "ОЗП (ГБ)";
            gvComputers.Columns.Add(column);

            column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = "StorageGB";
            column.Name = "Диск (ГБ)";
            gvComputers.Columns.Add(column);

            column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = "Price";
            column.Name = "Ціна";
            gvComputers.Columns.Add(column);

            DataGridViewCheckBoxColumn cbColumn = new DataGridViewCheckBoxColumn();
            cbColumn.DataPropertyName = "IsLaptop";
            cbColumn.Name = "Ноутбук";
            gvComputers.Columns.Add(cbColumn);

            gvComputers.DataSource = bindSrcComputers;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Computer computer = new Computer();
            fComputer ft = new fComputer(computer);

            if (ft.ShowDialog() == DialogResult.OK)
            {
                bindSrcComputers.Add(computer);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (bindSrcComputers.Current == null) return;
            Computer computer = (Computer)bindSrcComputers.List[bindSrcComputers.Position];
            fComputer ft = new fComputer(computer);
            if (ft.ShowDialog() == DialogResult.OK)
            {
                bindSrcComputers.List[bindSrcComputers.Position] = computer;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Видалити поточний запис?", "Видалення",
                    MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                bindSrcComputers.RemoveCurrent();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Очистити всю таблицю?", "Очищення",
                    MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                bindSrcComputers.Clear();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Закрити програму?", "Вихід",
                    MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                Application.Exit();
            }
        }
    }
}
