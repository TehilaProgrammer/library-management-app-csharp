using AutoMapper;
using Library.Core.Models;
using LibraryAPI.Models.Book;
using LibraryAPI.Models.Category;
using LibraryAPI.Models.Client;
using LibraryAPI.Models.Order;

namespace LibraryAPI.Mapping
{
    public class PostModelMappingProfile:Profile
    {
        public PostModelMappingProfile() {
            CreateMap<BookPostModel,Book>().ForMember(dest => dest.ImageUrl, src => src.MapFrom(s => s.File.FileName.ToString()));

            CreateMap<CategoryPostModel, Category>();
            CreateMap<ClientPostModel, Client>();
            CreateMap<OrderPostModel, Order>();
            CreateMap<BookPutModel, Book>();
            CreateMap<ClientPutModel,Client>();
            CreateMap<OrderPutModel, Order>();
        }
    }
}
