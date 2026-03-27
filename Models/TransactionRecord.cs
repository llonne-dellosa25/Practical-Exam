using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagementSystem
{
    public enum TransactionType
    {
        ProductAdded,
        ProductUpdated,
        ProductDeleted,
        Restock,
        Deduction
    }

    public class TransactionRecord
    {
        private static int _nextId = 1;

        public int Id { get; private set; }
        public DateTime Timestamp { get; private set; }
        public TransactionType Type { get; private set; }
        public int ProductId { get; private set; }
        public string ProductName { get; private set; }
        public int QuantityChanged { get; private set; }
        public int StockBefore { get; private set; }
        public int StockAfter { get; private set; }
        public string PerformedBy { get; private set; }
        public string Notes { get; private set; }

        public TransactionRecord(TransactionType type, int productId, string productName,
                                 int quantityChanged, int stockBefore, int stockAfter,
                                 string performedBy, string notes = "")
        {
            Id = _nextId++;
            Timestamp = DateTime.Now;
            Type = type;
            ProductId = productId;
            ProductName = productName ?? "Unknown";
            QuantityChanged = quantityChanged;
            StockBefore = stockBefore;
            StockAfter = stockAfter;
            PerformedBy = performedBy ?? "system";
            Notes = notes != null ? notes.Trim() : string.Empty;
        }

        public string GetSummary()
        {
            string qty = QuantityChanged == 0
                ? "  N/A"
                : (QuantityChanged > 0
                    ? "+" + QuantityChanged.ToString()
                    : QuantityChanged.ToString()).PadLeft(5);

            return $"#{Id:D4} | {Timestamp:MM-dd HH:mm} | {Type,-15} | " +
                   $"{ProductName,-22} | Qty:{qty} | " +
                   $"{StockBefore,4} -> {StockAfter,-4} | {PerformedBy}";
        }

        public override string ToString() => GetSummary();
    }
}