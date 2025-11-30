using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;

namespace ProyectoAris {
    public partial class Trasvase : Form {

        Dictionary<string, string[]> modulos = new Dictionary<string, string[]>();
        Control estmBol;
        Control estmPaus;
        Control intDelBol;
        Control intDelPaus;
        Control colAscBol;
        Control colAscPaus;
        Control colTrasBol;
        Control colTrasPaus;
        Control colDesBol;
        Control colDesPaus;



        public Trasvase() {
            InitializeComponent();
            trasvaseControlUser2.groupBox1.Text = "Intestino Delgado";
            trasvaseControlUser3.groupBox1.Text = "Colón Ascendente";
            trasvaseControlUser4.groupBox1.Text = "Colón Transverso";
            trasvaseControlUser5.groupBox1.Text = "Colón Descendente";
            estmBol= this.Controls.Find("trasvaseControlUser1", false).First().Controls.Find("textBoxBolo", true).First();
            estmPaus= this.Controls.Find("trasvaseControlUser1", false).First().Controls.Find("textBoxPausa", true).First();
            intDelBol= this.Controls.Find("trasvaseControlUser2", false).First().Controls.Find("textBoxBolo", true).First();
            intDelPaus = this.Controls.Find("trasvaseControlUser2", false).First().Controls.Find("textBoxPausa", true).First();
            colAscBol = this.Controls.Find("trasvaseControlUser3", false).First().Controls.Find("textBoxBolo", true).First();
            colAscPaus = this.Controls.Find("trasvaseControlUser3", false).First().Controls.Find("textBoxPausa", true).First();
            colTrasBol = this.Controls.Find("trasvaseControlUser4", false).First().Controls.Find("textBoxBolo", true).First();
            colTrasPaus = this.Controls.Find("trasvaseControlUser4", false).First().Controls.Find("textBoxPausa", true).First();
            colDesBol = this.Controls.Find("trasvaseControlUser5", false).First().Controls.Find("textBoxBolo", true).First();
            colDesPaus = this.Controls.Find("trasvaseControlUser5", false).First().Controls.Find("textBoxPausa", true).First();


        }

        public void Recargar() {
            estmBol.Text = ConfigurationManager.AppSettings["EstomagoBol"];
            intDelBol.Text = ConfigurationManager.AppSettings["Intestino DelgadoBol"];
            colAscBol.Text = ConfigurationManager.AppSettings["Colon AscendenteBol"];
            colDesBol.Text = ConfigurationManager.AppSettings["Colon DescendenteBol"];
            colTrasBol.Text = ConfigurationManager.AppSettings["Colon TransversoBol"];

            estmPaus.Text = ConfigurationManager.AppSettings["EstomagoPaus"];
            intDelPaus.Text = ConfigurationManager.AppSettings["Intestino DelgadoPaus"];
            colAscPaus.Text = ConfigurationManager.AppSettings["Colon AscendentePaus"];
            colDesPaus.Text = ConfigurationManager.AppSettings["Colon DescendentePaus"];
            colTrasPaus.Text = ConfigurationManager.AppSettings["Colon TransversoPaus"];



        }

        private void GuardarButton_Click(object sender, EventArgs e) {          
            modulos.Clear();            
            foreach (Control controlsThis in this.Controls)
                if (controlsThis.GetType() == typeof(TrasvaseControlUser)) {
                    Control bolo = controlsThis.Controls.Find("textBoxBolo",true).First();
                    Control pausa = controlsThis.Controls.Find("textBoxPausa",true).First();

                    if (!int.TryParse(bolo.Text, out _)) {
                        MessageBox.Show($"Error de formato en {bolo.Parent.Text}, bolo");
                        return;
                    }

                    if (!int.TryParse(pausa.Text, out _)) {
                        MessageBox.Show($"Error de formato en {pausa.Parent.Text}, pausa");
                        return;
                    }





                }
                    
           
            XmlDocument doc = new XmlDocument();
            doc.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);

            foreach (XmlElement element in doc.DocumentElement) {
                if (element.Name == "appSettings")
                    foreach (XmlNode node in element.ChildNodes)
                        switch (node.Attributes[0].Value) {
                            case "EstomagoBol":
                                node.Attributes[1].Value = estmBol.Text;
                                break;
                            case "Intestino DelgadoBol":
                                node.Attributes[1].Value = intDelBol.Text;
                                break;
                            case "Colon AscendenteBol":
                                node.Attributes[1].Value = colAscBol.Text;
                                break;
                            case "Colon DescendenteBol":
                                node.Attributes[1].Value = colDesBol.Text;
                                break;
                            case "Colon TransversoBol":
                                node.Attributes[1].Value = colTrasBol.Text;


                                break;
                            case "EstomagoPaus":
                                node.Attributes[1].Value = estmPaus.Text;
                                break;
                            case "Intestino DelgadoPaus":
                                node.Attributes[1].Value = intDelPaus.Text;
                                break;
                            case "Colon AscendentePaus":
                                node.Attributes[1].Value = colAscPaus.Text;
                                break;
                            case "Colon DescendentePaus":
                                node.Attributes[1].Value = colDesPaus.Text;
                                break;
                            case "Colon TransversoPaus":
                                node.Attributes[1].Value = colTrasPaus.Text;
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

