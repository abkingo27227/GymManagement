namespace GymManagement.Models
{
    public class Subscription
    {
        public int Id { get; set; }
        public string PackageName { get; set; } // e.g., Basic, Standard, Premium  
        public string? Description { get; set; } // Overview of package features (Optional)

        public int DurationInMonths { get; set; } // e.g., 1 month, 3 months, etc.  
        public decimal Price { get; set; } // Base cost of the package  
        public int AccessTypeId { get; set; }

        // Navigation property to AccessType (Optional)  
        // Remove This -->  public AccessType? AccessTypes { get; set; }  

        public int PersonalTrainingSessions { get; set; } // Number of personal training sessions included  
        public bool DiscountAvailable { get; set; } // Whether discount is available  

        // Automatically calculate the final price with discount if applicable  
        public decimal CalculateFinalPrice()
        {
            decimal finalPrice = Price;

            // Apply discount if available (example: 10% discount)  
            if (DiscountAvailable)
            {
                finalPrice = Price - (Price * 0.10m); // 10% discount  
            }

            // Optionally, apply different pricing based on the duration  
            if (DurationInMonths >= 6)
            {
                finalPrice -= finalPrice * 0.05m; // 5% discount for 6 months or more  
            }

            return finalPrice;
        }

        // Automatically calculate the total personal training sessions based on package duration  
        public int CalculateTotalPersonalTrainingSessions()
        {
            return PersonalTrainingSessions * DurationInMonths; // Total sessions based on the number of months  
        }

        // Navigation property for related members  
        public ICollection<Member> Members { get; set; } = new List<Member>();

        public List<AccessType> AccessTypes { get; set; } = new List<AccessType>();


        // List of selected AccessType IDs (to be set from the controller or service layer)  
        public List<int> SelectedAccessTypeIds { get; set; } = new List<int>();
    }
}