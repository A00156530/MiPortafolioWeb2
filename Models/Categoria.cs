using System.Collections.Generic;

public class Categoria
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public ICollection<Proyecto> Proyectos { get; set; }
}
