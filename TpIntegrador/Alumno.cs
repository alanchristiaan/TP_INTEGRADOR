namespace Clases
{
    public class Alumno
    {
        private int legajo;
        private string nombre;
        private string apellido;
        private float nota;
        
        public Alumno()
        {

        }
        public Alumno(string nombre, string apellido, float nota):this()
        {
            this.nombre = nombre;
            this.apellido = apellido;
            this.nota = nota;
        }

        public Alumno(int legajo, string nombre, string apellido, float nota):this(nombre, apellido, nota)
        {
            this.legajo = legajo;
        }

        public int Legajo { get => legajo; set => legajo = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Apellido { get => apellido; set => apellido = value; }
        public float Nota { get => nota; set => nota = value; }

        public override string ToString()
        {
            return $"Legajo: {Legajo}; Nombre: {Nombre}; Apellido: {Apellido}; Nota: {Nota}";
        }
    }
}
