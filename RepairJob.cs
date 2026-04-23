namespace GarageWorkshopManagementSystem
{
    public class RepairJob
    {
        public string JobId { get; set; }
        public string CustomerId { get; set; }
        public string VehicleRegistration { get; set; }
        public string JobDescription { get; set; }
        public decimal LabourCost { get; set; }
        public decimal PartsCost { get; set; }
        public string Status { get; set; }
        public decimal TotalCost { get; set; }
        public string PartIdUsed { get; set; }
        public int QuantityUsed { get; set; }
    }
}
