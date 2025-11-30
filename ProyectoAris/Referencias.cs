using System;
using System.Configuration;
using System.Diagnostics;
using System.Windows.Forms;
using System.Xml;

namespace ProyectoAris {
    public partial class Referencias : Form {
        delegate void actualizar(TextBox textBox, string s);
        readonly Mensajes2 mensajes;

        public Referencias() {
            InitializeComponent();
            mensajes=new Mensajes2(DatosResibidos);
                 
        }

        private void DatosResibidos(string n, string m, string d) {
            string dato=d;            

            switch (n) {
                case "Estomago":
                if (m=="PhMin")
                    textBoxEstMin?.Invoke(new actualizar(ActualizarTexto), textBoxEstMin,dato);
                else if (m=="PhMax")
                    textBoxEstMax?.Invoke(new actualizar(ActualizarTexto), textBoxEstMax, dato);
                break;
                case "Intestino Delgado":
                if (m=="PhMin")
                    textBoxIntDelMin?.Invoke(new actualizar(ActualizarTexto), textBoxIntDelMin, dato);
                else if (m=="PhMax")
                    textBoxIntDelMax?.Invoke(new actualizar(ActualizarTexto), textBoxIntDelMax, dato);
                break;
                case "Colon Transverso":
                if (m=="PhMin")
                    textBoxColTrasMin?.Invoke(new actualizar(ActualizarTexto), textBoxColTrasMin, dato);
                else if (m=="PhMax")
                    textBoxColTrasMax?.Invoke(new actualizar(ActualizarTexto), textBoxColTrasMax, dato);
                break;
                case "Colon Ascendente":
                if (m=="PhMin")
                    textBoxColAscMin?.Invoke(new actualizar(ActualizarTexto), textBoxColAscMin, dato);
                else if (m=="PhMax")
                    textBoxColAscMax?.Invoke(new actualizar(ActualizarTexto), textBoxColAscMax, dato);
                break;
                case "Colon Descendente":
                if (m=="PhMin")
                    textBoxColDesMin?.Invoke(new actualizar(ActualizarTexto), textBoxColDesMin, dato);
                else if (m=="PhMax")
                    textBoxColDesMax?.Invoke(new actualizar(ActualizarTexto), textBoxColDesMax, dato);
                break;
            }
            
        }

        private void Cerrar_Click(object sender, EventArgs e) {
            foreach (Reactor r in Program.reactors)
                r.MensajePhRef-=mensajes;
            this.Close();
        }

        public void Recargar() {
            foreach (Reactor r in Program.reactors)
                if (r.nombre!=null&&!r.isReciculador) {
                    r.Escribir("PhMin?");
                    System.Threading.Thread.Sleep(15);
                    r.Escribir("PhMax?");                 
                }
            System.Threading.Thread.Sleep(25);
            textBoxEstMax.Text=ConfigurationManager.AppSettings["EstomagoMax"];
            textBoxIntDelMax.Text=ConfigurationManager.AppSettings["Intestino DelgadoMax"];
            textBoxColAscMax.Text=ConfigurationManager.AppSettings["Colon AscendenteMax"];
            textBoxColDesMax.Text=ConfigurationManager.AppSettings["Colon DescendenteMax"];
            textBoxColTrasMax.Text=ConfigurationManager.AppSettings["Colon TransversoMax"];

            textBoxEstMin.Text=ConfigurationManager.AppSettings["EstomagoMin"];
            textBoxIntDelMin.Text=ConfigurationManager.AppSettings["Intestino DelgadoMin"];
            textBoxColAscMin.Text=ConfigurationManager.AppSettings["Colon AscendenteMin"];
            textBoxColDesMin.Text=ConfigurationManager.AppSettings["Colon DescendenteMin"];
            textBoxColTrasMin.Text=ConfigurationManager.AppSettings["Colon TransversoMin"];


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
                        
            foreach (Reactor r in Program.reactors)
                switch (r.nombre) {
                    case "Estomago":
                    r.Escribir("PhMax,"+textBoxEstMax.Text);
                    System.Threading.Thread.Sleep(10);
                    r.Escribir("PhMin,"+textBoxEstMin.Text);                   
                    break;

                    case "Intestino Delgado":
                    r.Escribir("PhMax,"+textBoxIntDelMax.Text);
                    System.Threading.Thread.Sleep(10);
                    r.Escribir("PhMin,"+textBoxIntDelMin.Text);
                    break;

                    case "Colon Transverso":
                    r.Escribir("PhMax,"+textBoxColTrasMax.Text);
                    System.Threading.Thread.Sleep(10);
                    r.Escribir("PhMin,"+textBoxColTrasMin.Text);
                    break;
                    case "Colon Ascendente":
                    r.Escribir("PhMax,"+textBoxColAscMax.Text);
                    System.Threading.Thread.Sleep(10);
                    r.Escribir("PhMin,"+textBoxColAscMin.Text);
                    break;
                    case "Colon Descendente":
                    r.Escribir("PhMax,"+textBoxColDesMax.Text);
                    System.Threading.Thread.Sleep(10);
                    r.Escribir("PhMin,"+textBoxColDesMin.Text);
                    break;

                }


            

            XmlDocument doc = new XmlDocument();
            doc.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);

            foreach (XmlElement element in doc.DocumentElement) {
                if (element.Name=="appSettings")
                    foreach (XmlNode node in element.ChildNodes)
                        switch (node.Attributes[0].Value) {
                            case "EstomagoMin":
                            node.Attributes[1].Value=textBoxEstMin.Text;
                            break;
                            case "Intestino DelgadoMin":
                            node.Attributes[1].Value=textBoxIntDelMin.Text;
                            break;
                            case "Colon AscendenteMin":
                            node.Attributes[1].Value=textBoxColAscMin.Text;
                            break;
                            case "Colon DescendenteMin":
                            node.Attributes[1].Value=textBoxColDesMin.Text;
                            break;
                            case "Colon TransversoMin":
                            node.Attributes[1].Value=textBoxColTrasMin.Text;
                            break;

                            case "EstomagoMax":
                            node.Attributes[1].Value=textBoxEstMax.Text;
                            break;
                            case "Intestino DelgadoMax":
                            node.Attributes[1].Value=textBoxIntDelMax.Text;
                            break;
                            case "Colon AscendenteMax":
                            node.Attributes[1].Value=textBoxColAscMax.Text;
                            break;
                            case "Colon DescendenteMax":
                            node.Attributes[1].Value=textBoxColDesMax.Text;
                            break;
                            case "Colon TransversoMax":
                            node.Attributes[1].Value=textBoxColTrasMax.Text;
                            break;

                        }
                
            }
            Recargar();
            doc.Save(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
            ConfigurationManager.RefreshSection("appSettings");
            MessageBox.Show("Guardado");

        }

        private void ActualizarTexto(TextBox t, string s) {
            t.Text=s;
        }

        private void Referencias_Load(object sender, EventArgs e) {

            foreach (Reactor r in Program.reactors)
                r.MensajePhRef+=mensajes;
            Recargar();

        }

        
     
    }
}