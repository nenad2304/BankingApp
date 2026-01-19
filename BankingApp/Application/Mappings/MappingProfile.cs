using AutoMapper;
using BankingApp.Application.DTOs;
using BankingApp.Domain.Entities;

namespace BankingApp.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateAccountRequest, Customer>()
                     .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
                     .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth))
                     .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName));

            CreateMap<CreateAccountRequest, Account>()
                     .ForMember(dest => dest.InitialDeposit, opt => opt.MapFrom(src => src.InitialDeposit));

            CreateMap<Customer, CreateAccountResponse>()
                   .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
                   .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth))
                   .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address))
                   .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.Id))
                   .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName));

            CreateMap<Account, CreateAccountResponse>()
                   .ForMember(dest => dest.AccountNumber, opt => opt.MapFrom(src => src.AccountNumber))
                   .ForMember(dest => dest.Balance, opt => opt.MapFrom(src => src.Balance))
                   .ForMember(dest => dest.AccountId, opt => opt.MapFrom(src => src.Id))
                   .ForMember(dest => dest.InitialDeposit, opt => opt.MapFrom(src => src.InitialDeposit));

            CreateMap<Account, AllAccountsResponse>()
                   .ForMember(dest => dest.AccountNumber, opt => opt.MapFrom(src => src.AccountNumber))
                   .ForMember(dest => dest.Balance, opt => opt.MapFrom(src => src.Balance));

            CreateMap<Account, AccountResponse>()
                   .ForMember(dest => dest.AccountNumber, opt => opt.MapFrom(src => src.AccountNumber))
                   .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                   .ForMember(dest => dest.Balance, opt => opt.MapFrom(src => src.Balance));

        } 
    }
}
