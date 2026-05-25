using AutoMapper;
using Library_management.Models;
using Library_management.DTOs;

namespace Library_management.Helpers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Book Mapping
            // Book মডেল থেকে BookReadDto তে রূপান্তর
            CreateMap<Book, BookReadDto>()
                .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author.FullName))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));

            // BookCreateDto থেকে Book মডেলে রূপান্তর (ছবি হ্যান্ডেল করার জন্য এটি লাগবে)
            CreateMap<BookCreateDto, Book>()
                .ForMember(dest => dest.Picture, opt => opt.Ignore()); // ছবি আমরা ম্যানুয়ালি সার্ভিস দিয়ে সেভ করবো

            // Author & Category Mapping
            CreateMap<Author, AuthorDto>().ReverseMap();
            CreateMap<Category, CategoryDto>().ReverseMap();

            // Borrowing Mapping
            CreateMap<BookBorrow, BorrowReadDto>();
        }
    }
}