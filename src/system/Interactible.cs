using Godot;

public partial class Interactible : RigidBody3D {
    [Export] public int ItemID { get; private set; }
    [Export] private MeshInstance3D mesh;

    public override void _Ready() {
        GD.Print($"Setting item mesh for {this.GetInstanceId()}");
        this.mesh.Mesh = GlobalSettings.GetItemMesh(this.ItemID);
    }

    public void InteractionRequest(Player player) {
        this.QueueFree();
        player.AddItem(this.ItemID);
    }
}
