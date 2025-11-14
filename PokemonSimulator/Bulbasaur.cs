namespace PokemonSimulator;

internal class Bulbasaur : GrassPokemon, IEvolvable {
	public Bulbasaur(List<Attack> attacks) : base(attacks) { }
	public override string? Name { get; set; } = "Bulbasaur";
	public override void Speak() { Console.WriteLine($"{Name} says: {Name}!"); }

	public Pokemon Evolve() {
		Pokemon newInst = new Ivysaur(Attacks);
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

internal class Ivysaur : GrassPokemon, IEvolvable {
	public Ivysaur(List<Attack> attacks) : base(attacks) { }
	public override string? Name { get; set; } = "Ivysaur";
	public override void Speak() { Console.WriteLine($"{Name} says: {Name}!"); }

	public Pokemon Evolve() {
		Pokemon newInst = new Venusaur(Attacks);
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

internal sealed class Venusaur : GrassPokemon {
	public Venusaur(List<Attack> attacks) : base(attacks) { }
	public override string? Name { get; set; } = "Venusaur";
	public override void Speak() { Console.WriteLine($"{Name} says: {Name}!"); }
}

