public abstract class EnemyBaseState
{
    protected EnemyStateController agent;
    protected EnemyBaseState(EnemyStateController a)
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
