namespace PokemonSimulator;

internal class Charmander : FirePokemon, IEvolvable {
	public Charmander(List<Attack> attacks) : base(attacks) { }

	public int Evolution { get; set; } = 0;
	public string[] Evolutions { get; set; } = { "Charmander", "Charmeleon", "Charizard" };
	public override string? Name { get { return Evolutions[Evolution]; } }

	public void Evolve() {
		if (Evolution + 1 >= Evolutions.Length) { Console.WriteLine($"{Name} cant evolve more."); return; }
		Level += 10;
		Console.WriteLine($"{Evolutions[Evolution]} is evolving... Now it is {Evolutions[Evolution + 1]} and it's level {Level}");
		Evolution++;
	}

	private int _evolveAtLevel = 16;
	public override void RaiseLevel() {
		Level++;
		Console.WriteLine($"Leveled up to {Level}!");
		if (Evolution < Evolutions.Length - 1 && Level % _evolveAtLevel == 0) Evolve();
	}

	public override void Speak() { Console.WriteLine($"{Name} says: {Name}!"); }

}
