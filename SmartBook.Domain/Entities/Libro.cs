namespace SmartBook.Domain.Entities
{
    public class Libro
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Nivel { get; set; }
        public string Tipo { get; set; }
        public string Editorial { get; set; }
        public string Edicion { get; set; }
        public int Stock { get; set; }

        public ICollection<LoteIngreso> Lotes { get; set; }
    }
}
