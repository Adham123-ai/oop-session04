using System;

namespace SmartDelivery
{
    #region 3/4/5 - ExpressShipment (abstract members + ITrackable + IInsurable 8%)

    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(ExtraFee), "Extra fee cannot be negative.");
                _extraFee = value;
            }
        }

        public override string ShipmentType => "Express Shipment";

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
                               decimal extraFee, string street = "Unknown", string city = "Unknown")
            : base(trackingCode, description, weight, deliveryFee, street, city)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            PrintBaseFields();
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public string GetTrackingStatus() => $"Shipment {TrackingCode} is Out for Delivery.";

        public decimal CalculateInsurance() => EstimatedCost * 0.08m;
    }

    #endregion
}
