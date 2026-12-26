using Godot;
using System;

public partial class Jump : Node, IState
{
	[Export] public float JumpVelocity = 4.5f;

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
		this.player.Velocity = velocity;

		GD.Print($"Velocity: {this.player.Velocity}");
		if (this.player.Velocity.Y < 0 && this.player.IsOnFloor()) {
			this.machine.ChangeStateTo("Idle");
		}
	}
	
	public void InputState(InputEvent @event) {}
	
	public void UpdateState(double delta) {}
	public void ExitState(Option<object> msg) {}
}
