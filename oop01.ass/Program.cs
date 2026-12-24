namespace oop01.ass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Q1
            // in struct change bec it value type
            // in class dosent change bec it reprssent referance tybe

            //Q2
            // 1 anyone can paly iin code 
            // 2 dosnt protected
            //3  dosnt control who work in code

            // can protected from user to play in codng 

            DeliveryAdress c1 = new DeliveryAdress("ismaila", "banha", 122);
            DeliveryAdress c2 = c1;
            Console.WriteLine(c1.GetfullAdress());
            Console.WriteLine(c2.GetfullAdress());



            DeliveryCenter c3 = new DeliveryCenter();

            Shipment s1 = new Shipment();
            Shipment s2 = new Shipment();
            Shipment s3 = new Shipment();

            Console.WriteLine(s1.DeelveryFee);
            s1.PrintShimpent();
        }
    }
}
