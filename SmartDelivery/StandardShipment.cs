using System;

namespace SmartDelivery
{
    #region 3/4/5 - StandardShipment (abstract members + ITrackable + IInsurable 5%)

    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public override string ShipmentType => "Standard Shipment";

        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
                                string street = "Unknown", string city = "Unknown")
            : base(trackingCode, description, weight, deliveryFee, street, city)
        {
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            PrintBaseFields();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public string GetTrackingStatus() => $"Shipment {TrackingCode} is Ready.";

        public decimal CalculateInsurance() => EstimatedCost * 0.05m;
    }

    #endregion
}
