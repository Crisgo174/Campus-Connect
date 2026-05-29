namespace WebApplication1.Models
{
    public class CommunityReply
    {
        public int Id { get; set; }

        public int PostId { get; set; }

        public string UserEmail { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Many replies → one post
        public CommunityPost Post { get; set; } = null!;
    }
}