namespace PokemonSimulator;

internal abstract class WaterPokemon : Pokemon {
	public override ElementType Type { get; set; } = ElementType.Water;
	public WaterPokemon(List<Attack> attacks) : base(attacks) { }
}
