namespace ComputerManager.DTOs
{
    public class PcComponentDto
    {
        public string ComponentCode { get; set; } = null!;
        public string ComponentName { get; set; } = null!;
        public string? Description { get; set; }
        public int Amount { get; set; }
    }
}
