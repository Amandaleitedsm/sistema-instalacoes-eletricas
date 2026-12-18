namespace Domain.Entities
{
    public class NiveisDificuldade
    {
        public int IdDificuldade { get; private set; }
        public string NomeNivel { get; private set; }
        public decimal? ValorProfissional { get; private set; }
        public decimal? ValorAjudante { get; private set; }

        public ICollection<CatalogoServicos> Servicos { get; set; } = new List<CatalogoServicos>();

        public NiveisDificuldade(string nomeNivel)
        {
            NomeNivel = nomeNivel;
        }

        public void AdicionarValor(decimal valor, bool profissional = true)
        {
            if (valor < 0) 
                throw new ArgumentException("Os valores não podem ser negativos!");

            if (profissional) ValorProfissional = valor;
            else ValorAjudante = valor;
        }
    }
}
