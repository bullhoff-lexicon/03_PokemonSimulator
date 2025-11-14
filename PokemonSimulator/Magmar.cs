namespace PokemonSimulator;

internal class Magmar : FirePokemon {
	public Magmar(List<Attack> attacks) : base(attacks) { }

	public override string? Name { get; set; } = "Magmar";

	public override void Speak() { Console.WriteLine($"{Name} says: Mås!"); }
}
