using PokemonSimulator.Helpers;

namespace PokemonSimulator;

public enum ElementType { Fire, Water, Grass };


internal class Main {
	static Attack flamethrower = new Attack("Flamethrower", ElementType.Fire, 12);
	static Attack ember = new Attack("Ember", ElementType.Fire, 6);
	static Attack ember2 = new LegendaryAttack(ember);

	static Attack water1 = new Attack("Water gun", ElementType.Water, 6);
	static Attack water2 = new Attack("Aqua Jet", ElementType.Water, 40);
	static Attack water3 = new Attack("Aqua Jet2", ElementType.Water, 40);
	static LegendaryAttack water4 = new LegendaryAttack(water3);

	static Attack grass1 = new Attack("Grass attack", ElementType.Grass, 1);
	static Attack grass2 = new Attack("Grassing", ElementType.Grass, 6);
	static LegendaryAttack grass3 = new LegendaryAttack(grass2);

	List<Pokemon> pokemons = new List<Pokemon>{
		new Charmander(new List<Attack> { flamethrower, ember,ember2, }),
		new Squirtle(new List<Attack> { water1, water2, water3,water4, }),
		new Bulbasaur(new List<Attack> { grass1, grass2, grass3, }),
		new Magmar(new List<Attack> { flamethrower, ember,grass1, }),
	};

	public void Run() {
		ShowMainMenu();
	}

	void ShowMainMenu() {
		while (true) {
			int opt = Util.PromptValidInt(new string[] {
				"1. Run as instructed",
				"2. Run as instructed (all attacks)",
				"3. Add pokemon",
				"4. Handle pokemon",
				"5. PrintPokemons",
				"0. Quit",
			}, 0, 5, new Dictionary<char, int> { { 'q', 0 }, });
			Console.WriteLine();
			switch (opt) {
				case 1:
					RunAsInstructed();
					break;
				case 2:
					RunAsInstructed(true);
					break;
				case 3:
					AddPokemonMenu();
					break;
				case 4: {
					for (int i = 0; i < pokemons.Count; i++) Console.WriteLine($"{i + 1}. {pokemons[i].Name}");
					Console.WriteLine("0. Return to main menu");
					var ans = Util.PromptValidInt($"{Style.PromptInstruction} Pick pokemon: {Style.Reset}", 0, pokemons.Count, new Dictionary<char, int> { { 'q', 0 }, });
					if (ans > 0) ActionMenu(pokemons[ans - 1]);
					break;
				}
				case 5:
					PrintPokemons();
					break;
				default:
					return;
			}
			Console.WriteLine();
		}
	}

	void PrintPokemons() {
		for (int i = 0; i < pokemons.Count; i++) {
			Console.Write("{0}.", (i + 1));
			PrintPokemon(pokemons[i]);
		}
	}
	void PrintPokemon(Pokemon pokemon) {
		Console.Write("{0} {1,-10} \x1b[0m {2,-8} Level: {3,-3}   ", Style.TitlePokemon, pokemon.Name, pokemon.Type, pokemon.Level);
		PrintAttacks(pokemon, oneLine: true);
		Console.WriteLine();
	}
	void PrintAttacks(Pokemon pokemon, bool oneLine = false) {
		for (int i = 0; i < pokemon.Attacks.Count; i++) {
			var attack = pokemon.Attacks[i];
			string legendaryStyle = (attack is LegendaryAttack) ? "\x1b[48;2;5;5;5m\x1b[38;2;255;150;0m" : "";
			if (oneLine) Console.Write("{0}{1}\x1b[0m:{2}{3}\x1b[0m   ", attack.TypeStyle, attack.Name, legendaryStyle, attack.BasePower);
			else Console.WriteLine("{0} {1,-12} \x1b[0m Type: {2}{3,-8}\x1b[0m BasePower:{4} {5} \x1b[0m", Style.TitleAttack, attack.Name, attack.TypeStyle, attack.Type, legendaryStyle, attack.BasePower);
		}
	}

	void RunAsInstructed(bool allAttacks = false) {
		for (int i = 0; i < pokemons.Count; i++) {
			var pokemon = pokemons[i];
			Console.WriteLine($"{Style.TitlePokemon} {pokemon.Name} {Style.Reset}");
			pokemon.RaiseLevel();
			pokemon.Speak();
			if (allAttacks) for (int j = 0; j < pokemon.Attacks.Count; j++) { pokemon.Attacks[j].Use(pokemon.Level); }
			else pokemon.Attack();
			if (pokemon is IEvolvable evolvablePokemon) {
				evolvablePokemon.Evolve();
				while (evolvablePokemon.Evolutions.Length > 2 && evolvablePokemon.Evolution < 2) pokemon.RaiseLevel();
			}
			pokemon.Speak();
		}
	}

	void AddPokemonMenu() {
		int ans = Util.PromptValidInt(new string[] {
			"1. Charmander",
			"2. Squirtle",
			"3. Bulbasaur",
			"4. Magmar",
			"5. InvalidPokemon",
			"0. Return to main menu",
		}, 0, 5, new Dictionary<char, int> { { 'q', 0 }, });
		switch (ans) {
			case 1: pokemons.Add(new Charmander(new List<Attack> { flamethrower, ember, })); break;
			case 2: pokemons.Add(new Squirtle(new List<Attack> { water1, water2, water3, })); break;
			case 3: pokemons.Add(new Bulbasaur(new List<Attack> { grass1, grass2, })); break;
			case 4: pokemons.Add(new Magmar(new List<Attack> { flamethrower, ember, })); break;
			case 5: pokemons.Add(new InvalidPokemon(new List<Attack> { flamethrower, ember, })); break;
			default: break;
		}
	}

	void ActionMenu(Pokemon pokemon) {
		Dictionary<string, Action> actionMap = new Dictionary<string, Action>{
			{ "Attack", ()=> pokemon.Attack() },
			{ "RandomAttack", ()=> pokemon.RandomAttack() },
			{ "RaiseLevel", ()=> pokemon.RaiseLevel() },
			{ "PrintAttacks", ()=> PrintAttacks(pokemon) },
		};
		if (pokemon is IEvolvable evolvablePokemon) actionMap.Add("Evolve", () => { evolvablePokemon.Evolve(); });
		while (true) {
			Console.WriteLine();
			PrintPokemon(pokemon);
			int i = 0;
			foreach (var (key, value) in actionMap) {
				Console.WriteLine($"{i + 1}. {key}");
				i++;
			}
			Console.WriteLine("0. Return to main menu");
			int ans = Util.PromptValidInt($"{Style.PromptInstruction} Pick action number: {Style.Reset}", 0, actionMap.Count, new Dictionary<char, int> { { 'q', 0 }, });
			if (ans == 0) break;
			var (_, func) = actionMap.ElementAt(ans - 1);
			func();
		}
	}
}

