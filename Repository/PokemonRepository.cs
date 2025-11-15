using Microsoft.EntityFrameworkCore;
using PokemonReviewApp.Data;
using PokemonReviewApp.Interfaces;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Repository
{
    public class PokemonRepository : IPokemonRepository
    {
        private readonly DataContext _context;
        public PokemonRepository(DataContext context)
        {
            _context = context;

        }

        public Pokemon GetPokemon(int id)
        {
            return _context.Pokemons
                .Include(p => p.PokemonOwners)
                    .ThenInclude(po => po.Owner)
                .Include(p => p.PokemonCategories)
                    .ThenInclude(pc => pc.Category)
                .FirstOrDefault(p => p.Id == id);
        }

        public Pokemon GetPokemon(string name)
        {
            return _context.Pokemons
                .Include(p => p.PokemonOwners)
                    .ThenInclude(po => po.Owner)
                .Include(p => p.PokemonCategories)
                    .ThenInclude(pc => pc.Category)
                .FirstOrDefault(p => p.Name == name);
        }

        //public Pokemon GetPokemon(int id)
        //{
        //    return _context.Pokemons.Where(p => p.Id == id).FirstOrDefault();
        //}

        //public Pokemon GetPokemon(string name)
        //{
        //    return _context.Pokemons.Where(p => p.Name == name).FirstOrDefault();
        //}

        public decimal GetPokemonRating(int pokeId)
        {
            var review = _context.Reviews.Where(p => p.Pokemon.Id == pokeId);
            if (review.Count() <= 0)
                return 0;
            return ((decimal)review.Sum(r => r.Rating) / review.Count());
        }

        //public ICollection<Pokemon> GetPokemons()
        //{
        //    return _context.Pokemons.OrderBy(p => p.Id).ToList();


        //}
        public ICollection<Pokemon> GetPokemons()
        {
            return _context.Pokemons
                .Include(p => p.PokemonOwners)
                    .ThenInclude(po => po.Owner)
                .Include(p => p.PokemonCategories)
                    .ThenInclude(pc => pc.Category)
                .OrderBy(p => p.Id)
                .ToList();
        }

        public bool PokemonExists(int pokeId)
        {
            return _context.Pokemons.Any(p => p.Id == pokeId);
        }
        //CRUD METHODS 

        //public bool CreatePokemon(int ownerId, int categoryId, Pokemon pokemon)
        //{
        //    var pokemonOwnerEntity = _context.Owners.Where(a => a.Id == ownerId).FirstOrDefault();
        //    var category = _context.Categories.Where(a => a.Id == categoryId).FirstOrDefault();

        //    var pokemonOwner = new PokemonOwner()
        //    {
        //        Owner = pokemonOwnerEntity,
        //        Pokemon = pokemon,
        //    };

        //    _context.Add(pokemonOwner);

        //    var pokemonCategory = new PokemonCategory()
        //    {
        //        Category = category,
        //        Pokemon = pokemon,
        //    };

        //    _context.Add(pokemonCategory);

        //    _context.Add(pokemon);

        //    return Save();
        //}
        public bool CreatePokemon(int ownerId, int categoryId, Pokemon pokemon)
        {
            var pokemonOwnerEntity = _context.Owners.FirstOrDefault(a => a.Id == ownerId);
            var category = _context.Categories.FirstOrDefault(a => a.Id == categoryId);

            if (pokemonOwnerEntity == null)
                throw new ArgumentException($"Owner with ID {ownerId} not found.");
            if (category == null)
                throw new ArgumentException($"Category with ID {categoryId} not found.");

            var pokemonOwner = new PokemonOwner
            {
                Owner = pokemonOwnerEntity,
                Pokemon = pokemon
            };

            var pokemonCategory = new PokemonCategory
            {
                Category = category,
                Pokemon = pokemon
            };

            _context.PokemonOwners.Add(pokemonOwner);
            _context.PokemonCategories.Add(pokemonCategory);
            _context.Pokemons.Add(pokemon);

            return Save();
        }
        public bool Save()
        {
            var saved = _context.SaveChanges();
            return saved > 0 ? true : false;
        }

        public bool UpdatePokemon(int ownerId, int categoryId, Pokemon pokemon)
        {
            // Récupérer le Pokémon actuel avec ses relations
            var existingPokemon = _context.Pokemons
                .Include(p => p.PokemonOwners)
                .Include(p => p.PokemonCategories)
                .FirstOrDefault(p => p.Id == pokemon.Id);

            if (existingPokemon == null)
                return false;

            existingPokemon.Name = pokemon.Name;
            existingPokemon.BirthDate = pokemon.BirthDate;

            _context.PokemonOwners.RemoveRange(existingPokemon.PokemonOwners);
            _context.PokemonCategories.RemoveRange(existingPokemon.PokemonCategories);

            var owner = _context.Owners.FirstOrDefault(o => o.Id == ownerId);
            var category = _context.Categories.FirstOrDefault(c => c.Id == categoryId);

            if (owner == null || category == null)
                return false;

            existingPokemon.PokemonOwners = new List<PokemonOwner>
    {
        new PokemonOwner { Owner = owner, Pokemon = existingPokemon }
    };

            existingPokemon.PokemonCategories = new List<PokemonCategory>
    {
        new PokemonCategory { Category = category, Pokemon = existingPokemon }
    };

            return Save();
        }


        public bool DeletePokemon(Pokemon pokemon)
        {
            _context.Remove(pokemon);
            return Save();
        }
        /* public bool DeletePokemon(Pokemon pokemon){}*/

    }
}
