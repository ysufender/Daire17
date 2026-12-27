using System.Diagnostics;
using System;

using Godot;

public partial class GlobalSettings : Node {
    private static ReadOnlyMemory<string> ItemMeshPaths = new string[] {
        "test_obj.obj"
    };

    private static Memory<Mesh> ItemMeshes = new Mesh[ItemMeshPaths.Length];

#if DEBUG
    public static bool DebugActive = true;
#else
    public static const bool DebugActive = false;
#endif

    private static string GetItemMeshPath(int id) {
        Debug.Assert(id < ItemMeshes.Length);
        return $"res://res/{ItemMeshPaths.Span[id]}";
    }

    public static Mesh GetItemMesh(int id) {
        Debug.Assert(id < ItemMeshes.Length);
        return ItemMeshes.Span[id];
    }

	public override void _EnterTree() {
        for (int id = 0; id < ItemMeshPaths.Length; id++) {
            string meshPath = GetItemMeshPath(id);
            GD.Print($"[GLOBAL] Loading mesh '{meshPath}'");
            Mesh mesh = GD.Load<Mesh>(meshPath);
            ItemMeshes.Span[id] = mesh;
        }

		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	public override void _ExitTree() {
		Input.MouseMode = Input.MouseModeEnum.Visible; 
	}
}
