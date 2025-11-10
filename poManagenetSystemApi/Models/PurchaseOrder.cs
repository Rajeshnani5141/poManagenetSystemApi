using System.ComponentModel.DataAnnotations;

namespace poManagenetSystemApi.Models
{
    public class PurchaseOrder
    {
        [Key]
        public int PO_ID { get; set; }

        [Required]
        public string Supplier_Name { get; set; }

        [Required]
        public string Item_Name { get; set; }

        [Required]
        public int Quantity_Ordered { get; set; }

        [Required]
        public DateTime Order_Date { get; set; }

        [Required]
        public string Status { get; set; }
    }
}
