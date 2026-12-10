
public class Player
{
    public const int MaxHealth = 30;

    public int Health { get; private set; }

    public Player()
    {
        Health = MaxHealth;
    }

    public void TakeDamage(int damage)
    {
        Health = Math.Max(0, Health - damage);
    }

    public void Heal(int amount)
    {
        Health = Math.Min(MaxHealth, Health + amount);
    }
}
