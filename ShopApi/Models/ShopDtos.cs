namespace ShopApi.Models
{
    public class SaleItem
    {
        public decimal SaleId { get; set; }
        public decimal CheckNo { get; set; }
        public DateTime DateSale { get; set; }
        public decimal Quantity { get; set; }
    }

    public class GoodDetails
    {
        public decimal GoodId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public decimal QuantityInStock { get; set; }
        public string Producer { get; set; }
        public string DepartmentName { get; set; }
        public string Description { get; set; }
        public List<SaleItem> Sales { get; set; } = new List<SaleItem>();
    }

    public class AddSaleRequest
    {
        public string GoodName { get; set; }
        public int? CheckNo { get; set; }
        public int? Quantity { get; set; }
    }

    public class GoodShort
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Producer { get; set; }
    }
}