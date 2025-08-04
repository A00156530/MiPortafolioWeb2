using System;

public class Proyecto
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Descripcion { get; set; }
    public string ImagenUrl { get; set; }
    public DateTime FechaCreacion { get; set; }

    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; }
}
