namespace WebApplication1.Models 
{ 
    public class SupportTicket 
    { 
        public int Id { get; set; } 
        
        public string UserEmail { get; set; } = string.Empty; 
        
        public string Message { get; set; } = string.Empty; 
        
        // This is what the Admin updates from the SupportTickets page
        public string? AdminResponse { get; set; } 
        
        public DateTime CreatedAt { get; set; } = DateTime.Now; 

        // HELPER PROPERTY: Helps the Admin Dashboard count unanswered tickets
        // It returns true if the admin hasn't typed a reply yet
        public bool IsPending => string.IsNullOrWhiteSpace(AdminResponse);
    } 
}