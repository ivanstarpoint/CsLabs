
public class Monster : GameObject
{
    private const int Damage = 10;

    public override char MapSymbol => 'M';

    public Monster(int x, int y) : base(x, y)
    {
    }

    public override string Interact(Player player)
    {
        player.TakeDamage(Damage);

        if (player.Health == 0)
        {
            return "Монстр атаковал. Здоровье: 0.";
        }

        return $"Монстр нанёс 10 урона. Здоровье: {player.Health}.";
    }
}
