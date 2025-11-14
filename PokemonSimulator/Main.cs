using PokemonSimulator.Helpers;

namespace PokemonSimulator;

public enum ElementType { Fire, Water, Grass };

internal struct AttackList {
	public static Attack flamethrower = new Attack("Flamethrower", ElementType.Fire, 12);
	public static Attack ember = new Attack("Ember", ElementType.Fire, 6);
	public static Attack ember2 = new LegendaryAttack(ember);

	public static Attack water1 = new Attack("Water gun", ElementType.Water, 6);
	public static Attack water2 = new Attack("Aqua Jet", ElementType.Water, 40);
	public static Attack water3 = new Attack("Aqua Jet2", ElementType.Water, 40);
	public static Attack water4 = new LegendaryAttack(water3);

	public static Attack grass1 = new Attack("Grass attack", ElementType.Grass, 1);
	public static Attack grass2 = new Attack("Grassing", ElementType.Grass, 6);
	public static Attack grass3 = new LegendaryAttack(grass2);
}

internal class Main {

	List<Pokemon> pokemons = new List<Pokemon>{
		new Charmander(new List<Attack> { AttackList.flamethrower, AttackList.ember, AttackList.ember2, }),
		new Squirtle(new List<Attack> { AttackList.water1, AttackList.water2, AttackList.water3, AttackList.water4, }),
		new Bulbasaur(new List<Attack> { AttackList.grass1, AttackList.grass2, AttackList.grass3, }),
		new Magmar(new List<Attack> { AttackList.flamethrower, AttackList.ember, AttackList.grass1, }),
		new Eevee(new List<Attack> { AttackList.water1, AttackList.grass1, AttackList.flamethrower, AttackList.ember2, }),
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
					if (ans > 0) ActionMenu(ans - 1);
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
			pokemon = pokemon.RaiseLevel();
			pokemon.Speak();
			if (allAttacks) for (int j = 0; j < pokemon.Attacks.Count; j++) { pokemon.Attacks[j].Use(pokemon.Level); }
			else pokemon.Attack();
			if (pokemon is IEvolvable evolvablePokemon) pokemon = evolvablePokemon.Evolve();
			if (pokemon is IEvolvable) {
				string? name = pokemon.Name;
				while (name != null && name != pokemon.Name) pokemon = pokemon.RaiseLevel();
			}
			pokemon.Speak();
			pokemons[i] = pokemon;
		}
	}

	void AddPokemonMenu() {
		int ans = Util.PromptValidInt(new string[] {
			"1. Charmander",
			"2. Squirtle",
			"3. Bulbasaur",
			"4. Magmar",
			"5. Eevee",
			"6. InvalidPokemon",
			"0. Return to main menu",
		}, 0, 5, new Dictionary<char, int> { { 'q', 0 }, });
		switch (ans) {
			case 1: pokemons.Add(new Charmander(new List<Attack> { AttackList.flamethrower, AttackList.ember, AttackList.ember2, })); break;
			case 2: pokemons.Add(new Squirtle(new List<Attack> { AttackList.water1, AttackList.water2, AttackList.water3, AttackList.water4, })); break;
			case 3: pokemons.Add(new Bulbasaur(new List<Attack> { AttackList.grass1, AttackList.grass2, AttackList.grass3, })); break;
			case 4: pokemons.Add(new Magmar(new List<Attack> { AttackList.flamethrower, AttackList.ember, AttackList.grass1, })); break;
			case 5: pokemons.Add(new Eevee(new List<Attack> { AttackList.water1, AttackList.grass1, AttackList.flamethrower, AttackList.ember2, })); break;
			case 6: pokemons.Add(new InvalidPokemon(new List<Attack> { AttackList.flamethrower, AttackList.ember, })); break;
			default: break;
		}
	}

	void ActionMenu(int index) {
		while (true) {
			Pokemon pokemon = pokemons[index];
			Dictionary<string, Action> actionMap = new Dictionary<string, Action>{
				{ "Attack", ()=> pokemon.Attack() },
				{ "RandomAttack", ()=> pokemon.RandomAttack() },
				{ "RaiseLevel", ()=> pokemons[index]=pokemon.RaiseLevel() },
				{ "PrintAttacks", ()=> PrintAttacks(pokemon) },
			};
			if (pokemon is IEvolvable evolvablePokemon) actionMap.Add("Evolve", () => { pokemons[index] = evolvablePokemon.Evolve(); });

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

