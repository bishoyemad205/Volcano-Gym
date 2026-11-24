using AutoMapper;
using Microsoft.Data.SqlClient;
using PaymentEntity = PowerFitness.DAL.Entities.Payment;
using PowerFitess.BLL.Dtos.AttendsDTO;
using PowerFitess.BLL.Dtos.BookingDTO;
using PowerFitess.BLL.Dtos.HealthProfileDTO;
using PowerFitess.BLL.Dtos.HealthRecordDTO;
using PowerFitess.BLL.Dtos.MembeDTO;
using PowerFitess.BLL.Dtos.MemberShipDTO;
using PowerFitess.BLL.Dtos.PaymentDTO;
using PowerFitess.BLL.Dtos.SessionDTO;
using PowerFitess.BLL.Dtos.TrainerDto;
using powerFitness.DAL.Entities;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Utilits
{
    public class MappingProfil : Profile
    {
        public MappingProfil()
        {
            MappMember();
            MapperMemberShip();
            MapperPlan();
            MapperBooking();
            MapperAttendBooking();
            MapperTrainer();
            MapperPayment();

        }

        private void MappMember()
        {

            CreateMap<Member, MemberDTO>()
                 .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                 .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                 .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                 .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth))
                 .ForMember(dest => dest.Photo, opt => opt.MapFrom(src => src.Photo))
                 .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                 .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                 .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                 .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.PhoneNumber))
                 .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
                 .ForMember(dest => dest.Goal, opt => opt.MapFrom(src => src.Goals))
                 .ReverseMap();

            /*=============================CreateMember=========================================*/

            CreateMap<CreateMemberDTO, Member >()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Photo, opt => opt.MapFrom(src => src.Photo))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                   .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address

                   {
                       BuildingNumber = src.BuildingNumber,
                         City = src.City,
                         Street = src.Street
                    }))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirthDay))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
                .ForMember(dest => dest.Goals, opt => opt.MapFrom(src => src.Goal))
                .ReverseMap();

            /*=============================UpDateMember=========================================*/

            CreateMap<Member, UpDateMemberDTO>()
              .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
              .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
              .ForMember(dest => dest.Photo, opt => opt.MapFrom(src => src.Photo))
              .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.PhoneNumber))
              .ForPath(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
              .ForPath(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
              .ForPath(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
              .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth))
              .ForMember(dest => dest.Goal, opt => opt.MapFrom(src => src.Goals))
              .ReverseMap();

            /*=============================HealthProfile=========================================*/

            CreateMap<HealthProfile, HealthProfileDTo>()
                 .ForMember(dest => dest.BloodType, opt => opt.MapFrom(src => src.BloodType))
                 .ForMember(dest => dest.Injuries, opt => opt.MapFrom(src => src.Injuries))
                 .ForMember(dest => dest.Note, opt => opt.MapFrom(src => src.Note))
                 .ReverseMap();

            /*=============================HealthRecord=========================================*/
            CreateMap<HealthRecord, HealthRecoedDTO>()
                 .ForMember(dest => dest.MeasuredAt, opt => opt.MapFrom(src => src.MeasuredAt))
                 .ForMember(dest => dest.BodyFatPercentage, opt => opt.MapFrom(src => src.BodyFatPercentage))
                 .ForMember(dest => dest.Note, opt => opt.MapFrom(src => src.Note))
                 .ForMember(dest => dest.Height, opt => opt.MapFrom(src => src.Height))
                 .ForMember(dest => dest.Weight, opt => opt.MapFrom(src => src.Weight))
                 .ReverseMap();


        }
        /*=============================MemberShip=========================================*/

        private void MapperMemberShip()
        {
            CreateMap<Membership , MemberShipDto>()
                .ForMember(dest => dest.MemberId , opt => opt.MapFrom(src => src.MemberId))
                .ForMember(dest => dest.PlanId, opt => opt.MapFrom(src => src.PlanId))
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.StartDate))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ReverseMap();

            /*============================= CreateMemberShip=========================================*/
            CreateMap<Membership, CreateMemberShipDTO>()
                .ForMember(dest => dest.PlanId, opt => opt.MapFrom(src => src.PlanId))
                .ForMember(dest => dest.MemberId, opt => opt.MapFrom(src => src.MemberId))
                .ReverseMap();
            /*=============================RenewalMemberShip=========================================*/
            CreateMap<Membership, RenewMemberShipDto>()
              .ForMember(dest => dest.PlanId, opt => opt.MapFrom(src => src.PlanId))
              .ReverseMap();

        }



        private void MapperPlan()
        {
            CreateMap<Session, SessionDto>()
             .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category.CategoryName))
             .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
             .ReverseMap();

            CreateMap<CreateSessionDto, Session>();

            CreateMap<UpDateSessionDto, Session>();

        }
        private void MapperBooking()
        {

            CreateMap<Booking, BookingDto>()
                  .ForPath(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                  .ForPath(dest => dest.sessionName, opt => opt.MapFrom(src => src.Session.Name))
                  .ForMember(dest => dest.BookedBy, opt => opt.MapFrom(src => src.BookedBy))
                  .ForPath(dest => dest.MemberPhoto, opt => opt.MapFrom(src => src.Member.Photo))
                  .ReverseMap();
            
        }

        private void MapperAttendBooking()
        { 
          CreateMap<Booking , AttendsDto>()
                   .ForMember(dest => dest.BookingId, opt => opt.MapFrom(src => src.Id))
                   .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                   .ForMember(dest => dest.SessionTime, opt => opt.MapFrom(src => src.Session.StartDate))
                   .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Attend == null ? AttendsStatus.Pending : src.Attend.Status))
                   .ForMember(dest => dest.CheckinTime, opt => opt.MapFrom(src => src.Attend != null ? src.Attend.CheckinTime : null))
                   .ForMember(dest => dest.Note, opt => opt.MapFrom(src => src.Attend != null ? src.Attend.Note : null));

        }

        private void MapperTrainer()
        {
            CreateMap<CreateTrainerDto, Trainer>()
                     .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
                     .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth));

            CreateMap<UpDateTrainerDto, Trainer>();
            CreateMap<Trainer, TrainerDto>();
        }


        private void MapperPayment()
        {
            CreateMap<CreatePaymentDTO, PaymentEntity>()
                 .ForMember(dest => dest.Amount, opt => opt.MapFrom( src => src.Amount))
                 .ForMember(dest => dest.PaymentStatus, opt => opt.Ignore())
                 .ForMember(dest => dest.MembershipId, opt => opt.Ignore())
                 .ForMember(dest => dest.BookingId, opt => opt.Ignore());

            CreateMap<PaymentEntity, PaymentDto>()
                .ForMember(dest => dest.Reference, opt => opt.MapFrom(src => src.TransactionReference));






        }

    }
}
