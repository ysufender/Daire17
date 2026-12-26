using Godot;

public partial interface IState {
	public void UpdateState(double delta);
	public void UpdateStatePhysics(double delta);
	public void InputState(InputEvent @event);
	public void ExitState(Option<object> msg);
	public void EnterState(Option<object> msg);
	public StringName GetName();
}
