namespace PokemonSimulator;

internal abstract class FirePokemon : Pokemon {
	public override ElementType Type { get; set; } = ElementType.Fire;
	public FirePokemon(List<Attack> attacks) : base(attacks) { }
}
