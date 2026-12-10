using System;

namespace SmartDelivery
{
    #region 9 (A03) - Sealed Method (PriorityInternationalShipment)

    public class PriorityInternationalShipment : InternationalShipment
    {
        public override string ShipmentType => "Priority International Shipment";

        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
                                             string destinationCountry, decimal customsFee,
                                             string street = "Unknown", string city = "Unknown")
            : base(trackingCode, description, weight, deliveryFee, destinationCountry, customsFee, street, city)
        {
        }

        // 'sealed override': no class inheriting from this one can override this method again.
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"[PRIORITY] Customs report for {TrackingCode} -> {DestinationCountry}");
        }
    }

    #endregion
}
