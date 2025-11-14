using PokemonSimulator.Helpers;

namespace PokemonSimulator;

internal abstract class Pokemon {
	public static Random rnd = new Random();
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

	public virtual Pokemon RaiseLevel() {
		Level++;
		Console.WriteLine($"Leveled up to {Level}!");
		return this;
	}

	public virtual void Speak() {
		Console.WriteLine($"{Name} says: Mu mu!");
	}

}
