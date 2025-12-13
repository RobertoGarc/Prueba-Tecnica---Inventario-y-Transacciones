using TransactionService.Data;
using TransactionService.DTOs;
using TransactionService.Models;

namespace TransactionService.Services
{
    public class TransactionServiceLogic
    {
        private readonly ApplicationDbContext _db;
        private readonly ProductClient _productClient;

        public TransactionServiceLogic(
            ApplicationDbContext db,
            ProductClient productClient)
        {
            _db = db;
            _productClient = productClient;
        }

        public async Task<bool> Create(TransactionCreateDto dto)
        {
            var product = await _productClient.GetProduct(dto.ProductId);
            if (product == null) return false;

            int currentStock = product.Stock;

            if (dto.TransactionType == "Sale" && currentStock < dto.Quantity)
                throw new Exception("Stock insuficiente");

            int newStock = dto.TransactionType == "Purchase"
                ? currentStock + dto.Quantity
                : currentStock - dto.Quantity;

            var stockUpdated = await _productClient
                .UpdateStock(dto.ProductId, newStock);

            if (!stockUpdated)
                throw new Exception("No se pudo actualizar stock");

            var transaction = new Transaction
            {
                ProductId = dto.ProductId,
                TransactionType = dto.TransactionType,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                Details = dto.Details
            };

            _db.Transactions.Add(transaction);
            await _db.SaveChangesAsync();

            return true;
        }
    }
}
