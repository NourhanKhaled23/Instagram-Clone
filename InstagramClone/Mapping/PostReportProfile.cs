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
                .ForMember(dest => dest.ReportCount, opt => opt.Ignore())
                .ReverseMap();       
        }
    }
}
