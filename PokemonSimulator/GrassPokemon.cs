namespace PokemonSimulator;

internal abstract class GrassPokemon : Pokemon {
	public override ElementType Type { get; set; } = ElementType.Grass;
	public GrassPokemon(List<Attack> attacks) : base(attacks) { }
}
