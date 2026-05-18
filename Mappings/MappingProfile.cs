using AutoMapper;
using ToDoTaskAPI.Dtos.Responses;
using ToDoTaskAPI.Models;

namespace ToDoTaskAPI.Mappings;

/// <summary>
/// AutoMapper のマッピング定義（Entity → Response DTO）
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserResponse>();
        CreateMap<Todo, TodoResponse>();
        CreateMap<Todo, AdminTodoResponse>()
            .ForMember(dest => dest.OwnerEmail, opt => opt.MapFrom(src => src.User.Email));
    }
}
