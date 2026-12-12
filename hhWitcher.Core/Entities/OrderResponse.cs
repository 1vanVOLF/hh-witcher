namespace hhWitcher.Core.Entities;

public class OrderResponse : BaseEntity
{
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public Guid ExecutorId { get; set; }
    public Executor Executor { get; set; } = null!;

    public decimal ProposedPrice { get; set; }
    public string Comment { get; set; } = string.Empty;
    public bool IsAccepted { get; set; } = false;
}