namespace PokemonSimulator;

internal class InvalidPokemon : FirePokemon {
	public InvalidPokemon(List<Attack> attacks) : base(attacks) { }

	public override string? Name { get; set; } = "a";
	public override int Level { get; set; } = 0;

	public override void Speak() { Console.WriteLine($"{Name} says: Err err!"); }
}
