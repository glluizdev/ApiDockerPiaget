using System.ComponentModel.DataAnnotations;

namespace ApiDockerPiaget.Models
{
    public class Escola
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public string Endereco { get; set; } = string.Empty;

        [Required]
        public string Cidade { get; set; } = string.Empty;

        [Phone]
        public string Telefone { get; set; } = string.Empty;

        // Relacionamentos
        public ICollection<Aluno> Alunos { get; set; } = new List<Aluno>();

        public ICollection<Professor> Professores { get; set; } = new List<Professor>();
    }
}