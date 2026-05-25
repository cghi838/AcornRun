public class CustomArgs
{
    public GameController GameController { get; set; } = null; // to be used for Acorn Item
    public UIManager UIManager { get; set; } = null; // to be used for Acorn Item
    public PlayerController PlayerController { get; set; } = null; // to be used for Carrot Item

    public CustomArgs(GameController gameController, UIManager uiManager, PlayerController playerController)
    {
        GameController = gameController;
        UIManager = uiManager;
        PlayerController = playerController;
    }
}