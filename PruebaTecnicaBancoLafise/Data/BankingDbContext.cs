using Microsoft.EntityFrameworkCore;
using PruebaTecnicaBancoLafise.Entities;

namespace PruebaTecnicaBancoLafise.Data;

public class BankingDbContext : DbContext
{
    public BankingDbContext(DbContextOptions<BankingDbContext> options) : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("clientes");


            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Identidad).HasColumnName("identidad").HasMaxLength(13).IsRequired();
            entity.Property(e => e.Nombre).HasColumnName("nombre").HasMaxLength(150).IsRequired();
            entity.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento").IsRequired();
            entity.Property(e => e.Genero).HasColumnName("genero").HasMaxLength(20).IsRequired();
            entity.Property(e => e.Ingresos).HasColumnName("ingresos").HasColumnType("TEXT").IsRequired();
            entity.Property(e => e.Estado).HasColumnName("estado").IsRequired();
            entity.Property(e => e.CreadoPor).HasColumnName("creado_por").HasMaxLength(100).IsRequired();
            entity.Property(e => e.ActualizadoPor).HasColumnName("actualizado_por").HasMaxLength(100);
            entity.Property(e => e.FechaCreacion).HasColumnName("fecha_creacion").IsRequired();
            entity.Property(e => e.FechaActualizacion).HasColumnName("fecha_actualizacion");

            entity.HasIndex(e => e.Identidad).IsUnique();
        });

        modelBuilder.Entity<Account>(entity =>
        {
            entity.ToTable("cuentas");


            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ClienteId).HasColumnName("cliente_id").IsRequired(); 
            entity.Property(e => e.NumeroCuenta).HasColumnName("numero_cuenta").HasMaxLength(30).IsRequired();
            entity.Property(e => e.Saldo).HasColumnName("saldo").HasColumnType("TEXT").IsRequired();
            entity.Property(e => e.Estado).HasColumnName("estado").IsRequired();
            entity.Property(e => e.CreadoPor).HasColumnName("creado_por").HasMaxLength(100).IsRequired();   
            entity.Property(e => e.ActualizadoPor).HasColumnName("actualizado_por").HasMaxLength(100);
            entity.Property(e => e.FechaCreacion).HasColumnName("fecha_creacion").IsRequired();
            entity.Property(e => e.FechaActualizacion).HasColumnName("fecha_actualizacion");

            entity.HasIndex(e => e.NumeroCuenta).IsUnique();    

            entity.HasOne(e => e.Cliente)
                .WithMany(c => c.Accounts)
                .HasForeignKey(e => e.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.ToTable("transacciones");


            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CuentaId).HasColumnName("cuenta_id").IsRequired();
            entity.Property(e => e.TipoTransaccion).HasColumnName("tipo_transaccion").HasMaxLength(20).IsRequired();
            entity.Property(e => e.Monto).HasColumnName("monto").HasColumnType("TEXT").IsRequired();    
            entity.Property(e => e.SaldoPosterior).HasColumnName("saldo_posterior").HasColumnType("TEXT").IsRequired();
            entity.Property(e => e.Estado).HasColumnName("estado").IsRequired();
            entity.Property(e => e.CreadoPor).HasColumnName("creado_por").HasMaxLength(100).IsRequired();       
            entity.Property(e => e.ActualizadoPor).HasColumnName("actualizado_por").HasMaxLength(100);
            entity.Property(e => e.FechaCreacion).HasColumnName("fecha_creacion").IsRequired();
            entity.Property(e => e.FechaActualizacion).HasColumnName("fecha_actualizacion");

            entity.HasOne(e => e.Cuenta)
                .WithMany(a => a.Transacciones)
                .HasForeignKey(e => e.CuentaId)     
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditInfo();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        ApplyAuditInfo();
        return base.SaveChanges();
    }

    private void ApplyAuditInfo()
    {
        var entries = ChangeTracker.Entries<AuditableEntity>();
        var utcNow = DateTime.UtcNow;

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.FechaCreacion = utcNow;
                entry.Entity.Estado = true;
                if (string.IsNullOrWhiteSpace(entry.Entity.CreadoPor))
                {
                    entry.Entity.CreadoPor = "system";  
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.FechaActualizacion = utcNow;       
                if (string.IsNullOrWhiteSpace(entry.Entity.ActualizadoPor))
                {
                    entry.Entity.ActualizadoPor = "system";
                }
            }
        }
    }
}
