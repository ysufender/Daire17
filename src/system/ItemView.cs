using Godot;

public partial class ItemView : SubViewport {
	[Export] private MeshInstance3D mesh;
	[Export] private Camera3D camera;
	[Export] private float previewSize = 1.5f;

	public void Init(int meshID) {
		this.OwnWorld3D = true;
		this.TransparentBg = true;
		this.Size = new Vector2I(96, 96);

		Mesh itemMesh = GlobalSettings.GetItemMesh(meshID);
		this.mesh.Mesh = itemMesh;

		Aabb bounds = itemMesh.GetAabb();

		float largestDimension = Mathf.Max(
			bounds.Size.X,
			Mathf.Max(bounds.Size.Y, bounds.Size.Z)
		);

		if (largestDimension <= 0.0f) {
			return;
		}

		float scale = this.previewSize / largestDimension;

		this.mesh.Scale = Vector3.One * scale;
		this.mesh.Position = -bounds.GetCenter() * scale;

		this.camera.Projection = Camera3D.ProjectionType.Orthogonal;
		this.camera.Size = this.previewSize * 1.15f;
		this.camera.Position = new Vector3(0, 0, 5);
		this.camera.LookAt(Vector3.Zero);
		this.camera.MakeCurrent();
	}
}
