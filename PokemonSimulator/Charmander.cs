namespace PokemonSimulator;

internal class Charmander : FirePokemon, IEvolvable {
	public Charmander(List<Attack> attacks) : base(attacks) { }
	public override string? Name { get; set; } = "Charmander";
	public override void Speak() { Console.WriteLine($"{Name} says: {Name}!"); }

	public Pokemon Evolve() {
		Pokemon newInst = new Charmeleon(Attacks);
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

internal class Charmeleon : GrassPokemon, IEvolvable {
	public Charmeleon(List<Attack> attacks) : base(attacks) { }
	public override string? Name { get; set; } = "Charmeleon";
	public override void Speak() { Console.WriteLine($"{Name} says: {Name}!"); }

	public Pokemon Evolve() {
		Pokemon newInst = new Charizard(Attacks);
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

internal sealed class Charizard : GrassPokemon {
	public Charizard(List<Attack> attacks) : base(attacks) { }
	public override string? Name { get; set; } = "Charizard";
	public override void Speak() { Console.WriteLine($"{Name} says: {Name}!"); }
}
