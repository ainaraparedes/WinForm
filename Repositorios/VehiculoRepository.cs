using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clases.Repositorios
{
    public class VehiculoRepository
    {
        public List<Vehiculo> vehiculos = new List<Vehiculo>();
        public void AgregarVehiculo(Vehiculo vehiculo)
        {
            using (var context = new ApplicationDbContext())
            {
                context.Vehiculos.Add(vehiculo);
                context.SaveChanges();
            }
        }
        public List<Vehiculo> ObtenerVehiculos()
        {
            using (var context = new ApplicationDbContext())
            {
                return context.Vehiculos.ToList();
            }
        }

    }
}
