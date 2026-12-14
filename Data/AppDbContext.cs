using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TMSBilling.Controllers;
using TMSBilling.Models;
using TMSBilling.Models.Invoicing;
using TMSBilling.Services;

namespace TMSBilling.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<CustomerMain> CustomerMains { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerGroup> CustomerGroups { get; set; }
        public DbSet<Consignee> Consignees { get; set; }
        public DbSet<TruckSize> TruckSizes { get; set; }
        public DbSet<Origin> Origins { get; set; }
        public DbSet<Destination> Destinations { get; set; }
        public DbSet<FailureType> FailureTypes { get; set; }
        public DbSet<Failure> Failures { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<VendorTruck> VendorTrucks { get; set; }
        public DbSet<VendorTruckEmail> VendorTruckEmails { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<ServiceModa> ServiceModas { get; set; }
        public DbSet<ServiceType> ServiceTypes { get; set; }
        public DbSet<ChargeUom> ChargeUoms { get; set; }
        public DbSet<AreaGroup> AreaGroups { get; set; }
        public DbSet<PriceBuy> PriceBuys { get; set; }
        public DbSet<PriceSell> PriceSells { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<JobHeader> JobHeaders { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<JobPOD> JobPODs { get; set; }
        public DbSet<Config> Configs { get; set; }
        public DbSet<ProductTable> Products { get; set; }
        public DbSet<GeofenceTable> Geofences { get; set; }
        public DbSet<MCOrder> MCOrders { get; set; }
        public DbSet<MCFleetOrder> MCFleetOrders { get; set; }
        public DbSet<RouteType> RouteTypes { get; set; }
        public DbSet<RouteGroup> RouteGroups { get; set; }
        public DbSet<UserXCustomer> UserXCustomers { get; set; }
        public DbSet<KMOrder> KMOrders { get; set; }

        public DbSet<OrderSummaryViewModel> OrderSummaryView { get; set; }
        public DbSet<JobSummaryViewModel> JobSummaryView { get; set; }
        public DbSet<ConsigneeViewModel> ConsigneeView { get; set; }
        public DbSet<ConfirmOrderID> ConfirmOrderID { get; set; }
        public DbSet<JobOrder> JobOrder { get; set; }
        public DbSet<OrderForJob> OrderForJob { get; set; }
        public DbSet<OrderNotInJob> OrderNotInJob { get; set; }

        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Menu> Menus { get; set; }

        public DbSet<EmailSettings> EmailSettings { get; set; }
        public DbSet<EmailLog> EmailLogs { get; set; }

        public DbSet<Integration> Integrations { get; set; }
        public DbSet<IntegrationAttachment> IntegrationAttachments { get; set; }
        public DbSet<IntegrationConnection> IntegrationConnections { get; set; }
        public DbSet<IntegrationRecipient> IntegrationRecipients { get; set; }
        public DbSet<IntegrationHistory> IntegrationHistories { get; set; }

        public DbSet<MailReport> MailReports { get; set; }
        public DbSet<MailReportTemplate> MailReportTemplates { get; set; }
        public DbSet<MailReportSection> MailReportSections { get; set; }
        public DbSet<MailReportRecipient> MailReportRecipients { get; set; }
        public DbSet<MailReportLog> MailReportLogs { get; set; }

        // ── Excel Layout (baru) ──────────────────────────────────────────────
        public DbSet<MailReportExcelLayout> MailReportExcelLayouts { get; set; }
        public DbSet<MailReportExcelSheet> MailReportExcelSheets { get; set; }
        public DbSet<MailReportExcelSection> MailReportExcelSections { get; set; }

        public DbSet<MailReportSignature> MailReportSignatures { get; set; }

        public DbSet<ReportDefinition> ReportDefinitions { get; set; }
        public DbSet<ReportParam> ReportParams { get; set; }
        public DbSet<ReportPermission> ReportPermissions { get; set; }
        public DbSet<ReportRunLog> ReportRunLogs { get; set; }

        public DbSet<LeadTime> LeadTimes { get; set; }

        public DbSet<ProformaHeader> ProformaHeaders { get; set; }
        public DbSet<ProformaDetail> ProformaDetails { get; set; }

        public DbSet<MstHoliday> MstHolidays { get; set; }


        public DbSet<RouteTable> Routes { get; set; } = null!;

        public DbSet<RouteStopTable> RouteStops { get; set; } = null!;

        public DbSet<RouteCustomerAssignment> RouteCustomerAssignments { get; set; }
            = null!;

        public DbSet<RoutePlanHeader> RoutePlans { get; set; }
        public DbSet<RoutePlanStop> RoutePlanStops { get; set; }
        public DbSet<RoutePlanStopHistory> RoutePlanStopHistories { get; set; }

        public DbSet<PriceSellApproval> PriceSellApprovals { get; set; } = null!;

        public DbSet<PriceSellApprovalDetail> PriceSellApprovalDetails { get; set; } = null!;

        public DbSet<PriceSellAudit> PriceSellAudits { get; set; } = null!;

        public DbSet<PriceBuyApproval> PriceBuyApprovals => Set<PriceBuyApproval>();
        public DbSet<PriceBuyApprovalDetail> PriceBuyApprovalDetails => Set<PriceBuyApprovalDetail>();
        public DbSet<PriceBuyAudit> PriceBuyAudits => Set<PriceBuyAudit>();

        public DbSet<RoutePlanExternalHeaderSnapshot> RoutePlanExternalHeaders { get; set; }
        public DbSet<RoutePlanExternalPointSnapshot> RoutePlanExternalPoints { get; set; }


        public DbSet<InvoiceHeader> InvoiceHeaders => Set<InvoiceHeader>();
        public DbSet<InvoiceDetail> InvoiceDetails => Set<InvoiceDetail>();
        public DbSet<InvoiceSource> InvoiceSources => Set<InvoiceSource>();
        public DbSet<PaymentHeader> PaymentHeaders => Set<PaymentHeader>();
        public DbSet<PaymentAllocation> PaymentAllocations => Set<PaymentAllocation>();
        public DbSet<InvoiceNumberSequence> InvoiceNumberSequences => Set<InvoiceNumberSequence>();

        public DbSet<PaymentNumberSequence> PaymentNumberSequences => Set<PaymentNumberSequence>();


        protected void ConfigureIntegrationHub(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Integration>(e =>
            {
                e.HasIndex(x => x.EventKey);
                e.HasIndex(x => x.IsActive);
                e.HasIndex(x => new { x.EventKey, x.IsActive });
                e.Property(x => x.Timing).HasDefaultValue("realtime");
                e.Property(x => x.SourceType).HasDefaultValue("event");
                e.Property(x => x.EmailAttachmentMode).HasDefaultValue("inline");
            });

            modelBuilder.Entity<IntegrationConnection>(e =>
            {
                e.HasOne(x => x.Integration)
                    .WithOne(x => x.Connection)
                    .HasForeignKey<IntegrationConnection>(x => x.IntegrationId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<IntegrationRecipient>(e =>
            {
                e.HasOne(x => x.Integration)
                    .WithMany(x => x.Recipients)
                    .HasForeignKey(x => x.IntegrationId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(x => x.IntegrationId);
            });

            modelBuilder.Entity<IntegrationHistory>(e =>
            {
                e.HasOne(x => x.Integration)
                    .WithMany(x => x.Histories)
                    .HasForeignKey(x => x.IntegrationId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(x => new { x.IntegrationId, x.ExecutedAt });
                e.HasIndex(x => x.Status);
            });

            modelBuilder.Entity<IntegrationAttachment>(e =>
            {
                e.HasOne(x => x.Integration)
                    .WithMany(x => x.Attachments)
                    .HasForeignKey(x => x.IntegrationId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(x => new { x.IntegrationId, x.GroupFileKey, x.SheetOrder });
            });
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Existing configs (tidak diubah) ──────────────────────────────
            modelBuilder.Entity<Failure>()
                .HasOne(f => f.FailureType)
                .WithMany()
                .HasForeignKey(f => f.failure_type_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Role>()
                .HasOne(r => r.ParentRole)
                .WithMany(r => r.ChildRoles)
                .HasForeignKey(r => r.ParentRoleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RolePermission>()
                .HasIndex(rp => new { rp.RoleId, rp.PermissionId })
                .IsUnique();

            modelBuilder.Entity<UserRole>()
                .HasIndex(ur => new { ur.UserId, ur.RoleId })
                .IsUnique();

            modelBuilder.Entity<Menu>()
                .HasOne(m => m.Permission)
                .WithMany(p => p.Menus)
                .HasForeignKey(m => m.PermissionCode)
                .HasPrincipalKey(p => p.Code)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Permission>()
                .HasIndex(p => p.Code)
                .IsUnique();

            // Seeds (tidak diubah)
            modelBuilder.Entity<Permission>().HasData(
                new Permission { Id = 1, Code = "master_data", Name = "Master Data" },
                new Permission { Id = 2, Code = "user", Name = "User Management" },
                new Permission { Id = 3, Code = "customer", Name = "Customer" },
                new Permission { Id = 4, Code = "transaksi", Name = "Transaksi" },
                new Permission { Id = 5, Code = "invoice", Name = "Invoice" },
                new Permission { Id = 6, Code = "report", Name = "Report" },
                new Permission { Id = 7, Code = "settings", Name = "Settings" },
                new Permission { Id = 8, Code = "role_management", Name = "Role Management" }
            );

            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "SuperAdmin", Description = "Full access, hardcoded", ParentRoleId = null },
                new Role { Id = 2, Name = "Admin", Description = "Manage data & users", ParentRoleId = 3 },
                new Role { Id = 3, Name = "Operator", Description = "Input & process data", ParentRoleId = 4 },
                new Role { Id = 4, Name = "Viewer", Description = "Read only", ParentRoleId = null }
            );

            modelBuilder.Entity<RolePermission>().HasData(
                new RolePermission { Id = 1, RoleId = 4, PermissionId = 6 },
                new RolePermission { Id = 2, RoleId = 3, PermissionId = 4 },
                new RolePermission { Id = 3, RoleId = 3, PermissionId = 5 },
                new RolePermission { Id = 4, RoleId = 2, PermissionId = 1 },
                new RolePermission { Id = 5, RoleId = 2, PermissionId = 2 },
                new RolePermission { Id = 6, RoleId = 2, PermissionId = 3 },
                new RolePermission { Id = 7, RoleId = 2, PermissionId = 7 },
                new RolePermission { Id = 8, RoleId = 2, PermissionId = 8 }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu { Id = 1, Name = "Master Data", Url = null, Icon = "fa-database", ParentId = null, PermissionCode = "master_data", OrderIndex = 1 },
                new Menu { Id = 2, Name = "User", Url = "/User/Index", Icon = "fa-users", ParentId = 1, PermissionCode = "user", OrderIndex = 1 },
                new Menu { Id = 3, Name = "Customer", Url = "/Customer/Index", Icon = "fa-building", ParentId = 1, PermissionCode = "customer", OrderIndex = 2 },
                new Menu { Id = 4, Name = "Transaksi", Url = null, Icon = "fa-file-alt", ParentId = null, PermissionCode = "transaksi", OrderIndex = 2 },
                new Menu { Id = 5, Name = "Invoice", Url = "/Invoice/Index", Icon = "fa-receipt", ParentId = 4, PermissionCode = "invoice", OrderIndex = 1 },
                new Menu { Id = 6, Name = "Report", Url = "/Report/Index", Icon = "fa-chart-bar", ParentId = null, PermissionCode = "report", OrderIndex = 3 },
                new Menu { Id = 7, Name = "Settings", Url = null, Icon = "fa-cog", ParentId = null, PermissionCode = "settings", OrderIndex = 4 },
                new Menu { Id = 8, Name = "Roles", Url = "/Role/Index", Icon = "fa-shield-alt", ParentId = 7, PermissionCode = "role_management", OrderIndex = 1 },
                new Menu { Id = 9, Name = "Menus", Url = "/Menu/Index", Icon = "fa fa-bars", ParentId = 7, PermissionCode = null, OrderIndex = 2, IsActive = true },
                new Menu { Id = 11, Name = "Vendor Truck", Url = "/Vendor/Index", Icon = "fa-database", ParentId = 1, PermissionCode = null, OrderIndex = 4, IsActive = true },
                new Menu { Id = 12, Name = "Vendor Vechile", Url = "/VendorTruck/Index", Icon = "fa-database", ParentId = 1, PermissionCode = null, OrderIndex = 5, IsActive = true },
                new Menu { Id = 13, Name = "Driver", Url = "/Driver/Index", Icon = "fa-database", ParentId = 1, PermissionCode = null, OrderIndex = 6, IsActive = true },
                new Menu { Id = 14, Name = "Truck Size", Url = "/TruckSize/Index", Icon = "fa-database", ParentId = 1, PermissionCode = null, OrderIndex = 7, IsActive = true },
                new Menu { Id = 15, Name = "Origin Area", Url = "/Origin/Index", Icon = "fa-database", ParentId = 1, PermissionCode = null, OrderIndex = 8, IsActive = true },
                new Menu { Id = 16, Name = "Destination Area", Url = "/Destination/Index", Icon = "fa-database", ParentId = 1, PermissionCode = null, OrderIndex = 9, IsActive = true },
                new Menu { Id = 17, Name = "Warehouse", Url = "/Warehouse/Index", Icon = "fa-database", ParentId = 1, PermissionCode = null, OrderIndex = 10, IsActive = true },
                new Menu { Id = 18, Name = "Service Moda", Url = "/ServiceModa/Index", Icon = "fa-database", ParentId = 1, PermissionCode = null, OrderIndex = 11, IsActive = true },
                new Menu { Id = 19, Name = "Service Type", Url = "/ServiceType/Index", Icon = "fa-database", ParentId = 1, PermissionCode = null, OrderIndex = 12, IsActive = true },
                new Menu { Id = 20, Name = "Charge UoM", Url = "/ChargeUom/Index", Icon = "fa-database", ParentId = 1, PermissionCode = null, OrderIndex = 13, IsActive = true },
                new Menu { Id = 21, Name = "Area Group", Url = "/AreaGroup/Index", Icon = "fa-database", ParentId = 1, PermissionCode = null, OrderIndex = 14, IsActive = true },
                new Menu { Id = 22, Name = "Price Buy", Url = "/PriceBuy/Index", Icon = "fa-database", ParentId = 1, PermissionCode = null, OrderIndex = 15, IsActive = true },
                new Menu { Id = 23, Name = "Price Sell", Url = "/PriceSell/Index", Icon = "fa-database", ParentId = 1, PermissionCode = null, OrderIndex = 16, IsActive = true },
                new Menu { Id = 24, Name = "Product", Url = "/Product/Index", Icon = "fa-database", ParentId = 1, PermissionCode = null, OrderIndex = 17, IsActive = true },
                new Menu { Id = 30, Name = "Permissions", Url = "/Permission/Index", Icon = "fa fa-key", ParentId = 7, PermissionCode = null, OrderIndex = 3, IsActive = true }
            );

            modelBuilder.Entity<OrderSummaryViewModel>().HasNoKey().ToView(null);
            modelBuilder.Entity<JobSummaryViewModel>().HasNoKey().ToView(null);
            modelBuilder.Entity<ConsigneeViewModel>().HasNoKey().ToView(null);
            modelBuilder.Entity<ConfirmOrderID>().HasNoKey().ToView(null);
            modelBuilder.Entity<JobOrder>().HasNoKey().ToView(null);
            modelBuilder.Entity<OrderForJob>().HasNoKey().ToView(null);
            modelBuilder.Entity<OrderNotInJob>().HasNoKey().ToView(null);

            // ── Excel Layout (baru) ──────────────────────────────────────────
            //modelBuilder.Entity<MailReportExcelLayout>(e =>
            //{
            //    e.HasOne(x => x.Report)
            //        .WithOne()
            //        .HasForeignKey<MailReportExcelLayout>(x => x.report_id)
            //        .OnDelete(DeleteBehavior.Cascade);
            //    e.HasIndex(x => x.report_id).IsUnique();
            //});

            modelBuilder.Entity<MailReportExcelLayout>(e =>
            {
                //e.HasOne(x => x.Report)
                //    .WithMany()                          // ← ubah WithOne() jadi WithMany()
                //    .HasForeignKey(x => x.report_id)    // ← hapus generic type parameter
                //    .OnDelete(DeleteBehavior.Cascade);

                // Unique per report_id + owner_type
                // 1 report boleh punya 1 layout mailreport dan 1 layout reportbuilder
                e.HasIndex(x => new { x.report_id, x.owner_type }).IsUnique();
            });

            modelBuilder.Entity<MailReportExcelSheet>(e =>
            {
                e.HasOne(x => x.Layout)
                    .WithMany(x => x.Sheets)
                    .HasForeignKey(x => x.layout_id)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(x => x.layout_id);
            });

            modelBuilder.Entity<MailReportExcelSection>(e =>
            {
                e.HasOne(x => x.Sheet)
                    .WithMany(x => x.Sections)
                    .HasForeignKey(x => x.sheet_id)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(x => x.sheet_id);
            });

            modelBuilder.Entity<MailReportSignature>(e =>
            {
                e.HasOne(x => x.Layout)
                    .WithMany(x => x.Signatures)
                    .HasForeignKey(x => x.layout_id)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(x => x.layout_id);
            });


            modelBuilder.Entity<ReportDefinition>(e =>
            {
                e.HasIndex(x => x.report_code).IsUnique();
                e.HasIndex(x => x.category);
                e.HasIndex(x => x.is_active);
            });

            modelBuilder.Entity<ReportParam>(e =>
            {
                e.HasOne(x => x.Report)
                    .WithMany(x => x.Params)
                    .HasForeignKey(x => x.report_id)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(x => x.report_id);
            });

            modelBuilder.Entity<ReportPermission>(e =>
            {
                e.HasOne(x => x.Report)
                    .WithMany(x => x.Permissions)
                    .HasForeignKey(x => x.report_id)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(x => x.report_id);
                e.HasIndex(x => x.role_name);
            });

            modelBuilder.Entity<ReportRunLog>(e =>
            {
                e.HasOne(x => x.Report)
                    .WithMany()
                    .HasForeignKey(x => x.report_id)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(x => new { x.report_id, x.run_at });
                e.HasIndex(x => x.run_by);
            });


            modelBuilder.Entity<PriceSellApproval>()
                .HasIndex(x => x.RequestNo)
                .IsUnique();

            modelBuilder.Entity<PriceSellApproval>()
                .HasMany(x => x.Details)
                .WithOne(x => x.Approval)
                .HasForeignKey(x => x.ApprovalId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PriceSellApprovalDetail>()
                .HasIndex(x => x.PendingConflictKey)
                .IsUnique()
                .HasFilter("[PendingConflictKey] IS NOT NULL");

            modelBuilder.Entity<PriceSellApprovalDetail>()
                .HasIndex(x => x.ApprovalId);

            modelBuilder.Entity<PriceSellAudit>()
                .HasIndex(x => new { x.ApprovalId, x.PerformedAt });

            modelBuilder.Entity<PriceBuyApproval>()
                .HasIndex(x => x.RequestNo).IsUnique();
                        modelBuilder.Entity<PriceBuyApprovalDetail>()
                            .HasIndex(x => x.PendingConflictKey)
                            .IsUnique()
                            .HasFilter("[PendingConflictKey] IS NOT NULL");
            modelBuilder.Entity<PriceBuyApprovalDetail>()
                .HasOne(x => x.Approval)
                .WithMany(x => x.Details)
                .HasForeignKey(x => x.ApprovalId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<RoutePlanExternalHeaderSnapshot>().HasIndex(x => x.RoutePlanId).IsUnique();
            modelBuilder.Entity<RoutePlanExternalPointSnapshot>().HasIndex(x => x.RoutePlanStopId).IsUnique();
            modelBuilder.Entity<RoutePlanExternalPointSnapshot>().HasIndex(x => x.ExternalPointId);
            modelBuilder.Entity<RoutePlanExternalPointSnapshot>().HasOne(x => x.RoutePlanStop).WithOne(x => x.ExternalPoint).HasForeignKey<RoutePlanExternalPointSnapshot>(x => x.RoutePlanStopId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<RoutePlanExternalHeaderSnapshot>().HasOne(x => x.RoutePlan).WithOne(x => x.ExternalSnapshot).HasForeignKey<RoutePlanExternalHeaderSnapshot>(x => x.RoutePlanId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<InvoiceHeader>().ToTable("TRC_INVOICE_H");
            modelBuilder.Entity<InvoiceDetail>().ToTable("TRC_INVOICE_D");
            modelBuilder.Entity<InvoiceDetail>().HasOne(x => x.Invoice).WithMany(x => x.Details).HasForeignKey(x => x.InvoiceId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<InvoiceSource>().ToTable("TRC_INVOICE_SOURCE");
            modelBuilder.Entity<InvoiceSource>(entity =>
            {
                entity.ToTable("TRC_INVOICE_SOURCE");

                entity.HasOne(x => x.InvoiceDetail)
                    .WithMany(x => x.Sources)
                    .HasForeignKey(x => x.InvoiceDetailId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(x => new
                {
                    x.InvoiceType,
                    x.SourceType,
                    x.SourceKey
                })
                .IsUnique()
                .HasDatabaseName("UX_TRC_INVOICE_SOURCE_CLAIM");

                entity.Property(x => x.InvoiceType)
                    .HasMaxLength(2)
                    .IsRequired();

                entity.Property(x => x.SourceType)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(x => x.SourceKey)
                    .HasMaxLength(100)
                    .IsRequired();

                // Mencegah source yang sama diklaim lebih dari sekali
                entity.HasIndex(x => new
                {
                    x.InvoiceType,
                    x.SourceType,
                    x.SourceKey
                })
                .IsUnique()
                .HasFilter("[IsClaimed] = 1")
                .HasDatabaseName("UX_TRC_INVOICE_SOURCE_CLAIM");
            });
            modelBuilder.Entity<InvoiceSource>().HasOne(x => x.InvoiceDetail).WithMany(x => x.Sources).HasForeignKey(x => x.InvoiceDetailId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<PaymentHeader>().ToTable("TRC_PAYMENT_H");
            modelBuilder.Entity<PaymentAllocation>().ToTable("TRC_PAYMENT_ALLOCATION");
            modelBuilder.Entity<PaymentAllocation>().HasOne(x => x.Payment).WithMany(x => x.Allocations).HasForeignKey(x => x.PaymentId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<PaymentAllocation>().HasOne(x => x.Invoice).WithMany().HasForeignKey(x => x.InvoiceId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<InvoiceNumberSequence>().ToTable("TRC_INVOICE_SEQUENCE");

            modelBuilder.Entity<PaymentNumberSequence>(entity =>
            {
                entity.ToTable("TRC_PAYMENT_SEQUENCE");

                entity.HasKey(x => x.Id);

                entity.HasIndex(x => new
                {
                    x.InvoiceType,
                    x.InvoiceYear
                }).IsUnique();

                entity.Property(x => x.InvoiceType)
                    .HasMaxLength(2)
                    .IsRequired();
            });
        }
    }
}