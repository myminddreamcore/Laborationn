using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Laborationn.Models;

public partial class LaborationContext : DbContext
{
    public LaborationContext()
    {
    }

    public LaborationContext(DbContextOptions<LaborationContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Auditlog> Auditlogs { get; set; }

    public virtual DbSet<Batchsteplog> Batchsteplogs { get; set; }

    public virtual DbSet<Labresult> Labresults { get; set; }

    public virtual DbSet<Labtest> Labtests { get; set; }

    public virtual DbSet<Material> Materials { get; set; }

    public virtual DbSet<Materiallot> Materiallots { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Productionbatch> Productionbatches { get; set; }

    public virtual DbSet<Productionorder> Productionorders { get; set; }

    public virtual DbSet<Recipe> Recipes { get; set; }

    public virtual DbSet<Recipecomponent> Recipecomponents { get; set; }

    public virtual DbSet<Techcard> Techcards { get; set; }

    public virtual DbSet<Techcardstep> Techcardsteps { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseFirebird("User=sysdba;password=uksivt;Database=localhost/3050:/dtabases/Laboration.fdb;Dialect=3;Charset=UTF8;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Auditlog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("RDB$PRIMARY31");

            entity.ToTable("AUDITLOG");

            entity.HasIndex(e => e.UserId, "RDB$FOREIGN32");

            entity.HasIndex(e => e.Id, "RDB$PRIMARY31").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Action)
                .HasMaxLength(100)
                .HasColumnName("ACTION");
            entity.Property(e => e.EntityId).HasColumnName("ENTITY_ID");
            entity.Property(e => e.EntityType)
                .HasMaxLength(50)
                .HasColumnName("ENTITY_TYPE");
            entity.Property(e => e.EventTime).HasColumnName("EVENT_TIME");
            entity.Property(e => e.UserId).HasColumnName("USER_ID");

            entity.HasOne(d => d.User).WithMany(p => p.Auditlogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_77");
        });

        modelBuilder.Entity<Batchsteplog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("RDB$PRIMARY23");

            entity.ToTable("BATCHSTEPLOG");

            entity.HasIndex(e => e.BatchId, "RDB$FOREIGN24");

            entity.HasIndex(e => e.StepId, "RDB$FOREIGN25");

            entity.HasIndex(e => e.Id, "RDB$PRIMARY23").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ActualValue)
                .HasColumnType("DECIMAL(10,2)")
                .HasColumnName("ACTUAL_VALUE");
            entity.Property(e => e.BatchId).HasColumnName("BATCH_ID");
            entity.Property(e => e.DeviationComment)
                .HasMaxLength(500)
                .HasColumnName("DEVIATION_COMMENT");
            entity.Property(e => e.EndTime).HasColumnName("END_TIME");
            entity.Property(e => e.StartTime).HasColumnName("START_TIME");
            entity.Property(e => e.StepId).HasColumnName("STEP_ID");

            entity.HasOne(d => d.Batch).WithMany(p => p.Batchsteplogs)
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_60");

            entity.HasOne(d => d.Step).WithMany(p => p.Batchsteplogs)
                .HasForeignKey(d => d.StepId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_61");
        });

        modelBuilder.Entity<Labresult>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("RDB$PRIMARY29");

            entity.ToTable("LABRESULTS");

            entity.HasIndex(e => e.TestId, "RDB$FOREIGN30");

