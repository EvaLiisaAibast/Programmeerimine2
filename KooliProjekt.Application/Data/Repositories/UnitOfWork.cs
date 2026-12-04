using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories
{
    /// <summary>
    /// Holds one repository per Data class and owns the database transaction.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;

        public UnitOfWork(
            ApplicationDbContext dbContext,
            IUserRepository users,
            ICustomerRepository customers,
            IAddressRepository addresses,
            IShoppingCartRepository shoppingCarts,
            ICartItemRepository cartItems,
            IWishlistRepository wishlists,
            IWishlistItemRepository wishlistItems,
            IReviewRepository reviews,
            IReviewResponseRepository reviewResponses,
            IReviewImageRepository reviewImages,
            ISupportTicketRepository supportTickets,
            ITicketMessageRepository ticketMessages,
            INotificationRepository notifications,
            ICustomerGroupRepository customerGroups,
            ICategoryRepository categories,
            IBrandRepository brands,
            IProductRepository products,
            IProductImageRepository productImages,
            IProductVideoRepository productVideos,
            IProductOptionRepository productOptions,
            IOptionValueRepository optionValues,
            IProductVariantRepository productVariants,
            IVariantOptionRepository variantOptions,
            IPriceHistoryRepository priceHistories,
            ICampaignRepository campaigns,
            ICampaignProductRepository campaignProducts,
            ICouponRepository coupons,
            IWarehouseRepository warehouses,
            IStockLevelRepository stockLevels,
            IStockMovementRepository stockMovements,
            IWarehouseTransferRepository warehouseTransfers,
            IWarehouseTransferLineRepository warehouseTransferLines,
            IOrderRepository orders,
            IOrderLineRepository orderLines,
            IOrderStatusHistoryRepository orderStatusHistories,
            IPaymentRepository payments,
            IRefundRepository refunds,
            IShipmentRepository shipments,
            ICarrierRepository carriers,
            IShipmentTrackingRepository shipmentTrackings,
            IEmployeeRepository employees,
            IDepartmentRepository departments,
            IEmployeeRoleRepository employeeRoles,
            IAuditLogRepository auditLogs,
            ISupplierRepository suppliers,
            IPurchaseOrderRepository purchaseOrders,
            IPurchaseOrderLineRepository purchaseOrderLines,
            IGoodsReceiptRepository goodsReceipts,
            ICurrencyRepository currencies,
            IExchangeRateRepository exchangeRates,
            IVatRateRepository vatRates,
            IReturnRequestRepository returnRequests,
            IReturnLineRepository returnLines,
            ILoyaltyAccountRepository loyaltyAccounts,
            ILoyaltyPointsRepository loyaltyPoints,
            IGiftCardRepository giftCards
            )
        {
            _dbContext = dbContext;
            Users = users;
            Customers = customers;
            Addresses = addresses;
            ShoppingCarts = shoppingCarts;
            CartItems = cartItems;
            Wishlists = wishlists;
            WishlistItems = wishlistItems;
            Reviews = reviews;
            ReviewResponses = reviewResponses;
            ReviewImages = reviewImages;
            SupportTickets = supportTickets;
            TicketMessages = ticketMessages;
            Notifications = notifications;
            CustomerGroups = customerGroups;
            Categories = categories;
            Brands = brands;
            Products = products;
            ProductImages = productImages;
            ProductVideos = productVideos;
            ProductOptions = productOptions;
            OptionValues = optionValues;
            ProductVariants = productVariants;
            VariantOptions = variantOptions;
            PriceHistories = priceHistories;
            Campaigns = campaigns;
            CampaignProducts = campaignProducts;
            Coupons = coupons;
            Warehouses = warehouses;
            StockLevels = stockLevels;
            StockMovements = stockMovements;
            WarehouseTransfers = warehouseTransfers;
            WarehouseTransferLines = warehouseTransferLines;
            Orders = orders;
            OrderLines = orderLines;
            OrderStatusHistories = orderStatusHistories;
            Payments = payments;
            Refunds = refunds;
            Shipments = shipments;
            Carriers = carriers;
            ShipmentTrackings = shipmentTrackings;
            Employees = employees;
            Departments = departments;
            EmployeeRoles = employeeRoles;
            AuditLogs = auditLogs;
            Suppliers = suppliers;
            PurchaseOrders = purchaseOrders;
            PurchaseOrderLines = purchaseOrderLines;
            GoodsReceipts = goodsReceipts;
            Currencies = currencies;
            ExchangeRates = exchangeRates;
            VatRates = vatRates;
            ReturnRequests = returnRequests;
            ReturnLines = returnLines;
            LoyaltyAccounts = loyaltyAccounts;
            LoyaltyPoints = loyaltyPoints;
            GiftCards = giftCards;
        }

        public IUserRepository Users { get; }

        public ICustomerRepository Customers { get; }

        public IAddressRepository Addresses { get; }

        public IShoppingCartRepository ShoppingCarts { get; }

        public ICartItemRepository CartItems { get; }

        public IWishlistRepository Wishlists { get; }

        public IWishlistItemRepository WishlistItems { get; }

        public IReviewRepository Reviews { get; }

        public IReviewResponseRepository ReviewResponses { get; }

        public IReviewImageRepository ReviewImages { get; }

        public ISupportTicketRepository SupportTickets { get; }

        public ITicketMessageRepository TicketMessages { get; }

        public INotificationRepository Notifications { get; }

        public ICustomerGroupRepository CustomerGroups { get; }

        public ICategoryRepository Categories { get; }

        public IBrandRepository Brands { get; }

        public IProductRepository Products { get; }

        public IProductImageRepository ProductImages { get; }

        public IProductVideoRepository ProductVideos { get; }

        public IProductOptionRepository ProductOptions { get; }

        public IOptionValueRepository OptionValues { get; }

        public IProductVariantRepository ProductVariants { get; }

        public IVariantOptionRepository VariantOptions { get; }

        public IPriceHistoryRepository PriceHistories { get; }

        public ICampaignRepository Campaigns { get; }

        public ICampaignProductRepository CampaignProducts { get; }

        public ICouponRepository Coupons { get; }

        public IWarehouseRepository Warehouses { get; }

        public IStockLevelRepository StockLevels { get; }

        public IStockMovementRepository StockMovements { get; }

        public IWarehouseTransferRepository WarehouseTransfers { get; }

        public IWarehouseTransferLineRepository WarehouseTransferLines { get; }

        public IOrderRepository Orders { get; }

        public IOrderLineRepository OrderLines { get; }

        public IOrderStatusHistoryRepository OrderStatusHistories { get; }

        public IPaymentRepository Payments { get; }

        public IRefundRepository Refunds { get; }

        public IShipmentRepository Shipments { get; }

        public ICarrierRepository Carriers { get; }

        public IShipmentTrackingRepository ShipmentTrackings { get; }

        public IEmployeeRepository Employees { get; }

        public IDepartmentRepository Departments { get; }

        public IEmployeeRoleRepository EmployeeRoles { get; }

        public IAuditLogRepository AuditLogs { get; }

        public ISupplierRepository Suppliers { get; }

        public IPurchaseOrderRepository PurchaseOrders { get; }

        public IPurchaseOrderLineRepository PurchaseOrderLines { get; }

        public IGoodsReceiptRepository GoodsReceipts { get; }

        public ICurrencyRepository Currencies { get; }

        public IExchangeRateRepository ExchangeRates { get; }

        public IVatRateRepository VatRates { get; }

        public IReturnRequestRepository ReturnRequests { get; }

        public IReturnLineRepository ReturnLines { get; }

        public ILoyaltyAccountRepository LoyaltyAccounts { get; }

        public ILoyaltyPointsRepository LoyaltyPoints { get; }

        public IGiftCardRepository GiftCards { get; }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            await _dbContext.Database.CommitTransactionAsync(cancellationToken);
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            await _dbContext.Database.RollbackTransactionAsync(cancellationToken);
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }
    }
}
