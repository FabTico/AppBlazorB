

using AppBlazor.Entities;

namespace AppBlazor.Client.Services
{
    public class LibroService
    {
        private List<LibroListCLS> lista;
        public LibroService() { 
        lista= new List<LibroListCLS>();
            lista.Add(new LibroListCLS {  idLibro = 1, titulo = "Cien años de soledad"  });
            lista.Add(new LibroListCLS {idLibro = 2, titulo = "Don Quijote de la Mancha" });
        }
        public List<LibroListCLS> listarlibros() {
            return lista;
        }
    }
}
