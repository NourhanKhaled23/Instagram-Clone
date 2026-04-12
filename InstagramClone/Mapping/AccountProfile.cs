using AutoMapper;
using InstagramClone.ViewModels.Account;

namespace InstagramClone.Mapping
{
    public class AccountProfile:Profile
    {
        public AccountProfile()
        {
            CreateMap<RegisterViewModel, ApplicationUser>()
                .ForMember(dest => dest.ProfilePictureUrl, opt => opt.Ignore())
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .AfterMap((src, dest) => { dest.CreatedAt = DateTime.UtcNow; });


            CreateMap<ApplicationUser, ProfileViewModel>()
                .AfterMap((src, dest) => {
                    dest.PostsCount = src.Posts.Count;
                    dest.FollowersCount = src.Followers.Count;
                    dest.FollowingCount = src.Following.Count;
                });

            CreateMap<EditProfileViewModel, ApplicationUser>().ReverseMap();

        }
    }
}
