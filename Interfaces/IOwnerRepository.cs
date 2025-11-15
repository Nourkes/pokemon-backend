using PokemonReviewApp.Models;
using System.Collections;

namespace PokemonReviewApp.Interfaces
{
    public interface IOwnerRepository
    {
        Owner GetOwner(int ownerId);
        ICollection<Owner> GetOwners();
        ICollection<Owner> GetOwnerOfPokemon(int pokeId);
        ICollection<Pokemon> GetPokemonByOwner(int ownerId);
        bool OwnerExists(int ownerId);

        //CRUD METHOD 
        bool CreateOwner(Owner owner);
        bool UpdateOwner(Owner owner);
        bool DeleteOwner(Owner owner);
        bool Save();
    }
}
