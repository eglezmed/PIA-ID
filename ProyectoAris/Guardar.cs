using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Data.SQLite;
using System.IO;
using System.Diagnostics;
using System.Linq;

namespace ProyectoAris {
    public partial class Guardar : Form {

        
        private readonly List<string> nombreModulos = new List<string>() { "Estomago", "Intestino Delgado", "Colon Ascendente", "Colon Transverso", "Colon Descendente" };


        public Guardar() {
            InitializeComponent();
            comboBoxFiltro.SelectedIndex = 0;
            
        }

        private void CerrarButton_Click(object sender, EventArgs e) {
            Hide();
        }


        private void BuscarButton_Click(object sender, EventArgs e) {
            ActualizarTabla();         

        }

        private DataTable TablaDatos(string nombreReactor,string nombreTabla) {
            DataTable t = new DataTable();
            SQLiteConnection connection = new SQLiteConnection(ConfigurationManager.ConnectionStrings["Default"].ConnectionString);
            SQLiteCommand command = new SQLiteCommand();
            command.CommandText = $"select Fecha,Hora,TimePh,Ph,TimeTemperatura,Temperatura,TimeRPM,RPM,TimeTrasvase,Trasvase,Residencia FROM Clave_{nombreTabla} WHERE Reactor='{nombreReactor}'";
            using (SQLiteDataAdapter dataAdapter = new SQLiteDataAdapter(command.CommandText, connection)) {
                
                dataAdapter.Fill(t);
            }
            return t;
        }

        private void Guardar1(object sender, EventArgs e) {
            int index;
            try {
                index = dataGridViewProyectos.CurrentRow.Index;
            } catch (NullReferenceException) {return;  }
            string clave = dataGridViewProyectos.Rows[index].Cells[1].Value.ToString();
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK) {             
                
                foreach (string nombreReactor in nombreModulos)
                    try {
                        Program.ToCSV(TablaDatos(nombreReactor, clave), Path.Combine(folderBrowserDialog.SelectedPath, $"{nombreReactor}.csv"));
                        ProyectosSQLite proyectos=SQLiteConexion.LoadProyecto(clave);
                        StreamWriter sw = new StreamWriter(Path.Combine(folderBrowserDialog.SelectedPath,$"{clave}.txt")); 
                        sw.WriteLine("Instituto: "+proyectos.Instituto);
                        sw.WriteLine("Usuario: "+proyectos.Usuario);
                        sw.WriteLine("Fecha de Inicio: " + proyectos.FechaInicio);
                        sw.WriteLine("Fecha Final: " + proyectos.FechaFinal);
                        sw.WriteLine("Clave: " + proyectos.Clave);
                        sw.WriteLine("Problacion: " + proyectos.Poblacion);
                        sw.WriteLine("Anotaciones: " + proyectos.Anotaciones);
                        sw.Close();

                    } catch {
                        //MessageBox.Show("Error al guardar Seleccione otra ubicación");
                        return;
                    }

                MessageBox.Show("Guardado");





            }
        }

        private void TextBoxFiltro_TextChanged(object sender, EventArgs e) {
            ActualizarTabla();           

        }

        public void ActualizarTabla() {
            string filtro = textBoxFiltro.Text.Trim();
            string typeFiltro = comboBoxFiltro.Text.Replace(" ",String.Empty);
            Debug.WriteLine(typeFiltro);

            using (SQLiteConnection connection = new SQLiteConnection(ConfigurationManager.ConnectionStrings["Default"].ConnectionString)) {
                connection.Open();
                SQLiteCommand sQLiteCommand = new SQLiteCommand($"select * from Proyectos Where {typeFiltro} LIKE '%{filtro}%'", connection);
                SQLiteDataReader dataReader = sQLiteCommand.ExecuteReader();
                dataGridViewProyectos.Rows.Clear();
                while (dataReader.Read()) {
                    int index = dataGridViewProyectos.Rows.Add();
                    dataGridViewProyectos.Rows[index].Cells[0].Value = dataReader["id"];
                    dataGridViewProyectos.Rows[index].Cells[1].Value = dataReader["Clave"];
                    dataGridViewProyectos.Rows[index].Cells[2].Value = dataReader["Instituto"];
                    dataGridViewProyectos.Rows[index].Cells[3].Value = dataReader["Usuario"];
                    dataGridViewProyectos.Rows[index].Cells[4].Value = dataReader["FechaInicio"];
                    dataGridViewProyectos.Rows[index].Cells[5].Value = dataReader["FechaFinal"];

                }
                connection.Close();

            }

        }

        private void ComboBoxFiltro_SelectedIndexChanged(object sender, EventArgs e) {
            textBoxFiltro.Text = String.Empty;
            ActualizarTabla();
        }

        private void ButtonEliminar_Click(object sender, EventArgs e) {
            int index;
            try {
                index = dataGridViewProyectos.CurrentRow.Index;
            } catch (NullReferenceException) { return; }
            string clave = dataGridViewProyectos.Rows[index].Cells[1].Value.ToString();
            if (MessageBox.Show($"¿Desea eliminar el proyecto con clave: {clave}?\n Los proyectos eliminados no se pueden recuperar.",
                "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) {

                SQLiteConnection connection = new SQLiteConnection(ConfigurationManager.ConnectionStrings["Default"].ConnectionString);
                SQLiteCommand command = new SQLiteCommand();
                command.Connection = connection;
                command.CommandText = $"DELETE FROM Proyectos WHERE Clave='{clave}'";
                connection.Open();
                command.ExecuteNonQuery();
                command.CommandText = $"DROP TABLE clave_{clave}";
                command.ExecuteNonQuery();
                connection.Close();
                BuscarButton_Click(null,null);
                
                              
            } 


            

        }
    }
}
