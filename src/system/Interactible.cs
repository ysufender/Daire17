using Godot;

public partial class Interactible : Node3D {
    [Export] public int ItemID { get; private set; }

    public void InteractionRequest(Player player) {
        this.QueueFree();
        player.AddItem(this.ItemID);
    }
}
