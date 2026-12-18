namespace Domain.Entities
{
    public class CatalogoServicos
    {
        public int IdServico { get; private set; }
        public string DescricaoServico { get; private set; }
        public int IdDificuldade { get; private set; }

        public NiveisDificuldade NivelDificuldade { get; private set; }
        public ICollection<OrcamentoServicos> OrcamentoServicos { get; set; } = new List<OrcamentoServicos>();

        public CatalogoServicos(string descricaoServico, int idDificuldade)
        {
            DescricaoServico = descricaoServico;
            IdDificuldade = idDificuldade;
        }

        public void AdicionarIdDificuldade(int idDificuldade)
        {
            IdDificuldade = (int)idDificuldade;
        }

        public void AdicionarDescricaoServico(string descricaoServico)
        {
            DescricaoServico = (string)descricaoServico;
        }
    }
}
