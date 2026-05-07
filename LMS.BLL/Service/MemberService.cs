using AutoMapper;
using LMS.BLL.Models;
using LMS.BLL.Repository;
using LMS.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Service
{
    public class MemberService : IMemberService
    {
        private readonly IGenericRepository<Member> _genericRepository;
        private readonly IMapper _mapper;

        public MemberService(IGenericRepository<Member> genericRepository , IMapper mapper)
        {
            _genericRepository = genericRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MemberDTO>> GetAllMembers()
        {
            IEnumerable<Member> collection = await _genericRepository.GetAllAsync(cat => cat.IsActive == true);
            var result = _mapper.Map<IEnumerable< MemberDTO>>(collection);
            return result;
        }

        public async Task<MemberDTO> GetMemberBy(int id)
        {
            Member member = await _genericRepository.GetByAsync(cat => cat.Id == id && cat.IsActive == true);
            var result = _mapper.Map<MemberDTO>(member);
            return result;
        }
        public async Task CreateMember(MemberDTO model)
        {
            var member = _mapper.Map<Member>(model);
            bool result = _genericRepository.create(member);
            if (result) 
            {
               await _genericRepository.saveAsync();
            }
            return;

        }
        public async Task UpdateMember(MemberDTO model)
        {
            var member = _mapper.Map<Member>(model);
            bool result = _genericRepository.update(member);
            if (result)
            {
                await _genericRepository.saveAsync();
            }
            return;
        }

        public async Task DeleteMember(MemberDTO model)
        {
            var member = _mapper.Map<Member>(model);
            bool result = _genericRepository.delete(member);
            if (result)
            {
                await _genericRepository.saveAsync();
            }
            return;
        }

    }
    public interface IMemberService
    {
        public Task<IEnumerable<MemberDTO>> GetAllMembers();
        public Task<MemberDTO> GetMemberBy(int id);
        public Task CreateMember(MemberDTO model);
        public Task UpdateMember(MemberDTO model);
        public Task DeleteMember(MemberDTO model);
    }
}
