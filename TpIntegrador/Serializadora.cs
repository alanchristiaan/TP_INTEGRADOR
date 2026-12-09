using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Clases
{
    public class Serializadora
    {
        public void EscribirXML(List<Alumno> alumnos, string rutaDestino)
        {
            if (alumnos == null)
            {
                throw new ArgumentNullException(nameof(alumnos), "La lista de alumnos no puede ser nula.");
            }

            if (string.IsNullOrWhiteSpace(rutaDestino))
            {
                throw new ArgumentException("La ruta de destino no es válida.", nameof(rutaDestino));
            }

            XmlSerializer serializer = new XmlSerializer(typeof(List<Alumno>));
            using (FileStream fs = new FileStream(rutaDestino, FileMode.Create))
            {
                serializer.Serialize(fs, alumnos);
            }
        }

        public List<Alumno> LeerXML(string rutaOrigen)
        {
            if (string.IsNullOrWhiteSpace(rutaOrigen))
            {
                throw new ArgumentException("La ruta de origen no es válida.", nameof(rutaOrigen));
            }

            if (!File.Exists(rutaOrigen))
            {
                throw new FileNotFoundException("El archivo XML seleccionado no existe.", rutaOrigen);
            }

            XmlSerializer serializer = new XmlSerializer(typeof(List<Alumno>));
            using (FileStream fs = new FileStream(rutaOrigen, FileMode.Open))
            {
                object resultado = serializer.Deserialize(fs);
                return resultado as List<Alumno> ?? new List<Alumno>();
            }
        }
    }
}
