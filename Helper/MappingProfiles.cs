using AutoMapper;
using PokemonReviewApp.Dto;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Helper
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            // Pokemon to PokemonDto
            CreateMap<Pokemon, PokemonDto>()
                .ForMember(dest => dest.Owners, opt => opt.MapFrom(src => src.PokemonOwners.Select(po => po.Owner)))
                .ForMember(dest => dest.Categories, opt => opt.MapFrom(src => src.PokemonCategories.Select(pc => pc.Category)));

            // PokemonDto to Pokemon
            CreateMap<PokemonDto, Pokemon>()
                .ForMember(dest => dest.PokemonOwners, opt => opt.Ignore())
                .ForMember(dest => dest.PokemonCategories, opt => opt.Ignore())
                .ForMember(dest => dest.Reviews, opt => opt.Ignore());

            // Owner to OwnerDto
            CreateMap<Owner, OwnerDto>()
                .ForMember(dest => dest.CountryId, opt => opt.MapFrom(src => src.Country != null ? src.Country.Id : 0))
                .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.Country != null ? src.Country.Name : "N/A"));

            // OwnerDto to Owner
            CreateMap<OwnerDto, Owner>()
                .ForMember(dest => dest.Country, opt => opt.Ignore()); // Ignore Country navigation property

            // Other mappings
            CreateMap<Category, CategoryDto>();
            CreateMap<CategoryDto, Category>();
            CreateMap<Country, CountryDto>();
            CreateMap<CountryDto, Country>();
            CreateMap<Review, ReviewDto>();
            CreateMap<ReviewDto, Review>();
            CreateMap<Reviewer, ReviewerDto>();
            CreateMap<ReviewerDto, Reviewer>();
        }
    }


    //    public MappingProfiles() 
    //    {
    //        CreateMap<Pokemon, PokemonDto>();
    //        CreateMap<PokemonDto, Pokemon>();
    //        CreateMap<Category,CategoryDto>();
    //        CreateMap<CategoryDto, Category>();
    //        CreateMap<Country, CountryDto>();
    //        CreateMap<CountryDto, Country>();
    //        CreateMap<Owner, OwnerDto>();
    //        CreateMap<OwnerDto, Owner>();
    //        CreateMap<Review,ReviewDto>();
    //        CreateMap<ReviewDto, Review>();
    //        CreateMap<Reviewer,ReviewerDto>();
    //        CreateMap<ReviewerDto, Reviewer>();

    //    }
    //}
}
