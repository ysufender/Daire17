using System.Diagnostics;

using Godot;

[GlobalClass]
public sealed partial class StateMachine : Node {
	[Export] private Node InitialState;

	public IState         CurrentState  { get; private set; }
	public Option<IState> PreviousState { get; private set; }
	public bool           Transitioning { get; private set; }

	public override void _Ready() {
		Debug.Assert(InitialState is IState);
		this.CurrentState  = InitialState as IState;
		this.PreviousState = new None();
	}

	public void UpdateStateMachine(double delta)        => CurrentState.UpdateState(delta);
	public void UpdateStateMachinePhysics(double delta) => CurrentState.UpdateStatePhysics(delta);
	public void InputStateMachine(InputEvent @event)    => CurrentState.InputState(@event);

	public void ChangeStateTo(NodePath nextStatePath) {
		this.ChangeStateTo(nextStatePath, new None());
	}

	public void ChangeStateTo(NodePath nextStatePath, Option<object> msg) {
		var _nextState = this.GetNodeOrNull(nextStatePath);

		if (_nextState == null) {
			GD.Print($"Given state '{nextStatePath}' does not exist.");
			return;
		}

		Debug.Assert(_nextState is IState);
		var nextState = _nextState as IState;

		this.Transitioning = true;

		this.CurrentState.ExitState(msg);
		nextState.EnterState(msg);

		this.PreviousState = new Some<IState>(this.CurrentState);
		this.CurrentState  = nextState;

		this.Transitioning = false;
	}
}
