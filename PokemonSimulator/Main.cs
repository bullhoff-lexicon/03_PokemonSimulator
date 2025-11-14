using PokemonSimulator.Helpers;

namespace PokemonSimulator;

public enum ElementType { Fire, Water, Grass };

internal class Attack {
	public string Name { get; set; }
	public ElementType Type { get; set; }
	public int BasePower { get; set; }

	public string TypeStyle { get { return "\x1b[48;2;5;5;5m" + Type switch { ElementType.Fire => "\x1b[38;2;255;50;50m", ElementType.Water => "\x1b[38;2;50;50;255m", ElementType.Grass => "\x1b[38;2;50;255;50m", _ => "" }; } }

	public Attack(string name, ElementType type, int basePower) => (Name, Type, BasePower) = (name, type, basePower);

	public virtual void Use(int level) {
		Console.WriteLine($"{Name} hit with a total power of {TypeStyle}{(BasePower + level)}\x1b[0m");
	}
};

internal class LegendaryAttack : Attack {
	public LegendaryAttack(Attack attack) : base(attack.Name, attack.Type, attack.BasePower) { }
	public override void Use(int level) {
		Console.WriteLine($"{Name} Unleashes its potential with total power {TypeStyle}{(BasePower + level * 2)}\x1b[0m");
	}
}

internal abstract class Pokemon {
	static Random rnd = new Random();
	public virtual string? Name { get; set; }
	public virtual int Level { get; set; } = 1;
	public virtual ElementType Type { get; set; }
	public List<Attack> Attacks { get; } = new List<Attack>();

	public Pokemon(List<Attack> attacks) { Attacks = attacks; ValidateFields(); }

	public void ValidateFields() {
		var exceptions = new List<Exception>();
		if (Name == null || Name?.Length < 2 || Name?.Length > 15) exceptions.Add(new Exception($"Name has to be 2-15 characters. Name='{Name}'"));
		if (Level < 1 || Level > int.MaxValue) exceptions.Add(new Exception($"Level has to be 1 or higher. Level='{Level}'"));
		if (exceptions.Any()) throw new AggregateException("Invalid Pokemon properties.", exceptions);
	}

	public void RandomAttack() {
		int index = rnd.Next(Attacks.Count);
		Attacks[index].Use(Level);
	}

	public void Attack() {
		if (Attacks.Count == 0) return;
		for (int i = 0; i < Attacks.Count; i++) Console.WriteLine($"{i + 1}. {Attacks[i].Name}");
		int ans = Util.PromptValidInt($"{Style.PromptInstruction} Select attack number: {Style.Reset}", 1, Attacks.Count);
		if (ans == 0) return;
		Attacks[ans - 1].Use(Level);
	}

	public virtual void RaiseLevel() {
		Level++;
		Console.WriteLine($"Leveled up to {Level}!");
	}

	public virtual void Speak() {
		Console.WriteLine($"{Name} says: Mu mu!");
	}

}

internal abstract class FirePokemon : Pokemon {
	public override ElementType Type { get; set; } = ElementType.Fire;
	public FirePokemon(List<Attack> attacks) : base(attacks) { }
}
internal abstract class WaterPokemon : Pokemon {
	public override ElementType Type { get; set; } = ElementType.Water;
	public WaterPokemon(List<Attack> attacks) : base(attacks) { }
}
internal abstract class GrassPokemon : Pokemon {
	public override ElementType Type { get; set; } = ElementType.Grass;
	public GrassPokemon(List<Attack> attacks) : base(attacks) { }
}

public interface IEvolvable {
	int Evolution { get; set; }
	string[] Evolutions { get; set; }
	void Evolve();
};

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

internal class Squirtle : WaterPokemon, IEvolvable {
	public Squirtle(List<Attack> attacks) : base(attacks) { }

	public int Evolution { get; set; } = 0;
	public string[] Evolutions { get; set; } = { "Squirtle", "Wartortle", "Blastoise" };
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

internal class Bulbasaur : GrassPokemon, IEvolvable {
	public Bulbasaur(List<Attack> attacks) : base(attacks) { }

	public int Evolution { get; set; } = 0;
	public string[] Evolutions { get; set; } = { "Bulbasaur", "Ivysaur", "Venusaur" };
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

internal class Magmar : FirePokemon {
	public Magmar(List<Attack> attacks) : base(attacks) { }

	public override string? Name { get; set; } = "Magmar";

	public override void Speak() { Console.WriteLine($"{Name} says: Mås!"); }
}

internal class InvalidPokemon : FirePokemon {
	public InvalidPokemon(List<Attack> attacks) : base(attacks) { }

	public override string? Name { get; set; } = "a";
	public override int Level { get; set; } = 0;

	public override void Speak() { Console.WriteLine($"{Name} says: Err err!"); }
}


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

