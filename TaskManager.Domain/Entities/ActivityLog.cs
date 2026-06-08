namespace TaskManager.Domain.Entities
{
    public class ActivityLog
    {
        public int ActivityLogId { get; set; }
        public int TaskId { get; set; }
        public string ActionType { get; set; } = "";
        public string OldValue { get; set; } = "";
        public string NewValue { get; set; } = "";
        public int ActionByUserId { get; set; }
        public DateTime ActionAt { get; set; }
    }
}