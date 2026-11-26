using System.Text.Json.Serialization;

namespace ProjetoFinalPortfolio.Api.Models
{
    public class Aluno
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Turma { get; set; }
        public string TurmaId { get; set; }

        [JsonIgnore]
        public Turma? Turmas { get; set; }

    }
}
