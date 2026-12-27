using Godot;
using System;

public partial class Idle : Node, IState
{
	[Export] private Player player;
	[Export] private StateMachine machine;

	public void UpdateStatePhysics(double delta) {
		Vector3 velocity = this.player.Velocity;

		Vector2 inputDir = Input.GetVector("left", "right", "up", "down");
		Vector3 direction = (this.player.Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();

		if (direction != Vector3.Zero) {
			this.machine.ChangeStateTo("Walk");
		}
		else {
			velocity.X = Mathf.MoveToward(this.player.Velocity.X, 0, 6f);
			velocity.Z = Mathf.MoveToward(this.player.Velocity.Z, 0, 6f);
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
	
	public void UpdateState(double delta) {}
	public void ExitState(Option<object> msg) {}
	public void EnterState(Option<object> msg) {}
}
