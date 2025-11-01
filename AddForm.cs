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
    public partial class AddForm : Form
    {
        public AddForm()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 main = this.Owner as Form1;
            if (main != null)
            {
                // Создаем новую строку для таблицы "Группы"
                DataRow nRow = main.baza_dannyhDataSet.Tables["Ученики"].NewRow();

                // Заполняем строку данными из текстовых полей
                nRow["ID_Ученика"] = tbYchenik.Text;
                nRow["Фамилия"] = tbFam.Text;
                nRow["Имя"] = tbName.Text;
                nRow["Класс"] = tbKlass.Text;

                // Добавляем строку в таблицу
                main.baza_dannyhDataSet.Tables["Ученики"].Rows.Add(nRow);

                // Обновляем данные в базе данных
                main.ученикиTableAdapter.Update(main.baza_dannyhDataSet.Ученики);

                // Принимаем изменения в DataSet
                main.baza_dannyhDataSet.Tables["Ученики"].AcceptChanges();

                // Обновляем DataGridView
                main.dataGridView1.Refresh();

                tbYchenik.Text = "";
                tbFam.Text = "";
                tbName.Text = "";
                tbKlass.Text = "";
            }
        }
    }
}
