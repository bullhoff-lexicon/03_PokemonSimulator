namespace PokemonSimulator;

internal class Attack {
	public string Name { get; set; }
	public ElementType Type { get; set; }
	public int BasePower { get; set; }

	public string TypeStyle { get { return "\x1b[48;2;5;5;5m" + Type switch { ElementType.Fire => "\x1b[38;2;255;50;50m", ElementType.Water => "\x1b[38;2;50;50;255m", ElementType.Grass => "\x1b[38;2;50;255;50m", _ => "" }; } }

	public Attack(string name, ElementType type, int basePower) => (Name, Type, BasePower) = (name, type, basePower);

	public virtual void Use(int level) {
		Console.WriteLine($"{Name} hit with a total power of {TypeStyle}{(BasePower + level)}\x1b[0m");
	}
};
