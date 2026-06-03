using Microsoft.EntityFrameworkCore;
using Estacionamento.Models;

namespace Estacionamento.Data;


public class AppDbContext : DbContext
{
    
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}

        public DbSet<Usuario> Usuarios => Set<Usuario>();

    
    public DbSet<Vaga> Vagas => Set<Vaga>();

    
    public DbSet<Veiculo> Veiculos => Set<Veiculo>();

    
    public DbSet<Movimentacao> Movimentacoes => Set<Movimentacao>();

    
    
    protected override void OnModelCreating(ModelBuilder modelBuilder){


        modelBuilder.Entity<Usuario>(entity =>{

            
            entity.HasIndex(u => u.Login).IsUnique();

            
            entity.Property(u => u.Login).HasMaxLength(50).IsRequired();
            entity.Property(u => u.Senha).HasMaxLength(255).IsRequired();
            entity.Property(u => u.Nome).HasMaxLength(100).IsRequired();
            entity.Property(u => u.Email).HasMaxLength(100);
        });

        
        modelBuilder.Entity<Vaga>(entity =>{
            
            entity.HasKey(v => v.Id);

            
            entity.Property(v => v.Numero).HasMaxLength(10).IsRequired();
            entity.Property(v => v.Andar).IsRequired();
            entity.Property(v => v.Status).HasMaxLength(20).IsRequired();
            entity.Property(v => v.Observacao).HasMaxLength(255);

            
            entity.HasIndex(v => v.Numero).IsUnique();
        });

        
        modelBuilder.Entity<Veiculo>(entity =>{
            entity.HasKey(v => v.Id);

            
            entity.Property(v => v.Placa).HasMaxLength(8).IsRequired();
            entity.Property(v => v.Marca).HasMaxLength(50).IsRequired();
            entity.Property(v => v.Modelo).HasMaxLength(50).IsRequired();
            entity.Property(v => v.Cor).HasMaxLength(30).IsRequired();
            entity.Property(v => v.Proprietario).HasMaxLength(100).IsRequired();
            entity.Property(v => v.Email).HasMaxLength(100);
            entity.Property(v => v.Telefone).HasMaxLength(20);

            
            entity.HasIndex(v => v.Placa).IsUnique();
        });

        modelBuilder.Entity<Movimentacao>(entity =>{
            entity.HasKey(m => m.Id);

            
            entity.Property(m => m.Status).HasMaxLength(20).IsRequired();
            entity.Property(m => m.Observacoes).HasMaxLength(255);
            
            
            entity.Property(m => m.Valor).HasPrecision(18,2);

            
            entity.HasOne(m => m.Vaga)
                .WithMany(v => v.Movimentacoes)
                .HasForeignKey(m => m.VagaId)
                .OnDelete(DeleteBehavior.Restrict);

            
            entity.HasOne(m => m.Veiculo)
                .WithMany(v => v.Movimentacoes)
                .HasForeignKey(m => m.VeiculoId)
                .OnDelete(DeleteBehavior.Restrict);

            
        });
    }   
}