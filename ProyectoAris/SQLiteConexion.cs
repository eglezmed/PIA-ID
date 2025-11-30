using System.Collections.Generic;
using System.Linq;
using System.Configuration;
using System.Data;
using System.Data.SQLite;
using Dapper;
using System.Diagnostics;
using System.Windows.Forms;

namespace ProyectoAris {
    internal class SQLiteConexion {

        public static List<ProyectosSQLite> LoadProyectos() {
            using (IDbConnection connection = new SQLiteConnection(LoadConexionString()) ) {

                return connection.Query<ProyectosSQLite>("select * from Proyectos", new DynamicParameters()).ToList();
                
            }

        }

        public static ProyectosSQLite LoadProyecto(string clave) {
            using (IDbConnection connection = new SQLiteConnection(LoadConexionString())) {

                var output = connection.Query<ProyectosSQLite>($"select * from Proyectos Where Clave= '{clave}'", new DynamicParameters());
                return output.First();
            }


        }

        public static bool SaveProyectos(ProyectosSQLite proyectosSQ) {
            try {
                using (IDbConnection connection = new SQLiteConnection(LoadConexionString())) {
                    connection.Execute("insert into Proyectos"+
                        "(Instituto,Usuario,FechaInicio,FechaFinal,Clave,Poblacion,Anotaciones,isAbierto) values "+
                        "(@Instituto,@Usuario,@FechaInicio,@FechaFinal,@Clave,@Poblacion,@Anotaciones,'Abierto')", proyectosSQ);
                    return true;
                }
            }
            catch(SQLiteException e) {
                if(e.Message.Contains("UNIQUE"))
                    MessageBox.Show("No se ha guardado el proyecto \n La clave del proyecto ya existe");

            }
            return false;

        }

        private static string LoadConexionString(string id="Default") {
            return ConfigurationManager.ConnectionStrings[id].ConnectionString;
        }

        public static void CrearTabla(string nombre) {
            using (IDbConnection connection = new SQLiteConnection(LoadConexionString())) {
                connection.Execute($"CREATE TABLE if not exists Clave_{nombre}( id INTEGER NOT NULL UNIQUE, Fecha	TEXT,"+
	                           "Hora TEXT, Reactor TEXT, TimePh TEXT, Ph TEXT, TimeTemperatura TEXT, Temperatura TEXT,"+
                               "TimeRPM TEXT, RPM TEXT,	TimeTrasvase TEXT, Trasvase TEXT, Residencia TEXT, PRIMARY KEY (id AUTOINCREMENT)); ");
            }
        }

        public static ProyectosSQLite UltimoProyecto() {
            using (IDbConnection connection = new SQLiteConnection(LoadConexionString())) {

               return  connection.Query<ProyectosSQLite>("SELECT * FROM Proyectos ORDER BY id DESC LIMIT 1", new DynamicParameters()).First();
                
            }


        }

        public static List<DatosSQL> LoadDatos(string nombreTabla,string reactor) {
            using (IDbConnection connection = new SQLiteConnection(LoadConexionString())) {

                return connection.Query<DatosSQL>($"select * from Clave_{nombreTabla} where Reactor = '{reactor}' ", new DynamicParameters()).ToList();
                
            }

        }

        public static void SaveDatos(DatosSQL proyectosSQ,string nombreTabla) {
            using (IDbConnection connection = new SQLiteConnection(LoadConexionString())) {
                connection.Execute($"insert into Clave_{nombreTabla}"+
                    " (Fecha,Hora,Reactor,TimePh,Ph,TimeTemperatura,Temperatura,TimeRPM,RPM,TimeTrasvase,Trasvase,Residencia) values "+
                    "(@Fecha,@Hora,@Reactor,@TimePh,@Ph,@TimeTemperatura,@Temperatura,@TimeRPM,@RPM,@TimeTrasvase,@Trasvase,@Residencia)", proyectosSQ);
            }

        }

        public static bool CerrarProyecto() {
            using (IDbConnection connection = new SQLiteConnection(LoadConexionString())) {
                connection.Execute("UPDATE Proyectos SET isAbierto='Cerrado' WHERE id="+ UltimoProyecto().id.ToString());
            }
            return true;
        }

        public static bool UsuarioValido(string usuario, string password) {
            
            List<Usuarios> usuarios = new List<Usuarios>();

            using (IDbConnection connection = new SQLiteConnection(LoadConexionString())) {

                usuarios = connection.Query<Usuarios>("select * from Usuarios", new DynamicParameters()).ToList();
                
            }
       

            if (usuarios.Where(u => u.Usuario==usuario).Where(u => u.Password==password).Count()>0)
               
                return true;
            return false;

           

        }

    }
}
