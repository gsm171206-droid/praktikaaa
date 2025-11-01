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
    public partial class FormUser2 : Form
    {
        public FormUser2()
        {
            InitializeComponent();
        }

        private void FormUser2_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "baza_dannyhDataSet.Предметы". При необходимости она может быть перемещена или удалена.
            this.предметыTableAdapter.Fill(this.baza_dannyhDataSet.Предметы);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
