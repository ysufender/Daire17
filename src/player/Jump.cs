using Godot;
using System;

public partial class Jump : Node, IState
{
	[Export] private float AirSpeed     = 2.5f;
	[Export] private float JumpVelocity = 4.5f;

	[Export] private Player player;
	[Export] private StateMachine machine;

	public void EnterState(Option<object> msg) {
		var velocity = this.player.Velocity;
		velocity.Y += JumpVelocity;
		this.player.Velocity = velocity;
	}

	public void UpdateStatePhysics(double delta) {
		var velocity = this.player.Velocity;
		velocity += this.player.GetGravity() * (float)delta;

		if (this.player.Velocity.Y < 0) {
            if (this.player.IsOnFloor()) {
                this.machine.ChangeStateTo("Idle");
            }
            else {
                this.machine.ChangeStateTo("Fall");
            }
		}

		Vector2 inputDir = Input.GetVector("left", "right", "up", "down");
		Vector3 direction = (this.player.Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		if (direction != Vector3.Zero) {
			velocity.X = direction.X * AirSpeed;
			velocity.Z = direction.Z * AirSpeed;
		}

		this.player.Velocity = velocity;
		this.player.MoveAndSlide();
	}
	
	public void InputState(InputEvent @event) {}
	
	public void UpdateState(double delta) {}
	public void ExitState(Option<object> msg) {}
}
