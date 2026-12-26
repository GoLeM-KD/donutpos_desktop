using System;
using System.Collections.Generic;
using DonutPos.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace DonutPos.Infrastructure.Data;

public partial class PosDbContext : DbContext
{
    public PosDbContext(DbContextOptions<PosDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CategoryMst> CategoryMsts { get; set; }

    public virtual DbSet<CusCreditDtl> CusCreditDtls { get; set; }

    public virtual DbSet<CusCreditTrn> CusCreditTrns { get; set; }

    public virtual DbSet<CustomerMst> CustomerMsts { get; set; }

    public virtual DbSet<GoodReceiveDtl> GoodReceiveDtls { get; set; }

    public virtual DbSet<GoodReceiveHdr> GoodReceiveHdrs { get; set; }

    public virtual DbSet<InvoiceDtl> InvoiceDtls { get; set; }

    public virtual DbSet<InvoiceHdr> InvoiceHdrs { get; set; }

    public virtual DbSet<ItemMst> ItemMsts { get; set; }

    public virtual DbSet<ServerLoginDtl> ServerLoginDtls { get; set; }

    public virtual DbSet<SupCreditDtl> SupCreditDtls { get; set; }

    public virtual DbSet<SupCreditTrn> SupCreditTrns { get; set; }

    public virtual DbSet<SupplierMst> SupplierMsts { get; set; }

    public virtual DbSet<UserMst> UserMsts { get; set; }

    public virtual DbSet<X> Xes { get; set; }

    public virtual DbSet<XCategoryMst> XCategoryMsts { get; set; }

    public virtual DbSet<XCusCreditDtl> XCusCreditDtls { get; set; }

    public virtual DbSet<XCusCreditTrn> XCusCreditTrns { get; set; }

    public virtual DbSet<XCustomerMst> XCustomerMsts { get; set; }

    public virtual DbSet<XGoodReceiveDtl> XGoodReceiveDtls { get; set; }

    public virtual DbSet<XGoodReceiveHdr> XGoodReceiveHdrs { get; set; }

    public virtual DbSet<XInvoiceDtl> XInvoiceDtls { get; set; }

    public virtual DbSet<XInvoiceHdr> XInvoiceHdrs { get; set; }

    public virtual DbSet<XItemMst> XItemMsts { get; set; }

    public virtual DbSet<XSupCreditDtl> XSupCreditDtls { get; set; }

    public virtual DbSet<XSupCreditTrn> XSupCreditTrns { get; set; }

    public virtual DbSet<XSupplierMst> XSupplierMsts { get; set; }

    public virtual DbSet<XUserMst> XUserMsts { get; set; }

    public virtual DbSet<Z> Zs { get; set; }

    public virtual DbSet<ZRepoDailyProfit> ZRepoDailyProfits { get; set; }

    public virtual DbSet<ZRepoDailySummary> ZRepoDailySummaries { get; set; }

    public virtual DbSet<ZRepoProfitSummary> ZRepoProfitSummaries { get; set; }

    public virtual DbSet<ZRepoSalesOfAnItem> ZRepoSalesOfAnItems { get; set; }

    public virtual DbSet<ZRepoSalesOfItem> ZRepoSalesOfItems { get; set; }

    public virtual DbSet<ZTempItem> ZTempItems { get; set; }

    public DbSet<CompanyLoginStatus> CompanyLoginStatuses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("SQL_Latin1_General_CP1_CI_AS");

        modelBuilder.Entity<CompanyLoginStatus>().HasNoKey();

        modelBuilder.Entity<CategoryMst>(entity =>
        {
            entity.HasKey(e => e.CateId).HasName("PK__CATEGORY__A88B4DC494E7244D");

            entity.ToTable("CATEGORY_MST");

            entity.Property(e => e.CateId)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("cateID");
            entity.Property(e => e.CateDesc)
                .HasDefaultValue("No Description")
                .HasColumnType("text")
                .HasColumnName("cateDesc");
            entity.Property(e => e.CateName)
                .HasMaxLength(255)
                .HasColumnName("cateName");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("createdAT");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("createdBY");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
        });

        modelBuilder.Entity<CusCreditDtl>(entity =>
        {
            entity.HasKey(e => new { e.CreditId, e.InvId }).HasName("PK__CUS_CRED__1AA9C5E175A83E80");

            entity.ToTable("CUS_CREDIT_DTL");

            entity.Property(e => e.CreditId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("creditID");
            entity.Property(e => e.InvId)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("invID");
            entity.Property(e => e.BalanceAmount)
                .HasColumnType("money")
                .HasColumnName("balanceAmount");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("createdAT");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("createdBY");
            entity.Property(e => e.TotalAmount)
                .HasColumnType("money")
                .HasColumnName("totalAmount");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("updatedAT");
        });

        modelBuilder.Entity<CusCreditTrn>(entity =>
        {
            entity.HasKey(e => e.SettleId).HasName("PK__CUS_CRED__258A3642E20C22E7");

            entity.ToTable("CUS_CREDIT_TRN");

            entity.Property(e => e.SettleId)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("settleID");
            entity.Property(e => e.CreditId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("creditID");
            entity.Property(e => e.PaidAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("paidAT");
            entity.Property(e => e.PaidBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("paidBY");
            entity.Property(e => e.PayType)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("CS")
                .HasColumnName("payType");
            entity.Property(e => e.SettleAmount)
                .HasColumnType("money")
                .HasColumnName("settleAmount");
        });

        modelBuilder.Entity<CustomerMst>(entity =>
        {
            entity.HasKey(e => e.CusId).HasName("PK__CUSTOMER__BA9897D3B8B2E655");

            entity.ToTable("CUSTOMER_MST");

            entity.Property(e => e.CusId)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("cusID");
            entity.Property(e => e.AddressLine01)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("addressLine01");
            entity.Property(e => e.AddressLine02)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("addressLine02");
            entity.Property(e => e.AddressLine03)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("addressLine03");
            entity.Property(e => e.ContactNo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("contactNO");
            entity.Property(e => e.CusName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("cusName");
            entity.Property(e => e.Email)
                .HasColumnType("text")
                .HasColumnName("email");
        });

        modelBuilder.Entity<GoodReceiveDtl>(entity =>
        {
            entity.HasKey(e => new { e.GrnId, e.ItemId }).HasName("PK__GOOD_REC__AB033E1CA30FC5DE");

            entity.ToTable("GOOD_RECEIVE_DTL");

            entity.Property(e => e.GrnId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("grnID");
            entity.Property(e => e.ItemId)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("itemID");
            entity.Property(e => e.PricePerUnit)
                .HasColumnType("money")
                .HasColumnName("pricePerUnit");
            entity.Property(e => e.Qty)
                .HasColumnType("decimal(12, 3)")
                .HasColumnName("qty");
            entity.Property(e => e.TotalPrice)
                .HasComputedColumnSql("(CONVERT([money],[qty]*[pricePerUnit]))", false)
                .HasColumnType("money")
                .HasColumnName("totalPrice");
        });

        modelBuilder.Entity<GoodReceiveHdr>(entity =>
        {
            entity.HasKey(e => e.GrnId).HasName("PK__GOOD_REC__1E692C9828EC9FDD");

            entity.ToTable("GOOD_RECEIVE_HDR");

            entity.Property(e => e.GrnId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("grnID");
            entity.Property(e => e.Balance)
                .HasColumnType("money")
                .HasColumnName("balance");
            entity.Property(e => e.GrnDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("grnDate");
            entity.Property(e => e.ItemCount).HasColumnName("itemCount");
            entity.Property(e => e.PayType)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("CS")
                .HasColumnName("payType");
            entity.Property(e => e.PlacedBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("placedBY");
            entity.Property(e => e.Ref)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ref");
            entity.Property(e => e.SupId)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("supID");
            entity.Property(e => e.TotalAmount)
                .HasColumnType("money")
                .HasColumnName("totalAmount");
            entity.Property(e => e.TotalPaid)
                .HasColumnType("money")
                .HasColumnName("totalPaid");
        });

        modelBuilder.Entity<InvoiceDtl>(entity =>
        {
            entity.HasKey(e => new { e.InvId, e.ItemId }).HasName("PK__INVOICE___A55847A45A38F7F9");

            entity.ToTable("INVOICE_DTL");

            entity.Property(e => e.InvId)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("invID");
            entity.Property(e => e.ItemId)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("itemID");
            entity.Property(e => e.CostPerUnit)
                .HasColumnType("money")
                .HasColumnName("costPerUnit");
            entity.Property(e => e.Qty)
                .HasColumnType("decimal(12, 3)")
                .HasColumnName("qty");
            entity.Property(e => e.TotalAmount)
                .HasComputedColumnSql("(CONVERT([money],[qty]*[unitPrice]))", false)
                .HasColumnType("money")
                .HasColumnName("totalAmount");
            entity.Property(e => e.UnitPrice)
                .HasColumnType("money")
                .HasColumnName("unitPrice");
        });

        modelBuilder.Entity<InvoiceHdr>(entity =>
        {
            entity.HasKey(e => e.InvId).HasName("PK__INVOICE___103255206FEE0647");

            entity.ToTable("INVOICE_HDR");

            entity.Property(e => e.InvId)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("invID");
            entity.Property(e => e.BalanceAmount)
                .HasColumnType("money")
                .HasColumnName("balanceAmount");
            entity.Property(e => e.CusId)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("cusID");
            entity.Property(e => e.Disount)
                .HasDefaultValue(0.00m)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("disount");
            entity.Property(e => e.ItemCount).HasColumnName("itemCount");
            entity.Property(e => e.PayType)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("CS")
                .HasColumnName("payType");
            entity.Property(e => e.PlacedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("placedAT");
            entity.Property(e => e.PlacedBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("placedBY");
            entity.Property(e => e.Ref)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ref");
            entity.Property(e => e.TotalAmount)
                .HasColumnType("money")
                .HasColumnName("totalAmount");
            entity.Property(e => e.TotalPaid)
                .HasColumnType("money")
                .HasColumnName("totalPaid");
        });

        modelBuilder.Entity<ItemMst>(entity =>
        {
            entity.HasKey(e => e.ItemId).HasName("PK__ITEM_MST__56A1284AE2E33EA1");

            entity.ToTable("ITEM_MST");

            entity.Property(e => e.ItemId)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("itemID");
            entity.Property(e => e.ActiveStatus)
                .HasDefaultValue(true)
                .HasColumnName("activeStatus");
            entity.Property(e => e.Barcode)
                .HasMaxLength(255)
                .HasDefaultValue("")
                .HasColumnName("barcode");
            entity.Property(e => e.BuyPrice)
                .HasColumnType("money")
                .HasColumnName("buyPrice");
            entity.Property(e => e.CateId)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasDefaultValue("CAT00000")
                .HasColumnName("cateID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("createdAT");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("createdBY");
            entity.Property(e => e.IsWeighted).HasColumnName("isWeighted");
            entity.Property(e => e.ItemName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("itemName");
            entity.Property(e => e.Qty)
                .HasColumnType("decimal(12, 3)")
                .HasColumnName("qty");
            entity.Property(e => e.SellPrice)
                .HasColumnType("money")
                .HasColumnName("sellPrice");
            entity.Property(e => e.SinName)
                .HasMaxLength(255)
                .HasColumnName("sinName");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("updatedAT");
        });

        modelBuilder.Entity<ServerLoginDtl>(entity =>
        {
            entity.HasKey(e => e.Jwt);

            entity.ToTable("SERVER_LOGIN_DTL");

            entity.Property(e => e.Jwt)
                .HasMaxLength(2048)
                .HasColumnName("jwt");
            entity.Property(e => e.Address)
                .HasDefaultValue("No-Address")
                .HasColumnType("text")
                .HasColumnName("address");
            entity.Property(e => e.BusinessName)
                .HasDefaultValue("No Name")
                .HasColumnType("text")
                .HasColumnName("businessName");
            entity.Property(e => e.ContactNo)
                .HasDefaultValue("No-contact")
                .HasColumnType("text")
                .HasColumnName("contactNO");
            entity.Property(e => e.ExpireAt)
                .HasPrecision(3)
                .HasColumnName("expireAT");
        });

        modelBuilder.Entity<SupCreditDtl>(entity =>
        {
            entity.HasKey(e => new { e.CreditId, e.GrnId }).HasName("PK__SUP_CRED__9A4C727A03BEA79F");

            entity.ToTable("SUP_CREDIT_DTL");

            entity.Property(e => e.CreditId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("creditID");
            entity.Property(e => e.GrnId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("grnID");
            entity.Property(e => e.BalanceAmount)
                .HasColumnType("money")
                .HasColumnName("balanceAmount");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("createdAT");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("createdBY");
            entity.Property(e => e.TotalAmount)
                .HasColumnType("money")
                .HasColumnName("totalAmount");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("updatedAT");
        });

        modelBuilder.Entity<SupCreditTrn>(entity =>
        {
            entity.HasKey(e => e.SettleId).HasName("PK__SUP_CRED__258A36422EA8318B");

            entity.ToTable("SUP_CREDIT_TRN");

            entity.Property(e => e.SettleId)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("settleID");
            entity.Property(e => e.CreditId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("creditID");
            entity.Property(e => e.PaidAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("paidAT");
            entity.Property(e => e.PaidBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("paidBY");
            entity.Property(e => e.PayType)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("CS")
                .HasColumnName("payType");
            entity.Property(e => e.SettleAmount)
                .HasColumnType("money")
                .HasColumnName("settleAmount");
        });

        modelBuilder.Entity<SupplierMst>(entity =>
        {
            entity.HasKey(e => e.SupId).HasName("PK__SUPPLIER__B4F22192ED2332AD");

            entity.ToTable("SUPPLIER_MST");

            entity.Property(e => e.SupId)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("supID");
            entity.Property(e => e.ContactNo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("contactNO");
            entity.Property(e => e.SupAddress)
                .HasColumnType("text")
                .HasColumnName("supAddress");
            entity.Property(e => e.SupName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("supName");
        });

        modelBuilder.Entity<UserMst>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__USER_MST__CB9A1CDFF57997CB");

            entity.ToTable("USER_MST");

            entity.HasIndex(e => e.Username, "UQ__USER_MST__F3DBC57284B817FC").IsUnique();

            entity.Property(e => e.UserId)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("userID");
            entity.Property(e => e.ActiveStatus)
                .HasDefaultValue(true)
                .HasColumnName("activeStatus");
            entity.Property(e => e.AddCus).HasColumnName("addCus");
            entity.Property(e => e.AddItem).HasColumnName("addItem");
            entity.Property(e => e.AddSup).HasColumnName("addSup");
            entity.Property(e => e.ChangeItem).HasColumnName("changeItem");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("createdAT");
            entity.Property(e => e.Grn).HasColumnName("grn");
            entity.Property(e => e.HandleUsers).HasColumnName("handleUsers");
            entity.Property(e => e.Invo).HasColumnName("invo");
            entity.Property(e => e.IsLogged).HasColumnName("isLogged");
            entity.Property(e => e.Password)
                .HasColumnType("text")
                .HasColumnName("password");
            entity.Property(e => e.SettleCredits).HasColumnName("settleCredits");
            entity.Property(e => e.UpdateAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("updateAT");
            entity.Property(e => e.Username)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("username");
            entity.Property(e => e.ViewRepo).HasColumnName("viewRepo");
        });

        modelBuilder.Entity<X>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("X________________________________________");

            entity.Property(e => e.Id).HasColumnName("id");
        });

        modelBuilder.Entity<XCategoryMst>(entity =>
        {
            entity.HasKey(e => e.CateId).HasName("PK__X_CATEGO__A88B4DC4B6D1C60A");

            entity.ToTable("X_CATEGORY_MST");

            entity.Property(e => e.CateId)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("cateID");
            entity.Property(e => e.CateDesc)
                .HasDefaultValue("No Description")
                .HasColumnType("text")
                .HasColumnName("cateDesc");
            entity.Property(e => e.CateName)
                .HasMaxLength(255)
                .HasColumnName("cateName");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("createdAT");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("createdBY");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
        });

        modelBuilder.Entity<XCusCreditDtl>(entity =>
        {
            entity.HasKey(e => new { e.CreditId, e.InvId }).HasName("PK__X_CUS_CR__1AA9C5E1AFCB0222");

            entity.ToTable("X_CUS_CREDIT_DTL");

            entity.Property(e => e.CreditId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("creditID");
            entity.Property(e => e.InvId)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("invID");
            entity.Property(e => e.BalanceAmount)
                .HasColumnType("money")
                .HasColumnName("balanceAmount");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("createdAT");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("createdBY");
            entity.Property(e => e.TotalAmount)
                .HasColumnType("money")
                .HasColumnName("totalAmount");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("updatedAT");
        });

        modelBuilder.Entity<XCusCreditTrn>(entity =>
        {
            entity.HasKey(e => e.SettleId).HasName("PK__X_CUS_CR__258A3642EC3D9454");

            entity.ToTable("X_CUS_CREDIT_TRN");

            entity.Property(e => e.SettleId)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("settleID");
            entity.Property(e => e.CreditId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("creditID");
            entity.Property(e => e.PaidAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("paidAT");
            entity.Property(e => e.PaidBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("paidBY");
            entity.Property(e => e.PayType)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("CS")
                .HasColumnName("payType");
            entity.Property(e => e.SettleAmount)
                .HasColumnType("money")
                .HasColumnName("settleAmount");
        });

        modelBuilder.Entity<XCustomerMst>(entity =>
        {
            entity.HasKey(e => e.CusId).HasName("PK__X_CUSTOM__BA9897D35B9B5C2A");

            entity.ToTable("X_CUSTOMER_MST");

            entity.Property(e => e.CusId)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("cusID");
            entity.Property(e => e.AddressLine01)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("addressLine01");
            entity.Property(e => e.AddressLine02)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("addressLine02");
            entity.Property(e => e.AddressLine03)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("addressLine03");
            entity.Property(e => e.ContactNo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("contactNO");
            entity.Property(e => e.CusName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("cusName");
            entity.Property(e => e.Email)
                .HasColumnType("text")
                .HasColumnName("email");
        });

        modelBuilder.Entity<XGoodReceiveDtl>(entity =>
        {
            entity.HasKey(e => new { e.GrnId, e.ItemId }).HasName("PK__X_GOOD_R__AB033E1C15FB9EAD");

            entity.ToTable("X_GOOD_RECEIVE_DTL");

            entity.Property(e => e.GrnId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("grnID");
            entity.Property(e => e.ItemId)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("itemID");
            entity.Property(e => e.PricePerUnit)
                .HasColumnType("money")
                .HasColumnName("pricePerUnit");
            entity.Property(e => e.Qty).HasColumnName("qty");
            entity.Property(e => e.TotalPrice)
                .HasComputedColumnSql("([qty]*[pricePerUnit])", true)
                .HasColumnType("money")
                .HasColumnName("totalPrice");
        });

        modelBuilder.Entity<XGoodReceiveHdr>(entity =>
        {
            entity.HasKey(e => e.GrnId).HasName("PK__X_GOOD_R__1E692C989B0D1EAB");

            entity.ToTable("X_GOOD_RECEIVE_HDR");

            entity.Property(e => e.GrnId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("grnID");
            entity.Property(e => e.Balance)
                .HasColumnType("money")
                .HasColumnName("balance");
            entity.Property(e => e.GrnDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("grnDate");
            entity.Property(e => e.ItemCount).HasColumnName("itemCount");
            entity.Property(e => e.PayType)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("CS")
                .HasColumnName("payType");
            entity.Property(e => e.PlacedBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("placedBY");
            entity.Property(e => e.Ref)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ref");
            entity.Property(e => e.SupId)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("supID");
            entity.Property(e => e.TotalAmount)
                .HasColumnType("money")
                .HasColumnName("totalAmount");
            entity.Property(e => e.TotalPaid)
                .HasColumnType("money")
                .HasColumnName("totalPaid");
        });

        modelBuilder.Entity<XInvoiceDtl>(entity =>
        {
            entity.HasKey(e => new { e.InvId, e.ItemId }).HasName("PK__X_INVOIC__A55847A49A432A55");

            entity.ToTable("X_INVOICE_DTL");

            entity.Property(e => e.InvId)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("invID");
            entity.Property(e => e.ItemId)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("itemID");
            entity.Property(e => e.CostPerUnit)
                .HasColumnType("money")
                .HasColumnName("costPerUnit");
            entity.Property(e => e.Qty)
                .HasColumnType("decimal(12, 3)")
                .HasColumnName("qty");
            entity.Property(e => e.TotalAmount)
                .HasComputedColumnSql("(CONVERT([money],[unitPrice]*[qty]))", true)
                .HasColumnType("money")
                .HasColumnName("totalAmount");
            entity.Property(e => e.UnitPrice)
                .HasColumnType("money")
                .HasColumnName("unitPrice");
        });

        modelBuilder.Entity<XInvoiceHdr>(entity =>
        {
            entity.HasKey(e => e.InvId).HasName("PK__X_INVOIC__10325520C91A9923");

            entity.ToTable("X_INVOICE_HDR");

            entity.Property(e => e.InvId)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("invID");
            entity.Property(e => e.BalanceAmount)
                .HasColumnType("money")
                .HasColumnName("balanceAmount");
            entity.Property(e => e.CusId)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("cusID");
            entity.Property(e => e.Disount)
                .HasDefaultValue(0.00m)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("disount");
            entity.Property(e => e.ItemCount).HasColumnName("itemCount");
            entity.Property(e => e.PayType)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("CS")
                .HasColumnName("payType");
            entity.Property(e => e.PlacedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("placedAT");
            entity.Property(e => e.PlacedBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("placedBY");
            entity.Property(e => e.Ref)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ref");
            entity.Property(e => e.TotalAmount)
                .HasColumnType("money")
                .HasColumnName("totalAmount");
            entity.Property(e => e.TotalPaid)
                .HasColumnType("money")
                .HasColumnName("totalPaid");
        });

        modelBuilder.Entity<XItemMst>(entity =>
        {
            entity.HasKey(e => e.ItemId).HasName("PK__X_ITEM_M__56A1284AFEE90D41");

            entity.ToTable("X_ITEM_MST");

            entity.Property(e => e.ItemId)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("itemID");
            entity.Property(e => e.ActiveStatus)
                .HasDefaultValue(true)
                .HasColumnName("activeStatus");
            entity.Property(e => e.Barcode)
                .HasMaxLength(255)
                .HasDefaultValue("")
                .HasColumnName("barcode");
            entity.Property(e => e.BuyPrice)
                .HasColumnType("money")
                .HasColumnName("buyPrice");
            entity.Property(e => e.CateId)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasDefaultValue("CAT00000")
                .HasColumnName("cateID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("createdAT");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("createdBY");
            entity.Property(e => e.IsWeighted).HasColumnName("isWeighted");
            entity.Property(e => e.ItemName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("itemName");
            entity.Property(e => e.Qty)
                .HasColumnType("decimal(12, 3)")
                .HasColumnName("qty");
            entity.Property(e => e.SellPrice)
                .HasColumnType("money")
                .HasColumnName("sellPrice");
            entity.Property(e => e.SinName)
                .HasMaxLength(255)
                .HasColumnName("sinName");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("updatedAT");
        });

        modelBuilder.Entity<XSupCreditDtl>(entity =>
        {
            entity.HasKey(e => new { e.CreditId, e.GrnId }).HasName("PK__X_SUP_CR__9A4C727AE94997B6");

            entity.ToTable("X_SUP_CREDIT_DTL");

            entity.Property(e => e.CreditId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("creditID");
            entity.Property(e => e.GrnId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("grnID");
            entity.Property(e => e.BalanceAmount)
                .HasColumnType("money")
                .HasColumnName("balanceAmount");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("createdAT");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("createdBY");
            entity.Property(e => e.TotalAmount)
                .HasColumnType("money")
                .HasColumnName("totalAmount");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("updatedAT");
        });

        modelBuilder.Entity<XSupCreditTrn>(entity =>
        {
            entity.HasKey(e => e.SettleId).HasName("PK__X_SUP_CR__258A3642CB0576B4");

            entity.ToTable("X_SUP_CREDIT_TRN");

            entity.Property(e => e.SettleId)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("settleID");
            entity.Property(e => e.CreditId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("creditID");
            entity.Property(e => e.PaidAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("paidAT");
            entity.Property(e => e.PaidBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("paidBY");
            entity.Property(e => e.PayType)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("CS")
                .HasColumnName("payType");
            entity.Property(e => e.SettleAmount)
                .HasColumnType("money")
                .HasColumnName("settleAmount");
        });

        modelBuilder.Entity<XSupplierMst>(entity =>
        {
            entity.HasKey(e => e.SupId).HasName("PK__X_SUPPLI__B4F221924C490890");

            entity.ToTable("X_SUPPLIER_MST");

            entity.Property(e => e.SupId)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("supID");
            entity.Property(e => e.ContactNo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("contactNO");
            entity.Property(e => e.SupAddress)
                .HasColumnType("text")
                .HasColumnName("supAddress");
            entity.Property(e => e.SupName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("supName");
        });

        modelBuilder.Entity<XUserMst>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__X_USER_M__CB9A1CDF4287A71F");

            entity.ToTable("X_USER_MST");

            entity.HasIndex(e => e.Username, "UQ__X_USER_M__F3DBC572DD1E3867").IsUnique();

            entity.Property(e => e.UserId)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("userID");
            entity.Property(e => e.ActiveStatus)
                .HasDefaultValue(true)
                .HasColumnName("activeStatus");
            entity.Property(e => e.AddCus).HasColumnName("addCus");
            entity.Property(e => e.AddItem).HasColumnName("addItem");
            entity.Property(e => e.AddSup).HasColumnName("addSup");
            entity.Property(e => e.ChangeItem).HasColumnName("changeItem");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("createdAT");
            entity.Property(e => e.Grn).HasColumnName("grn");
            entity.Property(e => e.HandleUsers).HasColumnName("handleUsers");
            entity.Property(e => e.Invo).HasColumnName("invo");
            entity.Property(e => e.IsLogged).HasColumnName("isLogged");
            entity.Property(e => e.Password)
                .HasColumnType("text")
                .HasColumnName("password");
            entity.Property(e => e.SettleCredits).HasColumnName("settleCredits");
            entity.Property(e => e.UpdateAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("updateAT");
            entity.Property(e => e.Username)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("username");
            entity.Property(e => e.ViewRepos).HasColumnName("viewRepos");
        });

        modelBuilder.Entity<Z>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Z________________________________________");

            entity.Property(e => e.Id).HasColumnName("id");
        });

        modelBuilder.Entity<ZRepoDailyProfit>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Z_REPO_DAILY_PROFIT");

            entity.Property(e => e.CashSales)
                .HasColumnType("money")
                .HasColumnName("cashSales");
            entity.Property(e => e.CostOfItems)
                .HasColumnType("money")
                .HasColumnName("costOfItems");
            entity.Property(e => e.CreditSales)
                .HasColumnType("money")
                .HasColumnName("creditSales");
            entity.Property(e => e.Profit)
                .HasComputedColumnSql("([totalSales]-[costOfItems])", true)
                .HasColumnType("money")
                .HasColumnName("profit");
            entity.Property(e => e.TotalSales)
                .HasColumnType("money")
                .HasColumnName("totalSales");
        });

        modelBuilder.Entity<ZRepoDailySummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Z_REPO_DAILY_SUMMARY");

            entity.Property(e => e.CashGrn)
                .HasColumnType("money")
                .HasColumnName("cashGrn");
            entity.Property(e => e.CashGrnCount).HasColumnName("cashGrnCount");
            entity.Property(e => e.CashSales)
                .HasColumnType("money")
                .HasColumnName("cashSales");
            entity.Property(e => e.CashSalesCount).HasColumnName("cashSalesCount");
            entity.Property(e => e.CreditGrn)
                .HasColumnType("money")
                .HasColumnName("creditGrn");
            entity.Property(e => e.CreditGrnCount).HasColumnName("creditGrnCount");
            entity.Property(e => e.CreditSales)
                .HasColumnType("money")
                .HasColumnName("creditSales");
            entity.Property(e => e.CreditSalesCount).HasColumnName("creditSalesCount");
            entity.Property(e => e.TotalCusCredSettle)
                .HasColumnType("money")
                .HasColumnName("totalCusCredSettle");
            entity.Property(e => e.TotalCusCredSettleCount).HasColumnName("totalCusCredSettleCount");
            entity.Property(e => e.TotalGrns)
                .HasColumnType("money")
                .HasColumnName("totalGrns");
            entity.Property(e => e.TotalGrnsCount).HasColumnName("totalGrnsCount");
            entity.Property(e => e.TotalSales)
                .HasColumnType("money")
                .HasColumnName("totalSales");
            entity.Property(e => e.TotalSalesCount).HasColumnName("totalSalesCount");
            entity.Property(e => e.TotalSupCredSettle)
                .HasColumnType("money")
                .HasColumnName("totalSupCredSettle");
            entity.Property(e => e.TotalSupCredSettleCount).HasColumnName("totalSupCredSettleCount");
        });

        modelBuilder.Entity<ZRepoProfitSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Z_REPO_PROFIT_SUMMARY");

            entity.Property(e => e.CashSales)
                .HasColumnType("money")
                .HasColumnName("cashSales");
            entity.Property(e => e.CostOfItems)
                .HasColumnType("money")
                .HasColumnName("costOfItems");
            entity.Property(e => e.CreditSales)
                .HasColumnType("money")
                .HasColumnName("creditSales");
            entity.Property(e => e.Profit)
                .HasComputedColumnSql("([totalSales]-[costOfItems])", true)
                .HasColumnType("money")
                .HasColumnName("profit");
            entity.Property(e => e.TotalSales)
                .HasColumnType("money")
                .HasColumnName("totalSales");
        });

        modelBuilder.Entity<ZRepoSalesOfAnItem>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Z_REPO_SALES_OF_AN_ITEM");

            entity.Property(e => e.Qty).HasColumnName("qty");
            entity.Property(e => e.ShopAddress)
                .HasColumnType("text")
                .HasColumnName("shopAddress");
            entity.Property(e => e.ShopName)
                .HasColumnType("text")
                .HasColumnName("shopName");
        });

        modelBuilder.Entity<ZRepoSalesOfItem>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Z_REPO_SALES_OF_ITEMS");

            entity.Property(e => e.ItemCode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("itemCode");
            entity.Property(e => e.ItemName)
                .HasColumnType("text")
                .HasColumnName("itemName");
            entity.Property(e => e.Qty).HasColumnName("qty");
            entity.Property(e => e.TotalAmount)
                .HasColumnType("money")
                .HasColumnName("totalAmount");
        });

        modelBuilder.Entity<ZTempItem>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Z_TEMP_ITEM");

            entity.Property(e => e.Column1)
                .HasMaxLength(50)
                .HasColumnName("column1");
            entity.Property(e => e.Column10).HasColumnName("column10");
            entity.Property(e => e.Column11)
                .HasMaxLength(50)
                .HasColumnName("column11");
            entity.Property(e => e.Column12)
                .HasMaxLength(50)
                .HasColumnName("column12");
            entity.Property(e => e.Column13).HasColumnName("column13");
            entity.Property(e => e.Column2)
                .HasMaxLength(50)
                .HasColumnName("column2");
            entity.Property(e => e.Column3)
                .HasMaxLength(50)
                .HasColumnName("column3");
            entity.Property(e => e.Column4).HasColumnName("column4");
            entity.Property(e => e.Column5).HasColumnName("column5");
            entity.Property(e => e.Column6).HasColumnName("column6");
            entity.Property(e => e.Column7)
                .HasMaxLength(50)
                .HasColumnName("column7");
            entity.Property(e => e.Column8)
                .HasMaxLength(50)
                .HasColumnName("column8");
            entity.Property(e => e.Column9)
                .HasMaxLength(50)
                .HasColumnName("column9");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
