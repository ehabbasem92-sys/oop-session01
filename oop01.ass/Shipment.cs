using System;
using System.Collections.Generic;
using System.Text;

namespace oop01.ass
{
    internal struct Shipment
    {
        private string TrackingCode;
        private string Description;
        private decimal Weight;
        private decimal DelveryFee;

        public DeliveryAdress Destinayion;

        public Shipment(string trackingCode) 
        {
            TrackingCode = trackingCode;
            Description = "unkuon";
            Weight = 1;
            DelveryFee = 50;
            Destiantion = default;
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal delveryFee, DeliveryAdress destinayion) : this()
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DelveryFee = delveryFee;
            Destinayion = destinayion;
        }

        public string trackingcode
        {
            get { return TrackingCode; }
            set 
            {
                TrackingCode = string.IsNullOrWhiteSpace(value) ? "not fount" : value;
            }
        }

        public string description
        {
            get { return Description; }
            set
            {
                Description = string.IsNullOrWhiteSpace(value) ? "not fount" : value;
            }
        }

        

        public  decimal weight
        {
            get { return Weight; }
            set
            {
                if ( value >= 0)
                {
                    Weight = value;
                       
                }
                else
                {
                    weight = 0;
                }


            }
        }
        public decimal deliveryfee
        {
            get { return DelveryFee; }
            set
            {
                if (value >= 0)
                {
                    DelveryFee = value;

                }
                else
                {
                    DelveryFee = 0;
                }
            }
        }

        public string Trackingcode { get; private set; }
        public string deescription { get; set; }

        public decimal Weeight { get; set; }
        public decimal DeelveryFee { get; private set; }

        public DeliveryAdress Destiantion { get; set; }


        public decimal UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            
               deliveryfee = newFee;
            return 0;
             
        }

        public string PrintShimpent()
        {
            return $"{TrackingCode} {Description} {Weight} {DelveryFee} {Destinayion}";
        }





    }

}
