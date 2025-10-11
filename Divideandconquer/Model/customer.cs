namespace MyApp.Models
{
    public class Customer
    {
        public string CustomerId { get; set; }
        public string CustomerUniqueId { get; set; }
        public string CustomerZipCodePrefix { get; set; }
        public string CustomerCity { get; set; }
        public string CustomerState { get; set; }

        public override string ToString()
        {
            return $"\"{CustomerId}\",\"{CustomerUniqueId}\",\"{CustomerZipCodePrefix}\",{CustomerCity},{CustomerState}";
        }
    }
}

