namespace PokemonSimulator;

public interface IEvolvable {
	int Evolution { get; set; }
	string[] Evolutions { get; set; }
	void Evolve();
};
