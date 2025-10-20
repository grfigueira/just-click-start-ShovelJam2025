namespace Domain
{
    // Representa os upgrades que o player vai apanhando: e.g. MoveRight, Jump, Punch, etc.
    public interface IUpgrade
    {
        void Enable();
    }
}