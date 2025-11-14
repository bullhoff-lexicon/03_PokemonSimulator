namespace PokemonSimulator;

internal class Eevee : GrassPokemon, IEvolvable {
	public Eevee(List<Attack> attacks) : base(attacks) { }
	public override string? Name { get; set; } = "Eevee";
	public override void Speak() { Console.WriteLine($"{Name} says: {Name}!"); }

	public Pokemon Evolve() {
		Pokemon newInst = rnd.Next(3) switch {
			0 => new Vaporeon(new List<Attack> { AttackList.water1, AttackList.water2, }),
			1 => new Flareon(new List<Attack> { AttackList.flamethrower, AttackList.ember, AttackList.ember2, }),
			_ => new Leafeon(new List<Attack> { AttackList.grass1, AttackList.grass2, AttackList.grass3, }),
		};
		newInst.Level = Level + 10;
		Console.WriteLine($"{Name} is evolving... Now it is {newInst.Name} and it's level {newInst.Level}");
		return newInst;
	}

	private int _evolveAtLevel = 16;
	public override Pokemon RaiseLevel() {
		Level++;
		Console.WriteLine($"Leveled up to {Level}!");
		if (Level % _evolveAtLevel == 0) return Evolve();
		return this;
	}

}

internal sealed class Vaporeon : WaterPokemon {
	public Vaporeon(List<Attack> attacks) : base(attacks) { }
	public override string? Name { get; set; } = "Vaporeon";
	public override void Speak() { Console.WriteLine($"{Name} says: {Name}!"); }
}

internal sealed class Flareon : FirePokemon {
	public Flareon(List<Attack> attacks) : base(attacks) { }
	public override string? Name { get; set; } = "Flareon";
	public override void Speak() { Console.WriteLine($"{Name} says: {Name}!"); }
}

internal sealed class Leafeon : GrassPokemon {
	public Leafeon(List<Attack> attacks) : base(attacks) { }
	public override string? Name { get; set; } = "Leafeon";
	public override void Speak() { Console.WriteLine($"{Name} says: {Name}!"); }
}
