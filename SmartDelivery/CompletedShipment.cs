using System;

namespace SmartDelivery
{
    #region 8 (A03) - Sealed Class (CompletedShipment)

    // 'sealed' class: nothing can inherit from CompletedShipment.
    public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
    {
        public override string ShipmentType => "Completed Shipment";

        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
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

        public string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";

        public decimal CalculateInsurance() => EstimatedCost * 0.05m;
    }

    // class ArchivedShipment : CompletedShipment { }   // ERROR: cannot derive from sealed type 'CompletedShipment'

    #endregion
}
