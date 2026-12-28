namespace PickerbotStates
{
    public class PickerbotStateWander :  PickerbotState
    {
        public PickerbotStateIdle idle;
        public PickerbotStateWalk walk;
        public float visionRange = 4f;

        protected override void OnProcess()
        {
            if (ctx.PlayerIsInVisionRange)
            {
                ChangeState(chaseState);
            }
        }
        protected override void OnEnter()
        {
            ctx.SetHeadSpriteAgressive(false);
        }

        public override State GetInitialState() => idle;
        public override State[] GetCildStates()
        {
            return new State[] {idle, walk};
        }
    }
}