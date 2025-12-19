using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyExpenses.Domain.Agregates.Categoria.Entitys;
using MyExpenses.Domain.Agregates.Pessoa.Entitys;
using MyExpenses.Domain.Agregates.Transacao.Entitys;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Infrastructure.Contexts
{
    public class PostgreDbContext : DbContext
    {   
        //MediatR usado para chamar eventos
        private readonly IMediator _mediator;

        [ActivatorUtilitiesConstructor]// Indica ao .NET para usar esse construtor quando estiver resolvendo a dependência via injeção de dependência.
        public PostgreDbContext( DbContextOptions<PostgreDbContext> options, IMediator mediator): base(options)
        {
            _mediator = mediator;
        }

        public PostgreDbContext(DbContextOptions<PostgreDbContext> options) : base(options)
        {
        }

        protected PostgreDbContext()
        {
        }

        //Entidades mapeadas pela ORM EfCore9
        public DbSet<Pessoas> pessoas { get; set; }
        public DbSet<Categorias> categorias { get; set; }
        public DbSet<Transacoes> transacoes { get; set; }

        //Configuração do SaveChances para disperar os eventos
        public override async Task<int> SaveChangesAsync( CancellationToken cancellationToken = default)
        {   
            //Lisat de eventos das entitys
            var domainEvents = ChangeTracker
                .Entries<EntityBase>()
                .SelectMany(e => e.Entity.DomainEvents)
                .ToList();

            var result = await base.SaveChangesAsync(cancellationToken);

            //Mapeando eventos e publicando    
            foreach (var domainEvent in domainEvents)
                await _mediator.Publish(domainEvent, cancellationToken);

            foreach (var entity in ChangeTracker.Entries<EntityBase>())
                entity.Entity.ClearDomainEvents();//Linpando lista de eventos

            return result;
        }

        //Fluent API para que o EfCore possa ler as Entitys
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pessoas>(entity =>
            {
                entity.HasKey(p => p.PessoaID);
                entity.Property(p => p.PessoaID).ValueGeneratedNever();
            });

            //Configurando EfCore para ler ValueObjects
            modelBuilder.Entity<Pessoas>().OwnsOne(p => p.Idade, idade =>
            {
                idade.Property(i => i.Value).HasColumnName("Idade_Value").HasMaxLength(3).IsRequired();
                idade.Property(i => i.Adulto).HasColumnName("Adulto").IsRequired();
                idade.Property(i => i.Classe).HasColumnName("Classe_Etaria").IsRequired();
            });

            //Configurando EfCore para ler ValueObjects
            modelBuilder.Entity<Pessoas>().OwnsOne(p => p.Nome, nome =>
            {
                nome.Property(n => n.Value).HasColumnName("Name_Value").HasMaxLength(50).IsRequired();
            });

            modelBuilder.Entity<Pessoas>(entity =>{
                entity.Property(p => p.Ativo).IsRequired();
            });

            modelBuilder.Entity<Categorias>(entity =>
            {
                entity.HasKey(c => c.CategoriaID);
                entity.Property(p => p.CategoriaID).ValueGeneratedNever();
            });

            //Configurando EfCore para ler ValueObjects
            modelBuilder.Entity<Categorias>().OwnsOne(c => c.Descricao, descricao =>
            {
                descricao.Property(d => d.Value).HasColumnName("Descricao_Value").HasMaxLength(500).IsRequired();

            });

            //Configurando EfCore para ler ValueObjects
            modelBuilder.Entity<Categorias>().OwnsOne(c => c.Finalidade, finalidade =>
            {
                finalidade.Property(f => f.Value).HasColumnName("Finalidade_Value").HasMaxLength(20).IsRequired();

            });

            //Configurando EfCore para ler ValueObjects
            modelBuilder.Entity<Transacoes>().OwnsOne(t => t.Descricao, descricao =>
            {
                descricao.Property(d => d.Value).HasColumnName("Descricao_Value").HasMaxLength(500).IsRequired();
            });

            //Configurando EfCore para ler ValueObjects
            modelBuilder.Entity<Transacoes>().OwnsOne(t => t.Tipo, tipo => {

                tipo.Property(t => t.Value).HasColumnName("Tipo_value").HasMaxLength(40).IsRequired();
            });

            //Configurando EfCore para ler ValueObjects
            modelBuilder.Entity<Transacoes>().OwnsOne(t => t.Valor, valor => {
                valor.Property(t => t.Value).HasMaxLength(9999999).IsRequired();
            });

            //Configurando EfCore para ler Relações entre Entitys
            modelBuilder.Entity<Transacoes>(entity =>
            {
                entity.HasKey(t => t.TransactionID);

                entity.HasOne(t => t.Categoria)
                      .WithMany() 
                      .HasForeignKey(t => t.CategoriaID)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.Pessoa)
                      .WithMany()
                      .HasForeignKey(t => t.PessoaID)
                      .OnDelete(DeleteBehavior.Restrict);
            });


        }

    }
}
