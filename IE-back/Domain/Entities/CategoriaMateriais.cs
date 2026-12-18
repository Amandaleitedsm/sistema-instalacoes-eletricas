namespace Domain.Entities
{
    public class CategoriaMateriais
    {
        public int IdCategoria { get; private set; }
        public string NomeCategoria { get; private set; }

        public ICollection<CatalogoMateriais> Materiais { get; set; } = new List<CatalogoMateriais>();

        public CategoriaMateriais(string nomeCategoria)
        {
            NomeCategoria = nomeCategoria;
        }

        public void AdicionarNomeCategoria (string nomeCategoria)
        {
            NomeCategoria = nomeCategoria.Trim();
        }
    }
}
