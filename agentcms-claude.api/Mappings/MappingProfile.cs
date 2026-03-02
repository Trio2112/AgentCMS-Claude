using AgentCmsClaude.Api.DTOs.Assets;
using AgentCmsClaude.Api.DTOs.Pages;
using AgentCmsClaude.Api.DTOs.Sites;
using AgentCmsClaude.Api.Models;
using AutoMapper;

namespace AgentCmsClaude.Api.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Sites
        CreateMap<Site, SiteResponseDto>();
        CreateMap<SiteCreateDto, Site>();
        CreateMap<SiteUpdateDto, Site>();

        // Pages
        CreateMap<Page, PageResponseDto>();
        CreateMap<PageCreateDto, Page>()
            .ForMember(dest => dest.Slug, opt => opt.Ignore()); // slug handled in service

        // Assets
        CreateMap<Asset, AssetResponseDto>();
    }
}
