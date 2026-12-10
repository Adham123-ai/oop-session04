using System;

namespace SmartDelivery
{
    #region Class Relationships - DeliveryAddress (Composition)

    // DeliveryAddress is created inside Shipment and cannot live without it.
    public class DeliveryAddress
    {
        public string Street { get; set; }
        public string City { get; set; }

        public DeliveryAddress(string street, string city)
        {
            Street = street;
            City = city;
        }
    }

    #endregion
}
