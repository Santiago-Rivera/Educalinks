namespace Educalinks.DTOs
{
    public class PortafolioDTO
    {
        public string NombreMateria { get; set; } = "";
        public string Curso { get; set; } = string.Empty;
        public string? Horario { get; set; }
        public string? Profesor { get; set; }
        public string? Title { get; set; }
        public string? Img { get; set; }
        public string? Aula { get; set; }
    }
}