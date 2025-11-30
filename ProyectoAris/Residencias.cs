using System;
using System.Configuration;
using System.Windows.Forms;
using System.Xml;

namespace ProyectoAris {
    public partial class Residencias : Form {
        public Residencias() {
            InitializeComponent();
        }

        public void Recargar() {
            EstomagoTextBox.Text=ConfigurationManager.AppSettings["EstomagoRes"];
            IntestinoDelgadoTextBox.Text=ConfigurationManager.AppSettings["Intestino DelgadoRes"];
            ColonAscendenteTextBox.Text=ConfigurationManager.AppSettings["Colon AscendenteRes"];
            ColonDescendenteTextBox.Text=ConfigurationManager.AppSettings["Colon DescendenteRes"];
            ColonTransversoTextBox.Text=ConfigurationManager.AppSettings["Colon TransversoRes"];

            textBoxEstVol.Text = ConfigurationManager.AppSettings["EstomagoTras"];
            textBoxIntDelVol.Text = ConfigurationManager.AppSettings["Intestino DelgadoTras"];
            textBoxColAscVol.Text = ConfigurationManager.AppSettings["Colon AscendenteTras"];
            textBoxColDesVol.Text = ConfigurationManager.AppSettings["Colon DescendenteTras"];
            textBoxColTrasVol.Text = ConfigurationManager.AppSettings["Colon TransversoTras"];
        }

        private void GuardarButton_Click(object sender, EventArgs e) {
            foreach(Control cont in this.Controls)
                if(cont.GetType()==typeof(GroupBox))
                    foreach(Control cont2 in cont.Controls)
                        if(cont2.GetType()==typeof(TextBox))
                            if (!float.TryParse(cont2.Text, out _)) {
                                MessageBox.Show($"Formato de {cont.Text} incorrecto", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

            XmlDocument doc = new XmlDocument();
            doc.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);

            foreach (XmlElement element in doc.DocumentElement) {
                if (element.Name=="appSettings")
                    foreach (XmlNode node in element.ChildNodes)
                        switch (node.Attributes[0].Value) {
                            case "EstomagoRes":
                            node.Attributes[1].Value=EstomagoTextBox.Text;
                            break;
                            case "Intestino DelgadoRes":
                            node.Attributes[1].Value=IntestinoDelgadoTextBox.Text;
                            break;
                            case "Colon AscendenteRes":
                            node.Attributes[1].Value=ColonAscendenteTextBox.Text;
                            break;
                            case "Colon DescendenteRes":
                            node.Attributes[1].Value=ColonDescendenteTextBox.Text;
                            break;
                            case "Colon TransversoRes":
                            node.Attributes[1].Value=ColonTransversoTextBox.Text;
                            break;


                            case "EstomagoTras":
                                node.Attributes[1].Value = textBoxEstVol.Text;
                                break;
                            case "Intestino DelgadoTras":
                                node.Attributes[1].Value = textBoxIntDelVol.Text;
                                break;
                            case "Colon AscendenteTras":
                                node.Attributes[1].Value = textBoxColAscVol.Text;
                                break;
                            case "Colon DescendenteTras":
                                node.Attributes[1].Value = textBoxColDesVol.Text;
                                break;
                            case "Colon TransversoTras":
                                node.Attributes[1].Value = textBoxColTrasVol.Text;
                                break;

                        }


            }
            doc.Save(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
            ConfigurationManager.RefreshSection("appSettings");
            MessageBox.Show("Guardado");

        }

        private void CerrarButton_Click_1(object sender, EventArgs e) {
            this.Hide();
        }
    }
}
