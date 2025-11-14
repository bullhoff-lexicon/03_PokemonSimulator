namespace PokemonSimulator;

internal class LegendaryAttack : Attack {
	public LegendaryAttack(Attack attack) : base(attack.Name, attack.Type, attack.BasePower) { }
	public override void Use(int level) {
		Console.WriteLine($"{Name} Unleashes its potential with total power {TypeStyle}{(BasePower + level * 2)}\x1b[0m");
	}
}
