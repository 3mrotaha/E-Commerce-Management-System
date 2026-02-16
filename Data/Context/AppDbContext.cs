using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Configuration;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore.Diagnostics;
using MiniShop.Context.Interceptors;
using MiniShop.Context;
using Data.Context.Configurations;
using Data.DTOs;

namespace Data.Context
{
    public class AppDbContext : DbContext
    {
        //private readonly string _connectionString;
        //private readonly StreamWriter _logStream = new StreamWriter("efcore_log.txt", append: false);

        // create log factory to be used by the DbContext
        public static readonly ILoggerFactory AppContextLoggerFactory = LoggerFactory.Create(
            builder =>
            {
                builder.AddConsole();
            });
        
        /// <summary>
        /// making shared entities, that will exist in the db and can select and update it
        /// without having to have a specific class to it.
        /// 
        /// we create a db set of type dectionary<string, object> to easy map the value with its column name
        /// 
        /// </summary>
        public DbSet<Dictionary<string, object>> Receipts => Set<Dictionary<string, object>>("Receipt");
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductReview> ProductReviews { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Cart> Carts { get; set; }

        public DbSet<ShippingCost> ShippingCosts { get; set; }

        //public AppDbContext(string connectionString)
        //{
        //    _connectionString = connectionString;
        //}
        public AppDbContext()
        {
            this.SavingChanges += OnSavingChanges;
            this.ChangeTracker.Tracked += OnTracked;
        }

        public AppDbContext(DbContextOptions<AppDbContext> options)
                                                : base(options)
        {
            this.SavingChanges += OnSavingChanges;
            this.ChangeTracker.Tracked += OnTracked;
        }

        private void OnSavingChanges(object? sender, SavingChangesEventArgs e)
        {
            Debug.WriteLine("[APP][CONTEXT] Saving changes to the database...");
        }

        private void OnTracked(object? sender, Microsoft.EntityFrameworkCore.ChangeTracking.EntityTrackedEventArgs e)
        {
            Debug.WriteLine($"[APP][CONTEXT] Entity of type {e.Entry.Entity.GetType().Name} is being tracked. IsNew: {e.FromQuery}");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(System.Configuration.ConfigurationManager.ConnectionStrings["MiniShopDBString"].ConnectionString)
                .UseLazyLoadingProxies(true)
                .AddInterceptors(new SoftDeleteInterceptor());
            #region Using Simple Logging (LogTo) with Console, Debug Window, File and assigning LogLevel and EventsId (Core & Relational)
                //.LogTo(Console.WriteLine); // simple logging to console
                //.LogTo(msg => Debug.WriteLine(msg));
                //.LogTo(_logStream.WriteLine, new[] {CoreEventId.ContextInitialized, 
                //                                    CoreEventId.ContextDisposed,
                //                                    CoreEventId.QueryCompilationStarting,
                //                                    CoreEventId.SaveChangesStarting,
                //                                    CoreEventId.SaveChangesCompleted,
                //                                    CoreEventId.SaveChangesFailed,
                //                                    CoreEventId.SaveChangesCanceled,
                //                                    RelationalEventId.CommandExecuting,
                //                                    RelationalEventId.CommandExecuted,
                //                                    RelationalEventId.CommandError,
                //                                    RelationalEventId.ConnectionOpened, // ing
                //                                    RelationalEventId.ConnectionClosed, // ing
                //                                    RelationalEventId.MultipleCollectionIncludeWarning
                //                                    }, LogLevel.Trace)
                //.LogTo(_logStream.WriteLine, new[] {DbLoggerCategory.Database.Command.Name}, LogLevel.Trace)
                //.LogTo(_logStream.WriteLine, new[] { DbLoggerCategory.Database.Name }, LogLevel.Trace)
                //.LogTo(Console.WriteLine, (eventId, logLevel) => { // CUSTOM FILTER
                //    return logLevel >= LogLevel.Information
                //   || eventId == RelationalEventId.ConnectionOpened
                //   || eventId == RelationalEventId.ConnectionClosed;
                //})
                // .ConfigureWarnings(b => b.Log(
                //     (RelationalEventId.ConnectionClosed, LogLevel.Information),
                //     (RelationalEventId.ConnectionOpened, LogLevel.Information)))
                //.ConfigureWarnings(b => b.Ignore(
                //     RelationalEventId.CommandError,
                //     RelationalEventId.CommandExecuting))
                //.ConfigureWarnings(b => b.Throw(
                //     RelationalEventId.MultipleCollectionIncludeWarning)) 
                //.LogTo(_logStream.WriteLine, LogLevel.Information, DbContextLoggerOptions.LocalTime | DbContextLoggerOptions.SingleLine)
            #endregion
            #region Using Logger Factory and Configuring Warnings
                //.UseLoggerFactory(AppContextLoggerFactory) // using the created log factory
                //.ConfigureWarnings(b =>
                //{
                //    b.Log((RelationalEventId.ConnectionClosed, LogLevel.Information),
                //        (RelationalEventId.ConnectionOpened, LogLevel.Information));

                //    b.Throw(RelationalEventId.MultipleCollectionIncludeWarning);

                //    b.Ignore(RelationalEventId.CommandExecuting);
                //})
            #endregion
            #region Enabling Sensitive data and Detialed Errors

                //.EnableSensitiveDataLogging()
                //.EnableDetailedErrors(); // to log the parameter values along with the commands 
            #endregion
        }

        public override void Dispose()
        {
            this.SavingChanges -= OnSavingChanges;
            this.ChangeTracker.Tracked -= OnTracked;
            base.Dispose();
            //_logStream.Dispose();
        }

        public override async ValueTask DisposeAsync()
        {
            await base.DisposeAsync();
            //await _logStream.DisposeAsync();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            /// ---------------------------------------------------
            /// having a default schema is great than adding schema for
            /// all entities.
            /// only enities that won't follow the Inventory schema will
            /// need you to add the schema name when you define the table 
            /// in ToTable method
            /// ---------------------------------------------------
            modelBuilder.HasDefaultSchema("Inventory");            

            /// ---------------------------------------------------
            /// configuring entities
            /// ---------------------------------------------------
            new ProductEntityTypeConfiguration().Configure(modelBuilder.Entity<Product>());
            new ProductReviewEntityTypeConfiguration().Configure(modelBuilder.Entity<ProductReview>());
            new CategoryEntityTypeConfiguration().Configure(modelBuilder.Entity<Category>());
            new OrderEntityTypeConfiguration().Configure(modelBuilder.Entity<Order>());
            new OrderItemEntityTypeConfiguration().Configure(modelBuilder.Entity<OrderItem>());
            new PaymentMethodEntityTypeConfiguration().Configure(modelBuilder.Entity<PaymentMethod>());
            new CreditCardPaymentMethodEntityTypeConfiguration().Configure(modelBuilder.Entity<CreditCardPayment>());
            new PayPalPaymentMethodEntityTypeConfiguration().Configure(modelBuilder.Entity<PayPalPayment>());
            new AccountEntityTypeConfiguration().Configure(modelBuilder.Entity<Account>());
            new CustomerEntityTypeConfiguration().Configure(modelBuilder.Entity<Customer>());
            new AdminEntityTypeConfiguration().Configure(modelBuilder.Entity<Admin>());
            new InvoiceEntityTypeConfiguration().Configure(modelBuilder.Entity<Invoice>());
            new CartEntityTypeConfiguration().Configure(modelBuilder.Entity<Cart>());
            new CartItemEntityTypeConfiguration().Configure(modelBuilder.Entity<CartItem>());
            new PaymentEntityTypeConfiguration().Configure(modelBuilder.Entity<Payment>());
            new ShippingCostEntityTypeConfiguration().Configure(modelBuilder.Entity<ShippingCost>());

            /// ---------------------------------------------------
            /// defining the structure of the shared entity.
            /// ---------------------------------------------------
            modelBuilder.SharedTypeEntity<Dictionary<string, object>>(
                "Receipt", receiptBuilder =>
                {
                    receiptBuilder.ToTable("Reciepts", schema: "Sales");
                    receiptBuilder.Property<int>("ReceiptId");
                    receiptBuilder.Property<int>("PaymentId");
                    receiptBuilder.Property<DateTime>("ReceiptDate")
                        .HasColumnType("datetime2")
                        .IsRequired();

                    receiptBuilder.HasKey("ReceiptId");

                    receiptBuilder.HasOne<Payment>()
                    .WithMany()
                    .HasForeignKey("PaymentId")
                    .OnDelete(DeleteBehavior.Cascade); // delete reciepts if payments deleted
                }
            );

            /// ---------------------------------------------------
            /// table valued function mapping
            /// it's mapped as a keyless entity (has no key)
            /// and has the function name defined in ToFunction method
            /// the function should exist in the database before using it
            /// ---------------------------------------------------
            modelBuilder.Entity<TopSellingProducts>(eb =>
            {
                eb.HasNoKey()
                  .ToFunction("tvf_GetTopSellingProducts");

                eb.Property(v => v.ProductID).HasColumnName("ID");
                eb.Property(v => v.ProductName).HasColumnName("Name");
                eb.Property(v => v.TotalQuantitySold).HasColumnName("TotalSold");

            });

            /// ---------------------------------------------------
            /// samething for views
            /// ---------------------------------------------------
            modelBuilder.Entity<ProductSales>(eb =>
            {
                eb.HasNoKey()
                .ToView("vw_GetProductSales");

                eb.Property(v => v.ProductID).HasColumnName("ID");
                eb.Property(v => v.ProductName).HasColumnName("Name");
                eb.Property(v => v.TotalQuantitySold).HasColumnName("TotalSold")
                        .HasColumnType("int");
            });

            modelBuilder.Entity<OrderCreated>(eb =>
            {
                eb.HasNoKey()
                    .ToView(null);

                eb.Property(sp => sp.OrderId)
                .HasColumnName("OrderID");
            });

            modelBuilder.Entity<NumberOfRowsAffected>(eb =>
            {
                eb.HasNoKey()
                    .ToView(null);

                eb.Property(sp => sp.Count)
                .HasColumnName("Count");
            });

            modelBuilder.Entity<storedProcedureReturnedMessage>(eb =>
            {
                eb.HasNoKey()
                    .ToView(null);
                eb.Property(sp => sp.Message)
                .HasColumnName("StatusMessage");
            });

            /// ---------------------------------------------------
            /// User-defined function mapping
            /// ---------------------------------------------------
            modelBuilder.HasDbFunction(typeof(AppDbContext).GetMethod(nameof(GetProductAverageRating), [typeof(int)]))
                .HasName("ufn_GetProductAverageRating");
           
            /// ---------------------------------------------------
            /// When you override OnModelCreating(ModelBuilder) in your AppDbContext class, you're replacing the default behavior. However, the base DbContext class may have its own model configuration logic that needs to execute. By calling base.OnModelCreating(modelBuilder), you ensure:
            ///  1.Any configurations from the base class are applied - This is important if DbContext has default conventions or behaviors
            ///  2.	Future compatibility - If future versions of EF Core add base configurations, your code will automatically include them
            ///  3.	Best practice adherence - It's a defensive programming practice to maintain the inheritance chain
            /// ---------------------------------------------------         
            base.OnModelCreating(modelBuilder);
        }

        public int GetProductAverageRating(int productId) =>
            throw new NotSupportedException($"This method can only be used in LINQ to Entities queries.");
    }
}
