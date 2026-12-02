

namespace ForestDeptNew.Models
{
    public class ErrorLog
    {
        public int Id { get; set; }
        public string Service { get; set; }
        public string ErrorType { get; set; }
        public string Message { get; set; }
        public string StackTrace { get; set; }
        public string UserId { get; set; }
        public string AdditionalInfo { get; set; }
        public bool IsResolved { get; set; }
        public DateTime OccurredAt { get; set; }
    }
}
