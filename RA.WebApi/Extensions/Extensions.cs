using RA.WebApi.Models;

namespace RA.WebApi.Extensions
{
    public static class Extensions
    {
        public static TaskerItemDto ToDto(this TaskerItem ti)
        {
            return new TaskerItemDto
            {
                Id = ti.Id,
                Name = ti.Name,
                IsCompleted = ti.IsCompleted
            };
        }

        public static TaskerItem ToEntity(this TaskerItemDto dto, string? userId)
        {
            return new TaskerItem
            {
                Id = dto.Id,
                Name = dto.Name,
                IsCompleted = dto.IsCompleted,
                UserId = userId
            };
        }
    }
}
