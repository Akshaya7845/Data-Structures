using System;

namespace Models
{
    public class CustomerRequest
    {
        public long TweetId { get; set; }
        public string AuthorId { get; set; }
        public bool Inbound { get; set; }  // true if from customer false if from support
        public DateTime CreatedAt { get; set; }
        public string Text { get; set; }
        public int Priority { get; set; }  // higher number = higher priority

        public CustomerRequest(long tweetId, string authorId, bool inbound, DateTime createdAt, string text)
        {
            TweetId = tweetId;
            AuthorId = authorId;
            Inbound = inbound;
            CreatedAt = createdAt;
            Text = text;
            Priority = inbound ? 2 : 1;
        }

        public override string ToString()
        {
            return $"[{CreatedAt}] @{AuthorId}: {Text} (Priority {Priority})";
        }
    }
}