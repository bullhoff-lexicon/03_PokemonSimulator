namespace PokemonSimulator;

internal class Squirtle : FirePokemon, IEvolvable {
	public Squirtle(List<Attack> attacks) : base(attacks) { }
	public override string? Name { get; set; } = "Squirtle";
	public override void Speak() { Console.WriteLine($"{Name} says: {Name}!"); }

	public Pokemon Evolve() {
		Pokemon newInst = new Wartortle(Attacks);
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

internal class Wartortle : GrassPokemon, IEvolvable {
	public Wartortle(List<Attack> attacks) : base(attacks) { }
	public override string? Name { get; set; } = "Wartortle";
	public override void Speak() { Console.WriteLine($"{Name} says: {Name}!"); }

	public Pokemon Evolve() {
		Pokemon newInst = new Blastoise(Attacks);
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

internal sealed class Blastoise : GrassPokemon {
	public Blastoise(List<Attack> attacks) : base(attacks) { }
	public override string? Name { get; set; } = "Blastoise";
	public override void Speak() { Console.WriteLine($"{Name} says: {Name}!"); }
}
