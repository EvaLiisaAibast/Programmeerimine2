using System;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        ICustomerRepository Customers { get; }
        IAddressRepository Addresses { get; }
        IShoppingCartRepository ShoppingCarts { get; }
        ICartItemRepository CartItems { get; }
        IWishlistRepository Wishlists { get; }
        IWishlistItemRepository WishlistItems { get; }
        IReviewRepository Reviews { get; }
        IReviewResponseRepository ReviewResponses { get; }
        IReviewImageRepository ReviewImages { get; }
        ISupportTicketRepository SupportTickets { get; }
        ITicketMessageRepository TicketMessages { get; }
        INotificationRepository Notifications { get; }
        ICustomerGroupRepository CustomerGroups { get; }
        ICategoryRepository Categories { get; }
        IBrandRepository Brands { get; }
        IProductRepository Products { get; }
        IProductImageRepository ProductImages { get; }
        IProductVideoRepository ProductVideos { get; }
        IProductOptionRepository ProductOptions { get; }
        IOptionValueRepository OptionValues { get; }
        IProductVariantRepository ProductVariants { get; }
        IVariantOptionRepository VariantOptions { get; }
        IPriceHistoryRepository PriceHistories { get; }
        ICampaignRepository Campaigns { get; }
        ICampaignProductRepository CampaignProducts { get; }
        ICouponRepository Coupons { get; }
        IWarehouseRepository Warehouses { get; }
        IStockLevelRepository StockLevels { get; }
        IStockMovementRepository StockMovements { get; }
        IWarehouseTransferRepository WarehouseTransfers { get; }
        IWarehouseTransferLineRepository WarehouseTransferLines { get; }
        IOrderRepository Orders { get; }
        IOrderLineRepository OrderLines { get; }
        IOrderStatusHistoryRepository OrderStatusHistories { get; }
        IPaymentRepository Payments { get; }
        IRefundRepository Refunds { get; }
        IShipmentRepository Shipments { get; }
        ICarrierRepository Carriers { get; }
        IShipmentTrackingRepository ShipmentTrackings { get; }
        IEmployeeRepository Employees { get; }
        IDepartmentRepository Departments { get; }
        IEmployeeRoleRepository EmployeeRoles { get; }
        IAuditLogRepository AuditLogs { get; }
        ISupplierRepository Suppliers { get; }
        IPurchaseOrderRepository PurchaseOrders { get; }
        IPurchaseOrderLineRepository PurchaseOrderLines { get; }
        IGoodsReceiptRepository GoodsReceipts { get; }
        ICurrencyRepository Currencies { get; }
        IExchangeRateRepository ExchangeRates { get; }
        IVatRateRepository VatRates { get; }
        IReturnRequestRepository ReturnRequests { get; }
        IReturnLineRepository ReturnLines { get; }
        ILoyaltyAccountRepository LoyaltyAccounts { get; }
        ILoyaltyPointsRepository LoyaltyPoints { get; }
        IGiftCardRepository GiftCards { get; }

        Task SaveChangesAsync(CancellationToken cancellationToken = default);

        Task BeginTransactionAsync(CancellationToken cancellationToken = default);

        Task CommitTransactionAsync(CancellationToken cancellationToken = default);

        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    }
}
