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

namespace WindowsFormsApp1
{
    public partial class AddForm2 : Form
    {
        public AddForm2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 main = this.Owner as Form2;
            if (main != null)
            {
                // Создаем новую строку для таблицы "Группы"
                DataRow nRow = main.baza_dannyhDataSet.Tables["Предметы"].NewRow();

                // Заполняем строку данными из текстовых полей
                nRow["ID_Предмета"] = tbPredmet.Text;
                nRow["Название"] = tbNazv.Text;
                nRow["Преподаватель"] = tbPrepod.Text;

                // Добавляем строку в таблицу
                main.baza_dannyhDataSet.Tables["Предметы"].Rows.Add(nRow);

                // Обновляем данные в базе данных
                main.предметыTableAdapter.Update(main.baza_dannyhDataSet.Предметы);

                // Принимаем изменения в DataSet
                main.baza_dannyhDataSet.Tables["Предметы"].AcceptChanges();

                // Обновляем DataGridView
                main.dataGridView1.Refresh();

                tbPredmet.Text = "";
                tbNazv.Text = "";
                tbPrepod.Text = "";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
