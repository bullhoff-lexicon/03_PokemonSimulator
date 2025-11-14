
namespace PokemonSimulator.Helpers {
	public static class Util {

		private static char getChar() {
			Console.Write($"{Style.PromptChar} ");
			char chr = Console.ReadKey().KeyChar;
			Console.WriteLine($" {Style.Reset}");
			return chr;
		}

		public static int PromptValidInt(string prompt = "", int min = int.MinValue, int max = int.MaxValue, Dictionary<char, int>? charMap = null) {
			int result;
			while (true) {
				Console.Write(prompt);
				if (min >= 0 && max < 10) {
					char chr = getChar();
					if (charMap != null && charMap.ContainsKey(chr)) return charMap[chr];
					if (int.TryParse(chr.ToString(), out result) && result >= min && result <= max) return result;
				} else if (int.TryParse(Console.ReadLine(), out result) && result >= min && result <= max) {
					return result;
				}
				Console.Write(Messages.TryAgainMessage);
			}
		}
		public static int PromptValidInt(string[] prompt, int min = int.MinValue, int max = int.MaxValue, Dictionary<char, int>? charMap = null) {
			int result;
			while (true) {
				for (int i = 0; i < prompt.Length; i++) Console.WriteLine(prompt[i]);
				if (min >= 0 && max < 10) {
					char chr = getChar();
					if (charMap != null && charMap.ContainsKey(chr)) return charMap[chr];
					if (int.TryParse(chr.ToString(), out result) && result >= min && result <= max) return result;
				} else if (int.TryParse(Console.ReadLine(), out result) && result >= min && result <= max) {
					return result;
				}
				Console.Write(Messages.TryAgainMessage);
			}
		}



		// public static string PromptString(string prompt = "") {
		// 	Console.Write(prompt);
		// 	return Console.ReadLine() ?? string.Empty;
		// }
		// public static string PromptString(string[] prompt) {
		// 	for (int i = 0; i < prompt.Length; i++) Console.WriteLine(prompt[i]);
		// 	return Console.ReadLine() ?? string.Empty;
		// }



		// public static char PromptChar(string prompt = "") {
		// 	Console.Write(prompt);
		// 	char chr = getChar();
		// 	return char.ToLower(chr);
		// }
		// public static char PromptChar(string[] prompt) {
		// 	for (int i = 0; i < prompt.Length; i++) Console.WriteLine(prompt[i]);
		// 	char chr = getChar();
		// 	return char.ToLower(chr);
		// }

	}
}
