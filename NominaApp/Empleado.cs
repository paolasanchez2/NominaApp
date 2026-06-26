using System;

namespace NominaApp
{
    
    public class Empleado
    {
        public string Nombre { get; set; }
        public virtual double CalcularSalario() => 1000.0; 
    }

    
    public class Gerente : Empleado
    {
        public override double CalcularSalario() => 2500.0;
    }

   
    public class Tecnico : Empleado
    {
        public override double CalcularSalario() => 1500.0;
    }
}