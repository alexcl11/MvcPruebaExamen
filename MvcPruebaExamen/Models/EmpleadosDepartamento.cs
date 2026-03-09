namespace MvcPruebaExamen.Models
{
    public class EmpleadosDepartamento
    {
        public Departamento Departamento { get; set; }
        public List<Empleado> Empleados { get; set; }
        public int NumeroRegistros { get; set; }
    }
}
