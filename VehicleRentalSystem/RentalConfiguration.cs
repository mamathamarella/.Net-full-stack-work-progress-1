namespace VehicleRentalSystem
{
    public class RentalConfiguration
    {
        public decimal DefaultDiscount { get; private set; }
        public bool InsuranceEnabled { get; private set; }
        public decimal GSTPercentage { get; private set; }

        private RentalConfiguration()
        {
            DefaultDiscount = 0;
            InsuranceEnabled = true;
            GSTPercentage = 18;
        }

        public static RentalConfiguration CreateConfiguration()
        {
            return new RentalConfiguration();
        }
    }
}