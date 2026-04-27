using AutoMapper;
using InstagramClone.Models;
using InstagramClone.ViewModels.Account;

namespace InstagramClone.Mapping
{
    public class PostReportProfile: Profile
    {
        public PostReportProfile()
        {
            CreateMap<PostReport, PostReportViewModel>()
                .ForMember(dest => dest.ReportCount, opt => opt.Ignore());

            CreateMap<PostReportViewModel, PostReport>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.Reporter, opt => opt.Ignore())
                .ForMember(dest => dest.Post, opt => opt.Ignore());
        }
    }
}