            entity.HasIndex(e => e.Id, "RDB$PRIMARY29").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ActualValue)
                .HasColumnType("DECIMAL(10,2)")
                .HasColumnName("ACTUAL_VALUE");
            entity.Property(e => e.IsPassed).HasColumnName("IS_PASSED");
            entity.Property(e => e.ParameterName)
                .HasMaxLength(50)
                .HasColumnName("PARAMETER_NAME");
            entity.Property(e => e.TestId).HasColumnName("TEST_ID");

            entity.HasOne(d => d.Test).WithMany(p => p.Labresults)
                .HasForeignKey(d => d.TestId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_72");
        });

        modelBuilder.Entity<Labtest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("RDB$PRIMARY26");

            entity.ToTable("LABTESTS");

            entity.HasIndex(e => e.LotId, "RDB$FOREIGN27");

            entity.HasIndex(e => e.OperatorId, "RDB$FOREIGN28");

            entity.HasIndex(e => e.Id, "RDB$PRIMARY26").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.LotId).HasColumnName("LOT_ID");
            entity.Property(e => e.OperatorId).HasColumnName("OPERATOR_ID");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasColumnName("STATUS");
            entity.Property(e => e.TestDate).HasColumnName("TEST_DATE");

            entity.HasOne(d => d.Lot).WithMany(p => p.Labtests)
                .HasForeignKey(d => d.LotId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_66");

            entity.HasOne(d => d.Operator).WithMany(p => p.Labtests)
                .HasForeignKey(d => d.OperatorId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_67");
        });

        modelBuilder.Entity<Material>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("RDB$PRIMARY5");

            entity.ToTable("MATERIALS");

            entity.HasIndex(e => e.Id, "RDB$PRIMARY5").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("NAME");
            entity.Property(e => e.Supplier)
                .HasMaxLength(100)
                .HasColumnName("SUPPLIER");
        });

        modelBuilder.Entity<Materiallot>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("RDB$PRIMARY6");

            entity.ToTable("MATERIALLOTS");

            entity.HasIndex(e => e.MaterialId, "RDB$FOREIGN7");

            entity.HasIndex(e => e.Id, "RDB$PRIMARY6").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.LotNumber)
                .HasMaxLength(50)
                .HasColumnName("LOT_NUMBER");
            entity.Property(e => e.MaterialId).HasColumnName("MATERIAL_ID");
            entity.Property(e => e.Quantity)
                .HasColumnType("DECIMAL(10,2)")
                .HasColumnName("QUANTITY");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasColumnName("STATUS");

            entity.HasOne(d => d.Material).WithMany(p => p.Materiallots)
                .HasForeignKey(d => d.MaterialId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_20");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("RDB$PRIMARY3");

            entity.ToTable("PRODUCTS");

            entity.HasIndex(e => e.Code, "RDB$4").IsUnique();

            entity.HasIndex(e => e.Id, "RDB$PRIMARY3").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasColumnName("CODE");
            entity.Property(e => e.Form)
                .HasMaxLength(50)
                .HasColumnName("FORM");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("NAME");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasColumnName("STATUS");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasColumnName("TYPE");
        });

        modelBuilder.Entity<Productionbatch>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("RDB$PRIMARY19");

            entity.ToTable("PRODUCTIONBATCHES");

            entity.HasIndex(e => e.OrderId, "RDB$FOREIGN20");

            entity.HasIndex(e => e.RecipeId, "RDB$FOREIGN21");

            entity.HasIndex(e => e.TechcardId, "RDB$FOREIGN22");

            entity.HasIndex(e => e.Id, "RDB$PRIMARY19").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.EndTime).HasColumnName("END_TIME");
            entity.Property(e => e.OrderId).HasColumnName("ORDER_ID");
            entity.Property(e => e.RecipeId).HasColumnName("RECIPE_ID");
            entity.Property(e => e.StartTime).HasColumnName("START_TIME");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasColumnName("STATUS");
            entity.Property(e => e.TechcardId).HasColumnName("TECHCARD_ID");

            entity.HasOne(d => d.Order).WithMany(p => p.Productionbatches)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_53");

            entity.HasOne(d => d.Recipe).WithMany(p => p.Productionbatches)
                .HasForeignKey(d => d.RecipeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_54");

            entity.HasOne(d => d.Techcard).WithMany(p => p.Productionbatches)
                .HasForeignKey(d => d.TechcardId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_55");
        });

        modelBuilder.Entity<Productionorder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("RDB$PRIMARY17");

            entity.ToTable("PRODUCTIONORDERS");

            entity.HasIndex(e => e.ProductId, "RDB$FOREIGN18");

            entity.HasIndex(e => e.Id, "RDB$PRIMARY17").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.PlannedDate)
                .HasColumnType("DATE")
                .HasColumnName("PLANNED_DATE");
            entity.Property(e => e.ProductId).HasColumnName("PRODUCT_ID");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasColumnName("STATUS");

            entity.HasOne(d => d.Product).WithMany(p => p.Productionorders)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_47");
        });

        modelBuilder.Entity<Recipe>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("RDB$PRIMARY8");

            entity.ToTable("RECIPES");

            entity.HasIndex(e => e.ProductId, "RDB$FOREIGN9");

            entity.HasIndex(e => e.Id, "RDB$PRIMARY8").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ProductId).HasColumnName("PRODUCT_ID");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasColumnName("STATUS");
            entity.Property(e => e.Version).HasColumnName("VERSION");

            entity.HasOne(d => d.Product).WithMany(p => p.Recipes)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_25");
        });

        modelBuilder.Entity<Recipecomponent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("RDB$PRIMARY10");

            entity.ToTable("RECIPECOMPONENTS");

            entity.HasIndex(e => e.RecipeId, "RDB$FOREIGN11");

            entity.HasIndex(e => e.MaterialId, "RDB$FOREIGN12");

            entity.HasIndex(e => e.Id, "RDB$PRIMARY10").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.LoadOrder).HasColumnName("LOAD_ORDER");
            entity.Property(e => e.MaterialId).HasColumnName("MATERIAL_ID");
            entity.Property(e => e.Percentage)
                .HasColumnType("DECIMAL(5,2)")
                .HasColumnName("PERCENTAGE");
            entity.Property(e => e.RecipeId).HasColumnName("RECIPE_ID");

            entity.HasOne(d => d.Material).WithMany(p => p.Recipecomponents)
                .HasForeignKey(d => d.MaterialId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_32");

            entity.HasOne(d => d.Recipe).WithMany(p => p.Recipecomponents)
                .HasForeignKey(d => d.RecipeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_31");
        });

        modelBuilder.Entity<Techcard>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("RDB$PRIMARY13");

            entity.ToTable("TECHCARDS");

            entity.HasIndex(e => e.ProductId, "RDB$FOREIGN14");

            entity.HasIndex(e => e.Id, "RDB$PRIMARY13").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ProductId).HasColumnName("PRODUCT_ID");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasColumnName("STATUS");
            entity.Property(e => e.Version).HasColumnName("VERSION");

            entity.HasOne(d => d.Product).WithMany(p => p.Techcards)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_37");
        });

        modelBuilder.Entity<Techcardstep>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("RDB$PRIMARY15");

            entity.ToTable("TECHCARDSTEPS");

            entity.HasIndex(e => e.TechcardId, "RDB$FOREIGN16");

            entity.HasIndex(e => e.Id, "RDB$PRIMARY15").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Instruction)
                .HasMaxLength(1000)
                .HasColumnName("INSTRUCTION");
            entity.Property(e => e.MaxValue)
                .HasColumnType("DECIMAL(10,2)")
                .HasColumnName("MAX_VALUE");
            entity.Property(e => e.MinValue)
                .HasColumnType("DECIMAL(10,2)")
                .HasColumnName("MIN_VALUE");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("NAME");
            entity.Property(e => e.ParameterName)
                .HasMaxLength(50)
                .HasColumnName("PARAMETER_NAME");
            entity.Property(e => e.ParameterUnit)
                .HasMaxLength(20)
                .HasColumnName("PARAMETER_UNIT");
            entity.Property(e => e.StepOrder).HasColumnName("STEP_ORDER");
            entity.Property(e => e.TechcardId).HasColumnName("TECHCARD_ID");

            entity.HasOne(d => d.Techcard).WithMany(p => p.Techcardsteps)
                .HasForeignKey(d => d.TechcardId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_43");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("RDB$PRIMARY1");

            entity.ToTable("USERS");

            entity.HasIndex(e => e.Login, "RDB$2").IsUnique();

            entity.HasIndex(e => e.Id, "RDB$PRIMARY1").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Department)
                .HasMaxLength(100)
                .HasColumnName("DEPARTMENT");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .HasColumnName("FULL_NAME");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .HasColumnName("LOGIN");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("PASSWORD_HASH");
            entity.Property(e => e.Role)
                .HasMaxLength(30)
                .HasColumnName("ROLE");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
