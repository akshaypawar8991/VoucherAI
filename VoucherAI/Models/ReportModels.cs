namespace VoucherAI.Models
{
    // AI returns SQL + format
    public class SqlQueryResult
    {
        public string Sql { get; set; }
        public string? Format { get; set; }
    }

    public class PromptRequest
    {
        public string? Prompt { get; set; }
    }
}