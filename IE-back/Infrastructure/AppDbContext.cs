using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class AppDbContext : DbContext
    {
        public DbSet<AgendaVisitas> AgendaVisitas { get; set; }
        public DbSet<CatalogoMateriais> CatalogoMateriais { get; set; }
        public DbSet<CatalogoServicos> CatalogoServicos { get; set; }
        public DbSet<CategoriaMateriais> CategoriaMateriais { get; set; }
        public DbSet<Clientes> Clientes { get; set; }
        public DbSet<EnderecosClientes> EnderecosClientes { get; set; }
        public DbSet<FaturamentoParcelas> FaturamentoParcelas { get; set; }
        public DbSet<NiveisDificuldade> NiveisDificuldades { get; set; }
        public DbSet<OrcamentoCustosAdicionais> OrcamentoCustosAdicionais { get; set; }
        public DbSet <OrcamentoFaturamento> OrcamentoFaturamento { get; set; }
        public DbSet<OrcamentoMateriais> OrcamentoMateriais { get; set; }
        public DbSet<Orcamentos> Orcamentos { get; set; }
        public DbSet<OrcamentoServicos> OrcamentoServicos { get; set; }
        public DbSet<RegrasDeslocamento> RegrasDeslocamento { get; set; }
        public DbSet<Usuarios> Usuarios { get; set; }
        public DbSet<ResetSenhaCodigos> ResetSenhaCodigos { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            // 1. Mapear o nome exato da tabela no banco
            modelBuilder.Entity<NiveisDificuldade>().ToTable("niveis_dificuldade");
            modelBuilder.Entity<CatalogoServicos>().ToTable("catalogo_servicos");
            modelBuilder.Entity<CategoriaMateriais>().ToTable("categorias_materiais");
            modelBuilder.Entity<CatalogoMateriais>().ToTable("catalogo_materiais");
            modelBuilder.Entity<Clientes>().ToTable("clientes");
            modelBuilder.Entity<EnderecosClientes>().ToTable("enderecos_clientes");
            modelBuilder.Entity<RegrasDeslocamento>().ToTable("regras_deslocamento");
            modelBuilder.Entity<Orcamentos>().ToTable("orcamentos");
            modelBuilder.Entity<OrcamentoServicos>().ToTable("orcamento_servicos");
            modelBuilder.Entity<OrcamentoMateriais>().ToTable("orcamento_materiais");
            modelBuilder.Entity<OrcamentoCustosAdicionais>().ToTable("orcamento_custos_adicionais");
            modelBuilder.Entity<OrcamentoFaturamento>().ToTable("orcamento_faturamento");
            modelBuilder.Entity<FaturamentoParcelas>().ToTable("faturamento_parcelas");
            modelBuilder.Entity<AgendaVisitas>().ToTable("agenda_visitas");
            modelBuilder.Entity<Usuarios>().ToTable("usuarios");
            modelBuilder.Entity<ResetSenhaCodigos>().ToTable("reset_senha_codigos");

            // 2. Definir chave primária (se o nome não seguir o padrão Id)
            modelBuilder.Entity<NiveisDificuldade>().HasKey(nd => nd.IdDificuldade);
            modelBuilder.Entity<CatalogoServicos>().HasKey(cs => cs.IdServico);
            modelBuilder.Entity<CategoriaMateriais>().HasKey(cm => cm.IdCategoria);
            modelBuilder.Entity<CatalogoMateriais>().HasKey(cm => cm.IdMaterial);
            modelBuilder.Entity<Clientes>().HasKey(c => c.IdCliente);
            modelBuilder.Entity<EnderecosClientes>().HasKey(ec => ec.IdEndereco);
            modelBuilder.Entity<RegrasDeslocamento>().HasKey(rd => rd.IdRegra);
            modelBuilder.Entity<Orcamentos>().HasKey(o => o.IdOrcamento);
            modelBuilder.Entity<OrcamentoServicos>().HasKey(os => os.IdItemServico);
            modelBuilder.Entity<OrcamentoMateriais>().HasKey(om => om.IdItemMaterial);
            modelBuilder.Entity<OrcamentoCustosAdicionais>().HasKey(oca => oca.IdCusto);
            modelBuilder.Entity<OrcamentoFaturamento>().HasKey(of => of.IdFaturamento);
            modelBuilder.Entity<FaturamentoParcelas>().HasKey(fp => fp.IdParcela);
            modelBuilder.Entity<AgendaVisitas>().HasKey(av => av.IdVisita);
            modelBuilder.Entity<Usuarios>().HasKey(u => u.IdUsuario);
            modelBuilder.Entity<ResetSenhaCodigos>().HasKey(rs => rs.IdReset);




            // 3. Configurar relacionamento (Foreign Key e Cascade Delete)
            modelBuilder.Entity<CatalogoServicos>()
                .HasOne(cs => cs.NivelDificuldade)
                .WithMany(nd => nd.Servicos)
                .HasForeignKey(cs => cs.IdDificuldade)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CatalogoMateriais>()
                .HasOne(cm => cm.Categoria)
                .WithMany(c => c.Materiais)
                .HasForeignKey(cm => cm.IdCategoria)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EnderecosClientes>()
                .HasOne(e => e.Cliente)
                .WithMany(c => c.Enderecos)
                .HasForeignKey(e => e.IdCliente)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Orcamentos>()
                .HasOne(o => o.Cliente)
                .WithMany(c => c.Orcamentos)
                .HasForeignKey(o => o.IdCliente)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrcamentoServicos>()
                .HasOne(os => os.Orcamento)
                .WithMany(o => o.Servicos)
                .HasForeignKey(os => os.IdOrcamento)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrcamentoServicos>()
                .HasOne(os => os.Servico)
                .WithMany(cs => cs.OrcamentoServicos)
                .HasForeignKey(os => os.IdServico)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrcamentoMateriais>()
                .HasOne(om => om.Orcamento)
                .WithMany(o => o.Materiais)
                .HasForeignKey(om => om.IdOrcamento)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<OrcamentoMateriais>()
                .HasOne(om => om.Material)
                .WithMany(cm => cm.OrcamentoMateriais)
                .HasForeignKey(om => om.IdMaterial)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrcamentoMateriais>()
                .HasOne(om => om.ItemServico)
                .WithMany(os => os.Materiais)
                .HasForeignKey(om => om.IdItemServico)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrcamentoCustosAdicionais>()
                .HasOne(oca => oca.Orcamento)
                .WithMany(o => o.CustosAdicionais)
                .HasForeignKey(oca => oca.IdOrcamento)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrcamentoFaturamento>()
                .HasOne(of => of.Orcamento)
                .WithMany(o => o.Faturamento)
                .HasForeignKey(of => of.IdOrcamento)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FaturamentoParcelas>()
                .HasOne(fp => fp.Faturamento)
                .WithMany(f => f.Parcelas)
                .HasForeignKey(fp => fp.IdFaturamento)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AgendaVisitas>()
                .HasOne(av => av.Orcamento)
                .WithMany(o => o.AgendaVisitas)
                .HasForeignKey(av => av.IdOrcamento)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<AgendaVisitas>()
                .HasOne(av => av.Enderecos)
                .WithMany(e => e.AgendaVisitas)
                .HasForeignKey(av => av.IdEndereco)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AgendaVisitas>()
                .HasOne(av => av.Cliente)
                .WithMany(c => c.AgendaVisitas)
                .HasForeignKey(av => av.IdCliente)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Orcamentos>()
               .HasOne(o => o.EnderecosClientes)
               .WithMany(e => e.Orcamentos) 
               .HasForeignKey(o => o.IdEndereco)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrcamentoCustosAdicionais>()
               .HasOne(oca => oca.RegrasDeslocamento)
               .WithMany(rd => rd.CustosAdicionais)
               .HasForeignKey(oca => oca.IdDeslocamento)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ResetSenhaCodigos>()
                .HasOne(r => r.Usuario)
                .WithMany()
                .HasForeignKey(r => r.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            // 4. CONVERSÕES
            modelBuilder.Entity<CatalogoMateriais>()
                .Property(cm => cm.UnidadeMedida)
                .HasConversion<string>();

            modelBuilder.Entity<Clientes>()
                .Property(c => c.OrigemContato)
                .HasConversion<string>();

            modelBuilder.Entity<FaturamentoParcelas>()
                .Property(fp => fp.StatusPagamento)
                .HasConversion<string>();

            modelBuilder.Entity<OrcamentoFaturamento>()
                .Property(of => of.TipoCobranca)
                .HasConversion<string>();

            modelBuilder.Entity<OrcamentoFaturamento>()
                .Property(of => of.MetodoPagamento)
                .HasConversion<string>();

            modelBuilder.Entity<OrcamentoFaturamento>()
                .Property(of => of.StatusFaturamento)
                .HasConversion<string>();

            modelBuilder.Entity<AgendaVisitas>()
                .Property(av => av.TipoVisita)
                .HasConversion<string>();

            modelBuilder.Entity<NiveisDificuldade>()
                .Property(nd => nd.NomeNivel)
                .HasConversion<string>();

            modelBuilder.Entity<Orcamentos>()
                .Property(o => o.StatusOrcamento)
                .HasConversion<string>();
        }
    }
}
