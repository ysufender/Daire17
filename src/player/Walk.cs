using Godot;
using System;

public partial class Walk : Node, IState {
	[Export] public float Speed = 5.0f;

	[Export] private Player player;
	[Export] private StateMachine machine;
    [Export] private AnimationPlayer CameraAnimation;

	public void UpdateStatePhysics(double delta) {
		Vector3 velocity = this.player.Velocity;

		Vector2 inputDir = Input.GetVector("left", "right", "up", "down");
		Vector3 direction = (this.player.Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		if (direction != Vector3.Zero) {
			velocity.X = direction.X * Speed;
			velocity.Z = direction.Z * Speed;
		}
		else {
			this.machine.ChangeStateTo("Idle");
		}

		if (!this.player.IsOnFloor()) {
			this.machine.ChangeStateTo("Fall");
		}

		this.player.Velocity = velocity;
		this.player.MoveAndSlide();
	}
	
	public void InputState(InputEvent @event) {
		// Handle Jump, if it is supported.
		if (Input.IsActionJustPressed("jump") && this.player.IsOnFloor()) {
			this.machine.ChangeStateTo("Jump");
		}
	}
	
	public void EnterState(Option<object> msg) {
        this.CameraAnimation.Play("HeadBop", -1f, 1.5f);
    }

	public void ExitState(Option<object> msg) {
        this.CameraAnimation.Stop();
    }

	public void UpdateState(double delta) {}
}
