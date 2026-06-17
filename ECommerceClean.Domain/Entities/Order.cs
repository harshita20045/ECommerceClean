namespace EcommerceClean.Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }

      
        public int UserId { get; set; }
        public User User { get; set; }


        public List<OrderItem> Items { get; set; }

      
        public decimal TotalAmount { get; set; }
    }
}