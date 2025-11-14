
namespace PokemonSimulator.Helpers {
	public static class Style {

		public const string Reset = "\x1b[0m";

		public const string Italic = "\x1b[3m";
		public static string I { get { return Italic; } }

		public const string Bold = "\x1b[1m";
		public static string B { get { return Bold; } }

		public const string PromptInstruction = Italic + Bold;

		public const string PromptChar = "\x1b[48;2;255;255;0m\x1b[38;2;0;0;0m";


		public const string TitlePokemon = "\x1b[38;2;55;255;155m\x1b[48;2;50;50;50m";
		public const string TitleAttack = "\x1b[38;2;55;155;255m\x1b[48;2;50;50;50m";

	}
}
