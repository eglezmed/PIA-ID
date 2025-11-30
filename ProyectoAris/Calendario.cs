using System;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Configuration;
using System.Diagnostics;

namespace ProyectoAris {
    public partial class Calendario : Form {
        public Calendario() {
            InitializeComponent();
            ActualizarTabla();     
           

        }

        private void ButtonGuardar_Click(object sender, EventArgs e) {

            if (comboBoxModulo.SelectedIndex < 0) {
                MessageBox.Show("Seleccione un modulo", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
                 

            string date = $"'{Micalendario.SelectionStart.ToShortDateString()}'";
            string time = $"'{dateTimePickerHora.Text}'";
            string modulo =  $"'{comboBoxModulo.Text}'";
            string duracion= $"'{maskedTextBoxDuracion.Text}'";
            string estabilizar=checkBoxEstablizar.Checked ? "True" : "False" ;
            string estabilizar2 = $"'{estabilizar}'";
           
            if (!float.TryParse(textBoxTrasvase.Text, out _)) {
                MessageBox.Show("Formato de Trasvase incorrecto", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!float.TryParse(textBoxPhMin.Text, out _)) {
                MessageBox.Show("Formato de PhMin incorrecto", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!float.TryParse(textBoxPhMax.Text, out _)) {
                MessageBox.Show("Formato de PhMax incorrecto", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string trasvase= $"'{textBoxTrasvase.Text}'";
            string phMin = $"'{textBoxPhMin.Text}'";
            string phMax = $"'{textBoxPhMax.Text}'";

            string values = string.Join(",",date,time,modulo,duracion,trasvase,phMin,phMax,estabilizar2);
            using (SQLiteConnection connection = new SQLiteConnection(ConfigurationManager.ConnectionStrings["Default"].ConnectionString)) {
                connection.Open();
                SQLiteCommand sQLiteCommand = new SQLiteCommand($"INSERT INTO Calendario(Fecha,Hora,Modulo,Duracion,Trasvase,PhMin,PhMax,Estabilizar) VALUES({values})", connection);
                sQLiteCommand.ExecuteNonQuery();
                connection.Close();
            }
            ActualizarTabla();
            
        }

        private void ActualizarTabla() {
            string date = $"'{Micalendario.SelectionStart.ToShortDateString()}'";
            using (SQLiteConnection connection = new SQLiteConnection(ConfigurationManager.ConnectionStrings["Default"].ConnectionString)) {
                connection.Open();
                SQLiteCommand sQLiteCommand = new SQLiteCommand("select * from Calendario Where Fecha="+date, connection);
                SQLiteDataReader dataReader = sQLiteCommand.ExecuteReader();
                dataGridViewCalendario.Rows.Clear();
                while (dataReader.Read()) {
                    int index = dataGridViewCalendario.Rows.Add();
                    dataGridViewCalendario.Rows[index].Cells[0].Value = dataReader["id"];
                    dataGridViewCalendario.Rows[index].Cells[1].Value = dataReader["Modulo"];
                    dataGridViewCalendario.Rows[index].Cells[2].Value = dataReader["Hora"];
                    dataGridViewCalendario.Rows[index].Cells[3].Value = dataReader["Duracion"];
                    dataGridViewCalendario.Rows[index].Cells[4].Value = dataReader["Trasvase"];
                    dataGridViewCalendario.Rows[index].Cells[5].Value = dataReader["PhMin"];
                    dataGridViewCalendario.Rows[index].Cells[6].Value = dataReader["PhMax"];
                    dataGridViewCalendario.Rows[index].Cells[7].Value = dataReader["Estabilizar"];
                    
                }
                connection.Close();
                
            }

        }
 
        private void ButtonCerrar_Click(object sender, EventArgs e) {
            this.DialogResult=DialogResult.OK;


        }

        private void ButtonBorrar_Click(object sender, EventArgs e) {
            int index;
            try {
                index = dataGridViewCalendario.CurrentRow.Index; }
            catch (NullReferenceException) { return; }
            string id = dataGridViewCalendario.Rows[index].Cells[0].Value.ToString();
            using (SQLiteConnection connection = new SQLiteConnection(ConfigurationManager.ConnectionStrings["Default"].ConnectionString)) {
                connection.Open();
                SQLiteCommand sQLiteCommand = new SQLiteCommand("DELETE FROM Calendario WHERE id="+id, connection);
                sQLiteCommand.ExecuteNonQuery();
                connection.Close();
            }
            ActualizarTabla();
        }

        private void MonthCalendar_DateChanged(object sender, DateRangeEventArgs e) {
            ActualizarTabla();
        }

        private void ComboBoxModulo_SelectedIndexChanged(object sender, EventArgs e) {
            string nombre = Program.SinAcentos(comboBoxModulo.Text);
            string tiempo= ConfigurationManager.AppSettings[$"{nombre}Res"];
            string trasvase = ConfigurationManager.AppSettings[$"{nombre}Tras"];
            string phMin = ConfigurationManager.AppSettings[$"{nombre}Min"];
            string phMax = ConfigurationManager.AppSettings[$"{nombre}Max"];
            maskedTextBoxDuracion.Text = tiempo;
            textBoxTrasvase.Text = trasvase;
            textBoxPhMin.Text = phMin;
            textBoxPhMax.Text = phMax;
        }

        
    }
}
