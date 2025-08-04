//using AutoMapper;
//using Library.Core.DTOs;
//using Library.Core.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Library.Core.Mapping
//{
//    public class MappingProfile : Profile
//    {
//        public MappingProfile()
//        {
//            CreateMap<CategoryDto, Category>().ReverseMap();
//            CreateMap<ClientDto, Client>().ReverseMap();
//            CreateMap<OrderDto, Order>()
//             .ForMember(dest => dest.Books, opt => opt.MapFrom(src => src.Books)).ReverseMap(); ;

//           // CreateMap<BookDto, Book>().ReverseMap();
//            CreateMap<Node, NodeDto>()
//           .ForMember(dest => dest.Up, opt => opt.MapFrom(src => src.Up))
//           .ForMember(dest => dest.Down, opt => opt.MapFrom(src => src.Down))
//           .ForMember(dest => dest.Left, opt => opt.MapFrom(src => src.Left))
//           .ForMember(dest => dest.Right, opt => opt.MapFrom(src => src.Right))
//           .ReverseMap();


//             CreateMap<Book,BookDto>().ForMember(dest => dest.fileImage, src => src.MapFrom(s => convert(s.ImageUrl).Result));
//            CreateMap<BookDto, Book>().ForMember(dest => dest.ImageUrl, src => src.MapFrom(s => s.fileImage.FileName.ToString()));
//        }
//        public async Task<string> convert(string url)
//        {
//            if (url!=null)
//            {
//                var path = Path.Combine(Environment.CurrentDirectory + "\\Images\\", url); 
//                byte[] bytes=System.IO.File.ReadAllBytes(path);
//                string imageBase64=Convert.ToBase64String(bytes);
//                string image = string.Format("data:image/jpg;base64,{0}", imageBase64);
//                return image;
//            }
//            return null;
//        }
//    }
//}

using AutoMapper;
using Library.Core.DTOs;
using Library.Core.Models;
using System.IO;
using System;

namespace Library.Core.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CategoryDto, Category>().ReverseMap();
            CreateMap<ClientDto, Client>().ReverseMap();
            CreateMap<BookToOrderDto, Book>().ReverseMap();
            CreateMap<NodeSummaryDto,Node>().ReverseMap();
            CreateMap<OrderDto, Order>().ForMember(dest => dest.Books, opt => opt.MapFrom(src => src.Books)).ReverseMap();
            CreateMap<Node, NodeDto>()
                .ForMember(dest => dest.Up, opt => opt.MapFrom(src => src.Up))
                .ForMember(dest => dest.Down, opt => opt.MapFrom(src => src.Down))
                .ForMember(dest => dest.Left, opt => opt.MapFrom(src => src.Left))
                .ForMember(dest => dest.Right, opt => opt.MapFrom(src => src.Right))
                .ReverseMap();

            CreateMap<Book, BookDto>()
            .ForMember(dest => dest.fileImage, opt => opt.MapFrom(src => ConvertImageToBase64(src.ImageUrl)));

            CreateMap<BookDto, Book>();
        }

        public string ConvertImageToBase64(string imageUrl)
        {
            if (imageUrl != null)
            {
                var path = Path.Combine(Environment.CurrentDirectory + "\\Images\\", imageUrl);
                byte[] bytes = File.ReadAllBytes(path);
                return Convert.ToBase64String(bytes);
            }
            return null;
        }
    }
}
