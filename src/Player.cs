using System;

using Godot;

public partial class Player : CharacterBody3D {
	[Export] public float CameraSensitivity = 70.0f;

	[Export] private Camera3D FPCamera;
    [Export] private StateMachine PlayerStateMachine;

#if DEBUG
    [Export] private Label FPCamDebug;
    [Export] private Label StateDebug;
#endif

    public override void _Process(double delta) {
#if DEBUG
        FPCamDebug.Text = $"Angle: {FPCamera.Rotation.X}";
        StateDebug.Text = $"State: {this.PlayerStateMachine.CurrentState.GetName()}";
#endif

        this.PlayerStateMachine.UpdateStateMachine(delta);
    }

	public override void _PhysicsProcess(double delta) {
        this.PlayerStateMachine.UpdateStateMachinePhysics(delta);
	}

	public override void _UnhandledInput(InputEvent @event) {
		// Handle FPCamera
		if (@event is InputEventMouseMotion mouseMotion) {
			Vector2 relative = mouseMotion.Relative;

			this.RotateY(-relative.X / CameraSensitivity);
			FPCamera.RotateX(-relative.Y / CameraSensitivity);

            FPCamera.Rotation = new Vector3 {
                X = Math.Min(Math.Max(FPCamera.Rotation.X, -0.8f), 0.8f),
                Y = FPCamera.Rotation.Y,
                Z = FPCamera.Rotation.Z,
            };
		}

        this.PlayerStateMachine.InputStateMachine(@event);
	}
}
