namespace TaskManager.Domain.Entities
{
    public class ProjectMember
    {
        public int ProjectMemberId { get; set; }
        public int ProjectId { get; set; }
        public int UserId { get; set; }
        public DateTime JoinedAt { get; set; }
    }
}