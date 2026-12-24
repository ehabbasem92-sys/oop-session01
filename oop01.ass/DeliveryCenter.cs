using System;
using System.Collections.Generic;
using System.Text;

namespace oop01.ass
{
    internal struct DeliveryCenter
    {
        private Shipment[] shipment;
        public Shipment[] Shipment { get => shipment; set => shipment = value; }

        public DeliveryCenter()
        {
            shipment = new Shipment[10];
        }

    }
}
