namespace WebApplication1.Models
{
    public class CommunityPost
    {
        public int Id { get; set; }

        public string UserEmail { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // One post → many replies
        public List<CommunityReply> Replies { get; set; } = new();
    }
}