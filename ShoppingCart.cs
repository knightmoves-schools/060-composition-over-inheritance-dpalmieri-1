namespace knightmoves;

public class ShoppingCart {
    public List<string> items {get;}
    private readonly Logger _logger;

    public ShoppingCart(Logger logger){
        items = new List<string>();
        _logger = logger;
    }
    public void AddItem(string item){
        items.Add(item);
        _logger.Log($"Added item '{item}' to cart");
    }
}