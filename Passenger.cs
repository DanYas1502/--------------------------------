namespace AirlineSystem
{
    public enum ServiceClass
    {
        Economy,
        Business
    }

    public class Passenger
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string PassportNumber { get; set; }
        public ServiceClass ServiceClass { get; set; }

        public Passenger(int id, string name, string passportNumber, ServiceClass serviceClass)
        {
            Id = id;
            Name = name;
            PassportNumber = passportNumber;
            ServiceClass = serviceClass;
        }

        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Passport: {PassportNumber}, Class: {ServiceClass}";
        }
    }
}