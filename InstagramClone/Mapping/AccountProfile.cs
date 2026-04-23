using AutoMapper;
using InstagramClone.Models;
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
                .ForMember(dest => dest.Posts, opt => opt.Ignore())
                .ForMember(dest => dest.Reels, opt => opt.Ignore())
                .AfterMap((src, dest) => {
                    dest.PostsCount = src.Posts.Count;
                    dest.FollowersCount = src.Followers.Count;
                    dest.FollowingCount = src.Following.Count;
                    dest.Posts = src.Posts
                        .OrderByDescending(p => p.CreatedAt)
                        .Select(p => new ProfilePostItemViewModel
                        {
                            Id = p.Id,
                            MediaUrl = p.MediaUrl,
                            IsVideo = p.MediaType == MediaType.Video,
                            Caption = p.Caption,
                            LikesCount = p.Likes.Count,
                            CommentsCount = p.Comments.Count
                        })
                        .ToList();

                    dest.Reels = src.Posts
                        .Where(p => p.MediaType == MediaType.Video)
                        .OrderByDescending(p => p.CreatedAt)
                        .Select(p => new ProfilePostItemViewModel
                        {
                            Id = p.Id,
                            MediaUrl = p.MediaUrl,
                            IsVideo = true,
                            Caption = p.Caption,
                            LikesCount = p.Likes.Count,
                            CommentsCount = p.Comments.Count
                        })
                        .ToList();
                });

            CreateMap<EditProfileViewModel, ApplicationUser>().ReverseMap();
            CreateMap<AdminUserViewModel, ApplicationUser>().ReverseMap();

        }
    }
}
