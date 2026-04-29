using Entidad;

namespace Servicio
{

    public interface IHerramientaServicio
    {
        List<Entidad.Herramienta> ObtenerHerramientas();
        void agregarHerramienta(Entidad.Herramienta herramienta);
        Herramienta ObtenerHerramientaPorId(int id);
        void EliminarHerramienta(int id);
    }
    public class HerramientaServicio : IHerramientaServicio

    {

        private static List<Entidad.Herramienta> _herramientas {  get; set; }
        private static int _idCounter = 3;
        public HerramientaServicio()
        {
            _herramientas = new List<Herramienta>();

            _herramientas.Add(new Entidad.Herramienta { Id = 1, Descripcion = "Martillo", Precio = 10.99m, Imagen = "/imagenes/martillo.jpg" });
            _herramientas.Add(new Entidad.Herramienta { Id = 2, Descripcion = "Destornillador", Precio = 5.49m, Imagen = "/imagenes/destornillador.jpg" });
        }

        public List<Herramienta> ObtenerHerramientas()
        {
            return _herramientas;
        }

        public void agregarHerramienta(Herramienta herramienta)
        {
            herramienta.Id = _idCounter++;

            if (string.IsNullOrEmpty(herramienta.Imagen))
            {
                herramienta.Imagen = "/imagenes/sinimagen.jpg";
            }
            else
            {
                herramienta.Imagen = "/imagenes/" + herramienta.Imagen;
            }

            _herramientas.Add(herramienta);
        }

        public Herramienta ObtenerHerramientaPorId(int id)
        {
            return _herramientas.FirstOrDefault(h => h.Id == id);
        }

        public void EliminarHerramienta(int id)
        {
            var herramienta = ObtenerHerramientaPorId(id);
            if (herramienta != null)
            {
                _herramientas.Remove(herramienta);
            }
        }
    }

    
}
