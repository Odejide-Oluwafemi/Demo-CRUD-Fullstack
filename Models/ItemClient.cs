namespace CodeAFuture.Models
{
  public class ItemClient
  {
    public int ItemId { get; set; }
    public Item Item;
    public int ClientId { get; set; }
    public Client Client { get; set; }
  }
}
