namespace RPGMechanics.Actions
{
    public interface IRpgActionResolver
    {
        public RpgActionResultType ResolveAction(RpgAction action);

    }
}