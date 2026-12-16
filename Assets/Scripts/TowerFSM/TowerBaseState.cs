public abstract class TowerBaseState
{
    protected TowerStateController agent;
    protected TowerBaseState(TowerStateController a)
    {
        agent = a;
    }
    public void Enter()
    {
        OnEnter();
    }
    public void FixedUpdate()
    {
        OnUpdate();
    }
    public void Exit()
    {
        OnExit(); 
    }
    protected abstract void OnEnter();
    protected abstract void OnUpdate();
    protected abstract void OnExit();
}
