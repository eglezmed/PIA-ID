using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;


namespace ProyectoAris {
    internal static class Program {
        static public List<Reactor> reactors=new List<Reactor>();
        static public List<ControlReactores> controlReactors=new List<ControlReactores>();
        static public List<string> nombreModulos = new List<string>() { "Estomago", "Intestino Delgado", "Colon Ascendente", "Colon Transverso", "Colon Descendente", "?" };
        static public string tablaActual;

        //static public enum reactores
        

        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main() {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new ArisForm());
        }

        public static string SinAcentos(string s) {
            byte[] bytes = System.Text.Encoding.GetEncoding("ISO-8859-8").GetBytes(s);
            return System.Text.Encoding.UTF8.GetString(bytes);

        }

        public static void ToCSV(this DataTable dtDataTable, string strFilePath) {
            StreamWriter sw = new StreamWriter(strFilePath, false);                
            for (int i = 0; i < dtDataTable.Columns.Count; i++) {
                sw.Write(dtDataTable.Columns[i]);
                if (i < dtDataTable.Columns.Count - 1) {
                    sw.Write(",");
                }
            }
            sw.Write(sw.NewLine);
            foreach (DataRow dr in dtDataTable.Rows) {
                for (int i = 0; i < dtDataTable.Columns.Count; i++) {
                    if (!Convert.IsDBNull(dr[i])) {
                        string value = dr[i].ToString();
                        if (value.Contains(',')) {
                            value = String.Format("\"{0}\"", value);
                            sw.Write(value);
                        } else {
                            sw.Write(dr[i].ToString());
                        }
                    }
                    if (i < dtDataTable.Columns.Count - 1) {
                        sw.Write(",");
                    }
                }
                sw.Write(sw.NewLine);
            }
            sw.Close();
        }
    }
}
