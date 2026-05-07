using AutoMapper;
using LMS.BLL.Models;
using LMS.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Mapper
{
    public class DomainProfile : Profile
    {
        public DomainProfile()
        {
            CreateMap<Category,CategoryDTO>().ReverseMap();
            CreateMap<Book,BookDto>().ReverseMap();
            CreateMap<Member,MemberDTO>().ReverseMap();
            CreateMap<ReservationTransaction, ReservationTransactionDTO>().ReverseMap();
            CreateMap<BorrowTransaction, BorrowTransactionDTO>().ReverseMap();
        }
    }
}
